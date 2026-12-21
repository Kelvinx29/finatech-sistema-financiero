Imports System.Collections.Generic
Imports System.Data
Imports System.Linq
Imports MySql.Data.MySqlClient

' Acceso a datos de la tabla solicitudes_prestamo.
' Cubre el ciclo completo descrito en la seccion 7 del proyecto:
' crear, evaluar, aprobar o rechazar y formalizar la solicitud.
Public Class SolicitudDAO

    ' Listado de solicitudes con cliente, producto y usuario que la registro.
    Public Shared Function Listar(estado As String) As DataTable
        Dim sql As String =
            "SELECT s.id, s.cliente_id, s.producto_financiero_id, s.usuario_id, " &
            "CONCAT_WS(' ', cl.nombre, cl.segundo_nombre, cl.apellidos, cl.segundo_apellido) AS cliente, cl.cedula, " &
            "pf.nombre AS producto, pf.comision_fija, pf.comision_porcentaje, pf.gastos_fijos, pf.metodo_calculo AS metodo_producto, " &
            "s.monto_solicitado, s.monto_aprobado, s.plazo, s.tasa_interes, " &
            "s.tipo_tasa, s.comision, s.gastos_asociados, s.tasa_efectiva, s.costo_total, " &
            "s.periodicidad, s.metodo_calculo, s.estado, s.fecha_solicitud, s.fecha_decision, " &
            "s.observacion, u.nombre_completo AS oficial " &
            "FROM solicitudes_prestamo s " &
            "INNER JOIN clientes cl ON cl.id = s.cliente_id " &
            "INNER JOIN productos_financieros pf ON pf.id = s.producto_financiero_id " &
            "INNER JOIN usuarios u ON u.id = s.usuario_id "
        Dim comando As New MySqlCommand()
        If Not String.IsNullOrWhiteSpace(estado) Then
            sql &= "WHERE s.estado = @estado "
            comando.Parameters.AddWithValue("@estado", estado.Trim().ToUpperInvariant())
        End If
        sql &= "ORDER BY s.fecha_solicitud DESC"
        comando.CommandText = sql
        Return ConexionBD.TraerTabla(comando)
    End Function

    ' Obtiene una solicitud por su identificador con todos los datos del cliente y producto.
    Public Shared Function ObtenerPorId(id As Integer) As DataTable
        Dim sql As String =
            "SELECT s.id, s.cliente_id, s.producto_financiero_id, s.usuario_id, " &
            "cl.cedula AS cliente_cedula, CONCAT_WS(' ', cl.nombre, cl.segundo_nombre, cl.apellidos, cl.segundo_apellido) AS cliente, " &
            "pf.nombre AS producto, pf.tasa_base, pf.monto_minimo, pf.monto_maximo, pf.comision_fija, pf.comision_porcentaje, pf.gastos_fijos, " &
            "pf.metodo_calculo AS metodo_producto, pf.estado AS producto_estado, " &
            "s.monto_solicitado, s.monto_aprobado, s.plazo, s.tasa_interes, " &
            "s.tipo_tasa, s.comision, s.gastos_asociados, s.tasa_efectiva, s.costo_total, " &
            "s.periodicidad, s.metodo_calculo, s.estado, s.fecha_solicitud, s.fecha_decision, s.observacion " &
            "FROM solicitudes_prestamo s " &
            "INNER JOIN clientes cl ON cl.id = s.cliente_id " &
            "INNER JOIN productos_financieros pf ON pf.id = s.producto_financiero_id " &
            "WHERE s.id = @id"
        Dim comando As New MySqlCommand(sql)
        comando.Parameters.AddWithValue("@id", id)
        Return ConexionBD.TraerTabla(comando)
    End Function

    ' Inserta una solicitud en estado SOLICITUD y devuelve su identificador.
    Public Shared Function Insertar(solicitud As Solicitud) As Integer
        Dim sql As String =
            "INSERT INTO solicitudes_prestamo (cliente_id, producto_financiero_id, usuario_id, " &
            "monto_solicitado, plazo, tasa_interes, tipo_tasa, comision, gastos_asociados, periodicidad, metodo_calculo, estado, observacion) " &
            "VALUES (@cliente_id, @producto_financiero_id, @usuario_id, @monto_solicitado, @plazo, " &
            "@tasa_interes, @tipo_tasa, @comision, @gastos, @periodicidad, @metodo_calculo, 'SOLICITUD', @observacion); " &
            "SELECT LAST_INSERT_ID();"
        Dim comando As New MySqlCommand(sql)
        comando.Parameters.AddWithValue("@cliente_id", solicitud.ClienteId)
        comando.Parameters.AddWithValue("@producto_financiero_id", solicitud.ProductoFinancieroId)
        comando.Parameters.AddWithValue("@usuario_id", solicitud.UsuarioId)
        comando.Parameters.AddWithValue("@monto_solicitado", solicitud.MontoSolicitado)
        comando.Parameters.AddWithValue("@plazo", solicitud.Plazo)
        comando.Parameters.AddWithValue("@tasa_interes", solicitud.TasaInteres)
        comando.Parameters.AddWithValue("@tipo_tasa", If(String.IsNullOrWhiteSpace(solicitud.TipoTasa), "FIJA", solicitud.TipoTasa))
        comando.Parameters.AddWithValue("@comision", solicitud.Comision)
        comando.Parameters.AddWithValue("@gastos", solicitud.GastosAsociados)
        comando.Parameters.AddWithValue("@periodicidad", solicitud.Periodicidad)
        comando.Parameters.AddWithValue("@metodo_calculo", solicitud.MetodoCalculo)
        comando.Parameters.AddWithValue("@observacion", If(String.IsNullOrEmpty(solicitud.Observacion), DBNull.Value, CType(solicitud.Observacion, Object)))
        Using conexion As MySqlConnection = ConexionBD.Abrir()
            comando.Connection = conexion
            Return Convert.ToInt32(comando.ExecuteScalar())
        End Using
    End Function

    ' Cambia el estado de una solicitud aplicando la maquina de estados permitida:
    ' SOLICITUD -> EN_EVALUACION -> APROBADO | RECHAZADO ; APROBADO -> FORMALIZADO.
    Public Shared Function CambiarEstado(id As Integer, estadoNuevo As String, usuarioId As Integer, observacion As String) As ResultadoOperacion
        Dim resultado As New ResultadoOperacion() With {.Exito = False}
        Using conexion As MySqlConnection = ConexionBD.Abrir()
            Dim transaccion As MySqlTransaction = conexion.BeginTransaction()
            Try
                Dim comandoEstado As New MySqlCommand(
                    "SELECT estado FROM solicitudes_prestamo WHERE id = @id FOR UPDATE", conexion, transaccion)
                comandoEstado.Parameters.AddWithValue("@id", id)
                Dim estadoActual As String = ""
                Using lector As MySqlDataReader = comandoEstado.ExecuteReader()
                    If Not lector.Read() then
                        lector.Close()
                        transaccion.Rollback()
                        resultado.Mensaje = "La solicitud indicada no existe."
                        Return resultado
                    End If
                    estadoActual = lector("estado").ToString()
                    lector.Close()
                End Using

                If Not TransicionPermitida(estadoActual, estadoNuevo) Then
                    transaccion.Rollback()
                    resultado.Mensaje = "No se puede pasar de " & TextoEstado(estadoActual) & " a " & TextoEstado(estadoNuevo) & "."
                    Return resultado
                End If

                Dim sql As String =
                    "UPDATE solicitudes_prestamo SET estado = @estado, " &
                    "fecha_decision = IF(@estado IN ('APROBADO', 'RECHAZADO'), NOW(), fecha_decision), " &
                    "observacion = COALESCE(@observacion, observacion) WHERE id = @id"
                Dim comandoUpdate As New MySqlCommand(sql, conexion, transaccion)
                comandoUpdate.Parameters.AddWithValue("@estado", estadoNuevo)
                comandoUpdate.Parameters.AddWithValue("@observacion", If(String.IsNullOrEmpty(observacion), DBNull.Value, CType(observacion, Object)))
                comandoUpdate.Parameters.AddWithValue("@id", id)
                comandoUpdate.ExecuteNonQuery()

                transaccion.Commit()
                resultado.Exito = True
                resultado.Mensaje = "Solicitud " & TextoEstado(estadoNuevo).ToLowerInvariant() & " correctamente."
            Catch ex As Exception
                Try
                    transaccion.Rollback()
                Catch
                End Try
                resultado.Mensaje = "No se pudo actualizar la solicitud: " & ex.Message
            End Try
        End Using
        Return resultado
    End Function

    ' Aprueba una solicitud en evaluacion. La comision se calcula del porcentaje del producto; los gastos se validan contra el valor sugerido y se calcula la TIE.
    Public Shared Function Aprobar(id As Integer, montoAprobado As Decimal,
                                    gastosAsociados As Decimal,
                                    observacion As String,
                                    usuarioId As Integer) As ResultadoOperacion
        Dim resultado As New ResultadoOperacion() With {.Exito = False}
        Using conexion As MySqlConnection = ConexionBD.Abrir()
            Dim transaccion As MySqlTransaction = conexion.BeginTransaction()
            Try
                Dim comandoSolicitud As New MySqlCommand(
                    "SELECT s.estado, s.monto_solicitado, s.plazo, s.tasa_interes, s.periodicidad, s.metodo_calculo, " &
                    "pf.estado AS producto_estado, pf.monto_minimo, pf.monto_maximo, pf.comision_porcentaje, " &
                    "pf.gastos_fijos " &
                    "FROM solicitudes_prestamo s " &
                    "INNER JOIN productos_financieros pf ON pf.id = s.producto_financiero_id " &
                    "WHERE s.id = @id FOR UPDATE",
                    conexion, transaccion)
                comandoSolicitud.Parameters.AddWithValue("@id", id)

                Dim estadoActual As String = ""
                Dim montoSolicitado As Decimal = 0D
                Dim plazo As Integer = 0
                Dim tasa As Decimal = 0D
                Dim periodicidad As String = ""
                Dim metodo As String = ""
                Dim productoEstado As String = ""
                Dim montoMinimo As Decimal = 0D
                Dim montoMaximo As Decimal = 0D
                Dim comisionPorcentaje As Decimal = 0D
                Dim gastosSugeridos As Decimal = 0D
                Dim comision As Decimal = 0D

                Using lector As MySqlDataReader = comandoSolicitud.ExecuteReader()
                    If Not lector.Read() Then
                        lector.Close()
                        transaccion.Rollback()
                        resultado.Mensaje = "La solicitud indicada no existe."
                        Return resultado
                    End If
                    estadoActual = lector("estado").ToString()
                    montoSolicitado = Convert.ToDecimal(lector("monto_solicitado"))
                    plazo = Convert.ToInt32(lector("plazo"))
                    tasa = Convert.ToDecimal(lector("tasa_interes"))
                    periodicidad = lector("periodicidad").ToString()
                    metodo = lector("metodo_calculo").ToString()
                    productoEstado = lector("producto_estado").ToString()
                    montoMinimo = Convert.ToDecimal(lector("monto_minimo"))
                    montoMaximo = Convert.ToDecimal(lector("monto_maximo"))
                    comisionPorcentaje = Convert.ToDecimal(If(lector("comision_porcentaje") Is DBNull.Value, 0D, lector("comision_porcentaje")))
                    gastosSugeridos = Convert.ToDecimal(lector("gastos_fijos"))
                    lector.Close()
                End Using

                If estadoActual <> "EN_EVALUACION" Then
                    transaccion.Rollback()
                    resultado.Mensaje = "Solo se pueden aprobar solicitudes en estado EN_EVALUACION."
                    Return resultado
                End If
                If productoEstado <> "ACTIVO" Then
                    transaccion.Rollback()
                    resultado.Mensaje = "El producto financiero ya no esta activo. No se puede aprobar la solicitud."
                    Return resultado
                End If
                If Not MetodoCalculoPrestamo.EsMetodoValido(metodo) Then
                    transaccion.Rollback()
                    resultado.Mensaje = "El metodo de calculo de la solicitud no es valido."
                    Return resultado
                End If
                If montoAprobado <= 0D OrElse montoAprobado > montoSolicitado Then
                    transaccion.Rollback()
                    resultado.Mensaje = "El monto aprobado debe ser mayor que cero y no puede superar el monto solicitado."
                    Return resultado
                End If
                If montoAprobado < montoMinimo OrElse montoAprobado > montoMaximo Then
                    transaccion.Rollback()
                    resultado.Mensaje = "El monto aprobado debe estar entre B/. " & montoMinimo.ToString("N2") &
                        " y B/. " & montoMaximo.ToString("N2") & " para el producto."
                    Return resultado
                End If
                If comisionPorcentaje < 0D OrElse comisionPorcentaje > 100D Then
                    transaccion.Rollback()
                    resultado.Mensaje = "El porcentaje de comision del producto no es valido."
                    Return resultado
                End If
                If gastosAsociados < 0D OrElse gastosAsociados > 999999999.99D Then
                    transaccion.Rollback()
                    resultado.Mensaje = "Los gastos asociados no son validos para este monto."
                    Return resultado
                End If
                If Math.Abs(gastosAsociados - gastosSugeridos) > 0.01D AndAlso String.IsNullOrWhiteSpace(observacion) Then
                    transaccion.Rollback()
                    resultado.Mensaje = "Debe indicar la justificacion de los gastos asociados cuando se modifican."
                    Return resultado
                End If
                comision = Math.Round(montoAprobado * comisionPorcentaje / 100D, 2, MidpointRounding.AwayFromZero)
                If (comision + gastosAsociados) >= montoAprobado Then
                    transaccion.Rollback()
                    resultado.Mensaje = "La comision y los gastos asociados deben ser menores que el monto aprobado."
                    Return resultado
                End If

                Dim resumen As ResumenCostosFinancieros = CalculadoraTIE.Calcular(
                    montoAprobado, comision, gastosAsociados, tasa, plazo, periodicidad, metodo, Date.Today)

                Dim sql As String =
                    "UPDATE solicitudes_prestamo SET estado = 'APROBADO', monto_aprobado = @monto, " &
                    "comision = @comision, gastos_asociados = @gastos, tasa_efectiva = @tie, costo_total = @costo, " &
                    "fecha_decision = NOW(), observacion = COALESCE(@observacion, observacion) WHERE id = @id"
                Dim comandoUpdate As New MySqlCommand(sql, conexion, transaccion)
                comandoUpdate.Parameters.AddWithValue("@monto", montoAprobado)
                comandoUpdate.Parameters.AddWithValue("@comision", comision)
                comandoUpdate.Parameters.AddWithValue("@gastos", gastosAsociados)
                comandoUpdate.Parameters.AddWithValue("@tie", resumen.TasaEfectiva)
                comandoUpdate.Parameters.AddWithValue("@costo", resumen.CostoTotal)
                comandoUpdate.Parameters.AddWithValue("@observacion", If(String.IsNullOrEmpty(observacion), DBNull.Value, CType(observacion, Object)))
                comandoUpdate.Parameters.AddWithValue("@id", id)
                comandoUpdate.ExecuteNonQuery()

                transaccion.Commit()
                resultado.Exito = True
                resultado.Mensaje = "Solicitud aprobada por B/. " & montoAprobado.ToString("N2") &
                    ". Neto entregado: B/. " & resumen.NetoDesembolsado.ToString("N2") &
                    ". TIE: " & resumen.TasaEfectiva.ToString("N2") & "%. Costo total: B/. " &
                    resumen.CostoTotal.ToString("N2") & "."
            Catch ex As Exception
                Try
                    transaccion.Rollback()
                Catch
                End Try
                resultado.Mensaje = "No se pudo aprobar la solicitud: " & ex.Message
            End Try
        End Using
        Return resultado
    End Function

    ' Formaliza una solicitud aprobada: crea el prestamo en estado APROBADO
    ' conservando las fechas y condiciones de la solicitud. La tabla de
    ' amortizacion y la fecha de desembolso se registran despues, desde
    ' Prestamos.aspx. Todo ocurre en una sola transaccion.
    Public Shared Function Formalizar(id As Integer, usuarioId As Integer) As ResultadoOperacion
        Dim resultado As New ResultadoOperacion() With {.Exito = False}
        Using conexion As MySqlConnection = ConexionBD.Abrir()
            Dim transaccion As MySqlTransaction = conexion.BeginTransaction()
            Try
                Dim estadoSolicitud As String = ""
                Dim clienteId As Integer = 0
                Dim productoId As Integer = 0
                Dim montoSolicitado As Decimal = 0D
                Dim montoAprobado As Decimal = 0D
                Dim plazo As Integer = 0
                Dim tasa As Decimal = 0D
                Dim tipoTasa As String = "FIJA"
                Dim comision As Decimal = 0D
                Dim gastosAsociados As Decimal = 0D
                Dim fechaSolicitud As Date = Date.Today
                Dim fechaAprobacion As Date = Date.Today
                Dim periodicidad As String = ""
                Dim metodo As String = ""
                Dim comandoSolicitud As New MySqlCommand(
                    "SELECT s.estado, s.cliente_id, s.producto_financiero_id, s.monto_solicitado, s.monto_aprobado, " &
                    "s.plazo, s.tasa_interes, s.tipo_tasa, s.comision, s.gastos_asociados, s.fecha_solicitud, " &
                    "s.fecha_decision, s.periodicidad, s.metodo_calculo, s.tasa_efectiva, s.costo_total " &
                    "FROM solicitudes_prestamo s WHERE s.id = @id FOR UPDATE", conexion, transaccion)
                comandoSolicitud.Parameters.AddWithValue("@id", id)
                Using lector As MySqlDataReader = comandoSolicitud.ExecuteReader()
                    If Not lector.Read() Then
                        lector.Close()
                        transaccion.Rollback()
                        resultado.Mensaje = "La solicitud indicada no existe."
                        Return resultado
                    End If
                    estadoSolicitud = lector("estado").ToString()
                    clienteId = Convert.ToInt32(lector("cliente_id"))
                    productoId = Convert.ToInt32(lector("producto_financiero_id"))
                    montoSolicitado = Convert.ToDecimal(lector("monto_solicitado"))
                    If lector("monto_aprobado") IsNot DBNull.Value Then
                        montoAprobado = Convert.ToDecimal(lector("monto_aprobado"))
                    End If
                    plazo = Convert.ToInt32(lector("plazo"))
                    tasa = Convert.ToDecimal(lector("tasa_interes"))
                    tipoTasa = If(lector("tipo_tasa") Is DBNull.Value, "FIJA", lector("tipo_tasa").ToString())
                    comision = Convert.ToDecimal(lector("comision"))
                    gastosAsociados = Convert.ToDecimal(lector("gastos_asociados"))
                    fechaSolicitud = Convert.ToDateTime(lector("fecha_solicitud")).Date
                    If lector("fecha_decision") IsNot DBNull.Value Then
                        fechaAprobacion = Convert.ToDateTime(lector("fecha_decision")).Date
                    End If
                    periodicidad = lector("periodicidad").ToString()
                    metodo = lector("metodo_calculo").ToString()
                    lector.Close()
                End Using

                If estadoSolicitud <> "APROBADO" Then
                    transaccion.Rollback()
                    resultado.Mensaje = "Solo se pueden formalizar solicitudes en estado APROBADO."
                    Return resultado
                End If

                If montoAprobado <= 0D Then
                    transaccion.Rollback()
                    resultado.Mensaje = "La solicitud no tiene monto aprobado. Registre la aprobacion antes de formalizar."
                    Return resultado
                End If

                ' El plazo esta en meses y debe ser divisible entre los meses de
                ' la periodicidad para obtener una cantidad exacta de cuotas.
                Dim mesesPeriodo As Integer = MetodoCalculoPrestamo.MesesPorPeriodicidad(periodicidad)
                If plazo < 1 OrElse plazo Mod mesesPeriodo <> 0 Then
                    transaccion.Rollback()
                    resultado.Mensaje = "El plazo de " & plazo & " meses no es compatible con la periodicidad " &
                        MetodoCalculoPrestamo.NombrePeriodicidad(periodicidad) & " (cada " & mesesPeriodo &
                        " meses). Corrija el plazo de la solicitud antes de formalizarla."
                    Return resultado
                End If
                Dim cantidadCuotas As Integer = plazo \ mesesPeriodo

                If Not MetodoCalculoPrestamo.EsMetodoValido(metodo) Then
                    transaccion.Rollback()
                    resultado.Mensaje = "El metodo de calculo de la solicitud no es valido."
                    Return resultado
                End If

                Dim resumen As ResumenCostosFinancieros = CalculadoraTIE.Calcular(
                    montoAprobado, comision, gastosAsociados, tasa, plazo, periodicidad, metodo, fechaAprobacion)
                If resumen.NetoDesembolsado <= 0D Then
                    transaccion.Rollback()
                    resultado.Mensaje = "La comision y los gastos asociados deben ser menores que el monto aprobado."
                    Return resultado
                End If

                ' Numero correlativo del prestamo: PRST-000001, PRST-000002, ...
                Dim comandoNumero As New MySqlCommand(
                    "SELECT COALESCE(MAX(id), 0) + 1 FROM prestamos FOR UPDATE", conexion, transaccion)
                Dim siguiente As Integer = Convert.ToInt32(comandoNumero.ExecuteScalar())
                Dim numeroPrestamo As String = "PRST-" & siguiente.ToString("D6")

                Dim sqlPrestamo As String =
                    "INSERT INTO prestamos (numero_prestamo, cliente_id, producto_financiero_id, solicitud_id, usuario_id, " &
                    "fecha_solicitud, fecha_aprobacion, fecha_desembolso, monto_solicitado, monto_aprobado, monto, tasa_interes, " &
                    "tipo_tasa, plazo, periodicidad, metodo_calculo, fecha_inicio, fecha_primer_pago, cantidad_cuotas, comision, " &
                    "gastos_asociados, total_pagar, saldo_pendiente, monto_neto, tasa_efectiva, costo_total, saldo_capital, estado) " &
                    "VALUES (@numero, @cliente_id, @producto_id, @solicitud_id, @usuario_id, " &
                    "@fecha_solicitud, @fecha_aprobacion, NULL, @monto_solicitado, @monto_aprobado, @monto, @tasa, " &
                    "@tipo_tasa, @plazo, @periodicidad, @metodo, @fecha_aprobacion, @fecha_primer_pago, @cantidad_cuotas, @comision, " &
                    "@gastos_asociados, 0.00, 0.00, @monto_neto, @tie, @costo, 0.00, 'APROBADO')"
                Dim comandoPrestamo As New MySqlCommand(sqlPrestamo, conexion, transaccion)
                comandoPrestamo.Parameters.AddWithValue("@numero", numeroPrestamo)
                comandoPrestamo.Parameters.AddWithValue("@cliente_id", clienteId)
                comandoPrestamo.Parameters.AddWithValue("@producto_id", productoId)
                comandoPrestamo.Parameters.AddWithValue("@solicitud_id", id)
                comandoPrestamo.Parameters.AddWithValue("@usuario_id", usuarioId)
                comandoPrestamo.Parameters.AddWithValue("@fecha_solicitud", fechaSolicitud)
                comandoPrestamo.Parameters.AddWithValue("@fecha_aprobacion", fechaAprobacion)
                comandoPrestamo.Parameters.AddWithValue("@monto_solicitado", montoSolicitado)
                comandoPrestamo.Parameters.AddWithValue("@monto_aprobado", montoAprobado)
                comandoPrestamo.Parameters.AddWithValue("@monto", montoAprobado)
                comandoPrestamo.Parameters.AddWithValue("@tasa", tasa)
                comandoPrestamo.Parameters.AddWithValue("@tipo_tasa", tipoTasa)
                comandoPrestamo.Parameters.AddWithValue("@plazo", plazo)
                comandoPrestamo.Parameters.AddWithValue("@periodicidad", periodicidad)
                comandoPrestamo.Parameters.AddWithValue("@metodo", metodo)
                comandoPrestamo.Parameters.AddWithValue("@fecha_primer_pago", fechaAprobacion.AddMonths(mesesPeriodo))
                comandoPrestamo.Parameters.AddWithValue("@cantidad_cuotas", cantidadCuotas)
                comandoPrestamo.Parameters.AddWithValue("@comision", comision)
                comandoPrestamo.Parameters.AddWithValue("@gastos_asociados", gastosAsociados)
                comandoPrestamo.Parameters.AddWithValue("@monto_neto", resumen.NetoDesembolsado)
                comandoPrestamo.Parameters.AddWithValue("@tie", resumen.TasaEfectiva)
                comandoPrestamo.Parameters.AddWithValue("@costo", resumen.CostoTotal)
                comandoPrestamo.ExecuteNonQuery()

                Dim comandoPrestamoId As New MySqlCommand("SELECT LAST_INSERT_ID()", conexion, transaccion)
                Dim prestamoId As Integer = Convert.ToInt32(comandoPrestamoId.ExecuteScalar())

                Dim comandoMarcar As New MySqlCommand(
                    "UPDATE solicitudes_prestamo SET estado = 'FORMALIZADO', fecha_decision = COALESCE(fecha_decision, NOW()) WHERE id = @id",
                    conexion, transaccion)
                comandoMarcar.Parameters.AddWithValue("@id", id)
                comandoMarcar.ExecuteNonQuery()

                transaccion.Commit()
                resultado.Exito = True
                resultado.IdRegistro = prestamoId
                resultado.Mensaje = "Prestamo " & numeroPrestamo & " formalizado en estado APROBADO. Registre el desembolso en la pantalla de prestamos."
            Catch ex As Exception
                Try
                    transaccion.Rollback()
                Catch
                End Try
                resultado.Mensaje = "No se pudo formalizar la solicitud: " & ex.Message
            End Try
        End Using
        Return resultado
    End Function

    Private Shared Function TransicionPermitida(actual As String, nuevo As String) As Boolean
        Select Case actual
            Case "SOLICITUD"
                Return nuevo = "EN_EVALUACION"
            Case "EN_EVALUACION"
                Return nuevo = "APROBADO" OrElse nuevo = "RECHAZADO"
            Case "APROBADO"
                Return nuevo = "RECHAZADO" OrElse nuevo = "FORMALIZADO"
            Case Else
                Return False
        End Select
    End Function

    Private Shared Function TextoEstado(estado As String) As String
        Select Case estado
            Case "SOLICITUD"
                Return "Solicitud"
            Case "EN_EVALUACION"
                Return "En evaluacion"
            Case "APROBADO"
                Return "Aprobado"
            Case "RECHAZADO"
                Return "Rechazado"
            Case "FORMALIZADO"
                Return "Formalizado"
            Case Else
                Return estado
        End Select
    End Function

End Class
