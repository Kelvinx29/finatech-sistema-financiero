Imports System.Collections.Generic
Imports System.Data
Imports System.Linq
Imports MySql.Data.MySqlClient

Public Class PrestamoDAO

    Public Shared Function Listar() As DataTable
        Dim sql As String =
            "SELECT pr.id, pr.numero_prestamo, pf.nombre AS producto_financiero, pr.monto, " &
            "pr.monto_solicitado, pr.monto_aprobado, pr.tasa_interes, pr.tipo_tasa, pr.comision, pr.gastos_asociados, " &
            "pr.fecha_solicitud, pr.fecha_aprobacion, pr.fecha_desembolso, " &
            "pr.plazo, pr.periodicidad, pr.metodo_calculo, pr.fecha_inicio, pr.fecha_primer_pago, pr.cantidad_cuotas, " &
            "pr.total_pagar, pr.saldo_pendiente, pr.saldo_capital, pr.monto_neto, pr.tasa_efectiva, pr.costo_total, " &
            "pr.estado, cl.cedula, " &
            "CONCAT_WS(' ', cl.nombre, cl.segundo_nombre, cl.apellidos, cl.segundo_apellido) AS cliente_nombre, " &
            "cl.estado AS cliente_estado " &
            "FROM prestamos pr " &
            "INNER JOIN clientes cl ON cl.id = pr.cliente_id " &
            "INNER JOIN productos_financieros pf ON pf.id = pr.producto_financiero_id " &
            "ORDER BY pr.fecha_creacion DESC"
        Return ConexionBD.TraerTabla(New MySqlCommand(sql))
    End Function

    Public Shared Function BuscarPorNumero(numeroPrestamo As String) As DataTable
        Dim sql As String =
            "SELECT pr.id, pr.numero_prestamo, pf.nombre AS producto_financiero, pr.monto, pr.monto_solicitado, " &
            "pr.monto_aprobado, pr.tasa_interes, pr.tipo_tasa, pr.comision, pr.gastos_asociados, " &
            "pr.fecha_solicitud, pr.fecha_aprobacion, pr.fecha_desembolso, pr.total_pagar, pr.saldo_pendiente, " &
            "pr.saldo_capital, pr.monto_neto, pr.tasa_efectiva, pr.costo_total, " &
            "pr.estado, pr.plazo, pr.periodicidad, pr.metodo_calculo, cl.cedula, " &
            "CONCAT_WS(' ', cl.nombre, cl.segundo_nombre, cl.apellidos, cl.segundo_apellido) AS cliente_nombre, " &
            "cl.estado AS cliente_estado " &
            "FROM prestamos pr " &
            "INNER JOIN clientes cl ON cl.id = pr.cliente_id " &
            "INNER JOIN productos_financieros pf ON pf.id = pr.producto_financiero_id " &
            "WHERE pr.numero_prestamo = @numero"
        Dim comando As New MySqlCommand(sql)
        comando.Parameters.AddWithValue("@numero", numeroPrestamo)
        Return ConexionBD.TraerTabla(comando)
    End Function

    ' Listado filtrado por estado y/o cedula del cliente para la pantalla de prestamos.
    Public Shared Function ListarFiltrado(estado As String, cedula As String) As DataTable
        Dim sql As String =
            "SELECT pr.id, pr.numero_prestamo, pf.nombre AS producto_financiero, pr.monto, pr.monto_solicitado, " &
            "pr.monto_aprobado, pr.tasa_interes, pr.tipo_tasa, pr.comision, pr.gastos_asociados, " &
            "pr.total_pagar, pr.saldo_pendiente, pr.saldo_capital, pr.monto_neto, pr.tasa_efectiva, pr.costo_total, " &
            "pr.estado, pr.plazo, pr.periodicidad, pr.metodo_calculo, " &
            "pr.fecha_solicitud, pr.fecha_aprobacion, pr.fecha_desembolso, pr.fecha_inicio, pr.fecha_primer_pago, " &
            "pr.cantidad_cuotas, cl.cedula, " &
            "CONCAT_WS(' ', cl.nombre, cl.segundo_nombre, cl.apellidos, cl.segundo_apellido) AS cliente_nombre, " &
            "cl.estado AS cliente_estado " &
            "FROM prestamos pr " &
            "INNER JOIN clientes cl ON cl.id = pr.cliente_id " &
            "INNER JOIN productos_financieros pf ON pf.id = pr.producto_financiero_id " &
            "WHERE 1 = 1 "
        Dim comando As New MySqlCommand()
        If Not String.IsNullOrWhiteSpace(estado) Then
            sql &= "AND pr.estado = @estado "
            comando.Parameters.AddWithValue("@estado", estado.Trim().ToUpperInvariant())
        End If
        If Not String.IsNullOrWhiteSpace(cedula) Then
            sql &= "AND cl.cedula = @cedula "
            comando.Parameters.AddWithValue("@cedula", cedula.Trim().ToUpperInvariant())
        End If
        sql &= "ORDER BY pr.fecha_creacion DESC"
        comando.CommandText = sql
        Return ConexionBD.TraerTabla(comando)
    End Function

    ' Detalle de las cuotas registradas de un prestamo (tabla de amortizacion).
    Public Shared Function ListarCuotas(prestamoId As Integer) As DataTable
        Dim sql As String =
            "SELECT numero_cuota, fecha_vencimiento, monto_cuota, interes, capital, " &
            "(saldo_programado + capital) AS saldo_anterior, saldo_programado, estado " &
            "FROM cuotas WHERE prestamo_id = @prestamo_id ORDER BY numero_cuota"
        Dim comando As New MySqlCommand(sql)
        comando.Parameters.AddWithValue("@prestamo_id", prestamoId)
        Return ConexionBD.TraerTabla(comando)
    End Function

    ' Detalle completo de un prestamo con los datos del cliente y del producto.
    Public Shared Function ObtenerDetalle(id As Integer) As DataTable
        Dim sql As String =
            "SELECT pr.*, pf.nombre AS producto_financiero, cl.cedula, " &
            "CONCAT_WS(' ', cl.nombre, cl.segundo_nombre, cl.apellidos, cl.segundo_apellido) AS cliente_nombre, " &
            "cl.estado AS cliente_estado " &
            "FROM prestamos pr " &
            "INNER JOIN clientes cl ON cl.id = pr.cliente_id " &
            "INNER JOIN productos_financieros pf ON pf.id = pr.producto_financiero_id " &
            "WHERE pr.id = @id"
        Dim comando As New MySqlCommand(sql)
        comando.Parameters.AddWithValue("@id", id)
        Return ConexionBD.TraerTabla(comando)
    End Function

    ' Registra el desembolso de un prestamo formalizado en estado APROBADO:
    ' fija la fecha, genera la tabla de amortizacion desde esa fecha y deja
    ' el prestamo VIGENTE para que pueda recibir pagos. Todo en una transaccion.
    Public Shared Function Desembolsar(id As Integer, fechaDesembolso As Date, usuarioId As Integer) As ResultadoOperacion
        Dim resultado As New ResultadoOperacion() With {.Exito = False}
        Using conexion As MySqlConnection = ConexionBD.Abrir()
            Dim transaccion As MySqlTransaction = conexion.BeginTransaction()
            Try
                Dim comando As New MySqlCommand(
                    "SELECT estado, monto_aprobado, comision, gastos_asociados, tasa_interes, tipo_tasa, plazo, " &
                    "periodicidad, metodo_calculo, fecha_aprobacion FROM prestamos WHERE id = @id FOR UPDATE",
                    conexion, transaccion)
                comando.Parameters.AddWithValue("@id", id)

                Dim estado As String = ""
                Dim montoAprobado As Decimal = 0D
                Dim comision As Decimal = 0D
                Dim gastos As Decimal = 0D
                Dim tasa As Decimal = 0D
                Dim plazo As Integer = 0
                Dim periodicidad As String = ""
                Dim metodo As String = ""
                Dim fechaAprobacion As Date? = Nothing

                Using lector As MySqlDataReader = comando.ExecuteReader()
                    If Not lector.Read() Then
                        lector.Close()
                        transaccion.Rollback()
                        resultado.Mensaje = "El prestamo indicado no existe."
                        Return resultado
                    End If
                    estado = lector("estado").ToString()
                    montoAprobado = Convert.ToDecimal(lector("monto_aprobado"))
                    comision = Convert.ToDecimal(lector("comision"))
                    gastos = Convert.ToDecimal(lector("gastos_asociados"))
                    tasa = Convert.ToDecimal(lector("tasa_interes"))
                    plazo = Convert.ToInt32(lector("plazo"))
                    periodicidad = lector("periodicidad").ToString()
                    metodo = lector("metodo_calculo").ToString()
                    If lector("fecha_aprobacion") IsNot DBNull.Value Then
                        fechaAprobacion = Convert.ToDateTime(lector("fecha_aprobacion")).Date
                    End If
                    lector.Close()
                End Using

                If estado <> "APROBADO" Then
                    transaccion.Rollback()
                    resultado.Mensaje = "Solo se pueden desembolsar prestamos en estado APROBADO."
                    Return resultado
                End If
                If montoAprobado <= 0D Then
                    transaccion.Rollback()
                    resultado.Mensaje = "El prestamo no tiene monto aprobado para desembolsar."
                    Return resultado
                End If
                If fechaDesembolso = Date.MinValue Then
                    transaccion.Rollback()
                    resultado.Mensaje = "Debe indicar una fecha de desembolso valida."
                    Return resultado
                End If
                If fechaDesembolso.Date > Date.Today Then
                    transaccion.Rollback()
                    resultado.Mensaje = "La fecha de desembolso no puede ser futura."
                    Return resultado
                End If
                If fechaAprobacion.HasValue AndAlso fechaDesembolso.Date < fechaAprobacion.Value Then
                    transaccion.Rollback()
                    resultado.Mensaje = "La fecha de desembolso no puede ser anterior a la fecha de aprobacion."
                    Return resultado
                End If
                If Not MetodoCalculoPrestamo.EsMetodoValido(metodo) Then
                    transaccion.Rollback()
                    resultado.Mensaje = "El metodo de calculo del prestamo no es valido."
                    Return resultado
                End If

                Dim comandoCuotas As New MySqlCommand(
                    "SELECT COUNT(*) FROM cuotas WHERE prestamo_id = @id", conexion, transaccion)
                comandoCuotas.Parameters.AddWithValue("@id", id)
                If Convert.ToInt32(comandoCuotas.ExecuteScalar()) > 0 Then
                    transaccion.Rollback()
                    resultado.Mensaje = "El prestamo ya tiene una tabla de amortizacion registrada."
                    Return resultado
                End If

                Dim calculo As MetodoCalculoPrestamo = MetodoCalculoPrestamo.Crear(
                    metodo, montoAprobado, tasa, plazo, periodicidad, fechaDesembolso.Date)
                Dim cuotas As List(Of CuotaPrestamo) = calculo.GenerarAmortizacion()
                If cuotas Is Nothing OrElse cuotas.Count = 0 Then
                    transaccion.Rollback()
                    resultado.Mensaje = "El metodo de calculo no genero cuotas para el desembolso."
                    Return resultado
                End If

                Dim totalPagar As Decimal = cuotas.Sum(Function(c) c.Cuota)
                Dim resumen As ResumenCostosFinancieros = CalculadoraTIE.Calcular(
                    montoAprobado, comision, gastos, tasa, plazo, periodicidad, metodo, fechaDesembolso.Date)
                Dim neto As Decimal = resumen.NetoDesembolsado
                If neto <= 0D Then
                    transaccion.Rollback()
                    resultado.Mensaje = "La comision y los gastos asociados deben ser menores que el monto aprobado."
                    Return resultado
                End If

                Dim sqlCuota As String =
                    "INSERT INTO cuotas (prestamo_id, numero_cuota, fecha_vencimiento, monto_cuota, interes, capital, saldo_programado, estado) " &
                    "VALUES (@prestamo_id, @numero, @fecha, @monto, @interes, @capital, @saldo, 'PENDIENTE')"
                For Each cuota As CuotaPrestamo In cuotas
                    Dim comandoCuota As New MySqlCommand(sqlCuota, conexion, transaccion)
                    comandoCuota.Parameters.AddWithValue("@prestamo_id", id)
                    comandoCuota.Parameters.AddWithValue("@numero", cuota.Numero)
                    comandoCuota.Parameters.AddWithValue("@fecha", cuota.FechaVencimiento)
                    comandoCuota.Parameters.AddWithValue("@monto", cuota.Cuota)
                    comandoCuota.Parameters.AddWithValue("@interes", cuota.Interes)
                    comandoCuota.Parameters.AddWithValue("@capital", cuota.Capital)
                    comandoCuota.Parameters.AddWithValue("@saldo", cuota.Saldo)
                    comandoCuota.ExecuteNonQuery()
                Next

                Dim sqlUpdate As String =
                    "UPDATE prestamos SET fecha_desembolso = @fecha_desembolso, fecha_inicio = @fecha_inicio, " &
                    "fecha_primer_pago = @fecha_primer_pago, cantidad_cuotas = @cantidad_cuotas, monto = @monto, " &
                    "total_pagar = @total_pagar, saldo_pendiente = @saldo_pendiente, monto_neto = @monto_neto, " &
                    "tasa_efectiva = @tie, costo_total = @costo, saldo_capital = @saldo_capital, estado = 'VIGENTE' " &
                    "WHERE id = @id AND estado = 'APROBADO'"
                Dim comandoUpdate As New MySqlCommand(sqlUpdate, conexion, transaccion)
                comandoUpdate.Parameters.AddWithValue("@fecha_desembolso", fechaDesembolso.Date)
                comandoUpdate.Parameters.AddWithValue("@fecha_inicio", fechaDesembolso.Date)
                comandoUpdate.Parameters.AddWithValue("@fecha_primer_pago", cuotas(0).FechaVencimiento)
                comandoUpdate.Parameters.AddWithValue("@cantidad_cuotas", cuotas.Count)
                comandoUpdate.Parameters.AddWithValue("@monto", montoAprobado)
                comandoUpdate.Parameters.AddWithValue("@total_pagar", totalPagar)
                comandoUpdate.Parameters.AddWithValue("@saldo_pendiente", totalPagar)
                comandoUpdate.Parameters.AddWithValue("@monto_neto", neto)
                comandoUpdate.Parameters.AddWithValue("@tie", resumen.TasaEfectiva)
                comandoUpdate.Parameters.AddWithValue("@costo", resumen.CostoTotal)
                comandoUpdate.Parameters.AddWithValue("@saldo_capital", montoAprobado)
                comandoUpdate.Parameters.AddWithValue("@id", id)
                If comandoUpdate.ExecuteNonQuery() <> 1 Then
                    transaccion.Rollback()
                    resultado.Mensaje = "El prestamo cambio de estado antes de registrar el desembolso. Intente de nuevo."
                    Return resultado
                End If

                transaccion.Commit()
                resultado.Exito = True
                resultado.IdRegistro = id
                resultado.NuevoSaldo = totalPagar
                resultado.Mensaje = "Desembolso registrado el " & fechaDesembolso.ToString("dd/MM/yyyy") &
                    ". Neto entregado: B/. " & neto.ToString("N2") & ". Se generaron " & cuotas.Count & " cuotas."
            Catch ex As Exception
                Try
                    transaccion.Rollback()
                Catch
                End Try
                resultado.Mensaje = "No se pudo registrar el desembolso: " & ex.Message
            End Try
        End Using
        Return resultado
    End Function

    ' Refinanciamiento completo en transaccion: toma el saldo pendiente como
    ' capital de un nuevo prestamo con la misma tasa, metodo y periodicidad,
    ' genera su tabla de amortizacion y marca el original como REFINANCIADO.
    Public Shared Function Refinanciar(id As Integer, usuarioId As Integer) As ResultadoOperacion
        Dim resultado As New ResultadoOperacion() With {.Exito = False}
        Using conexion As MySqlConnection = ConexionBD.Abrir()
            Dim transaccion As MySqlTransaction = conexion.BeginTransaction()
            Try
                Dim comandoOrigen As New MySqlCommand(
                    "SELECT pr.estado, pr.cliente_id, pr.producto_financiero_id, pr.solicitud_id, pr.tasa_interes, " &
                    "pr.periodicidad, pr.metodo_calculo, pr.saldo_capital, pr.saldo_pendiente, pr.tipo_tasa " &
                    "FROM prestamos pr WHERE pr.id = @id FOR UPDATE", conexion, transaccion)
                comandoOrigen.Parameters.AddWithValue("@id", id)
                Dim estado As String = ""
                Dim clienteId As Integer = 0
                Dim productoId As Integer = 0
                Dim solicitudId As Object = DBNull.Value
                Dim tasa As Decimal = 0D
                Dim periodicidad As String = ""
                Dim metodo As String = ""
                Dim saldo As Decimal = 0D
                Dim tipoTasa As String = "FIJA"
                Using lector As MySqlDataReader = comandoOrigen.ExecuteReader()
                    If Not lector.Read() Then
                        lector.Close()
                        transaccion.Rollback()
                        resultado.Mensaje = "El prestamo indicado no existe."
                        Return resultado
                    End If
                    estado = lector("estado").ToString()
                    clienteId = Convert.ToInt32(lector("cliente_id"))
                    productoId = Convert.ToInt32(lector("producto_financiero_id"))
                    solicitudId = lector("solicitud_id")
                    tasa = Convert.ToDecimal(lector("tasa_interes"))
                    periodicidad = lector("periodicidad").ToString()
                    metodo = lector("metodo_calculo").ToString()
                    saldo = Convert.ToDecimal(lector("saldo_capital"))
                    tipoTasa = lector("tipo_tasa").ToString()
                    lector.Close()
                End Using

                If estado <> "VIGENTE" AndAlso estado <> "EN_MORA" Then
                    transaccion.Rollback()
                    resultado.Mensaje = "Solo se pueden refinanciar prestamos VIGENTES o EN_MORA."
                    Return resultado
                End If
                If saldo <= 0D Then
                    transaccion.Rollback()
                    resultado.Mensaje = "El prestamo no tiene capital pendiente por refinanciar."
                    Return resultado
                End If
                If Not MetodoCalculoPrestamo.EsMetodoValido(metodo) Then
                    transaccion.Rollback()
                    resultado.Mensaje = "El metodo de calculo del prestamo no es valido."
                    Return resultado
                End If

                Dim comandoIntereses As New MySqlCommand(
                    "SELECT COALESCE(SUM(interes), 0) FROM cuotas " &
                    "WHERE prestamo_id = @id AND estado <> 'PAGADA' AND fecha_vencimiento < CURDATE()",
                    conexion, transaccion)
                comandoIntereses.Parameters.AddWithValue("@id", id)
                Dim interesesVencidos As Decimal = Convert.ToDecimal(comandoIntereses.ExecuteScalar())
                If interesesVencidos > 0.005D Then
                    transaccion.Rollback()
                    resultado.Mensaje = "El prestamo tiene intereses vencidos por B/. " & interesesVencidos.ToString("N2") &
                        ". Cobrelos primero: no se capitalizan intereses al refinanciar."
                    Return resultado
                End If

                ' Plazo del nuevo prestamo: meses equivalentes a las cuotas del
                ' original que aun no se pagan, segun su periodicidad.
                Dim comandoPendientes As New MySqlCommand(
                    "SELECT COUNT(*) FROM cuotas WHERE prestamo_id = @id AND estado <> 'PAGADA'", conexion, transaccion)
                comandoPendientes.Parameters.AddWithValue("@id", id)
                Dim cuotasPendientes As Integer = Convert.ToInt32(comandoPendientes.ExecuteScalar())
                If cuotasPendientes < 1 Then
                    transaccion.Rollback()
                    resultado.Mensaje = "El prestamo no tiene cuotas pendientes por refinanciar."
                    Return resultado
                End If
                Dim mesesPeriodo As Integer = MetodoCalculoPrestamo.MesesPorPeriodicidad(periodicidad)
                Dim plazo As Integer = cuotasPendientes * mesesPeriodo

                ' Nueva tabla de amortizacion sobre el capital insoluto.
                Dim fechaHoy As Date = Date.Today
                Dim calculo As MetodoCalculoPrestamo = MetodoCalculoPrestamo.Crear(metodo, saldo, tasa, plazo, periodicidad, fechaHoy)
                Dim cuotas As List(Of CuotaPrestamo) = calculo.GenerarAmortizacion()
                If cuotas Is Nothing OrElse cuotas.Count = 0 Then
                    transaccion.Rollback()
                    resultado.Mensaje = "El metodo de calculo no genero cuotas para el refinanciamiento."
                    Return resultado
                End If
                Dim totalPagar As Decimal = cuotas.Sum(Function(c) c.Cuota)
                Dim resumen As ResumenCostosFinancieros = CalculadoraTIE.Calcular(
                    saldo, 0D, 0D, tasa, plazo, periodicidad, metodo, fechaHoy)

                Dim comandoNumero As New MySqlCommand(
                    "SELECT COALESCE(MAX(id), 0) + 1 FROM prestamos FOR UPDATE", conexion, transaccion)
                Dim siguiente As Integer = Convert.ToInt32(comandoNumero.ExecuteScalar())
                Dim numeroPrestamo As String = "PRST-" & siguiente.ToString("D6")

                Dim sqlNuevo As String =
                    "INSERT INTO prestamos (numero_prestamo, cliente_id, producto_financiero_id, solicitud_id, usuario_id, " &
                    "fecha_solicitud, fecha_aprobacion, fecha_desembolso, monto_solicitado, monto_aprobado, monto, tasa_interes, " &
                    "tipo_tasa, plazo, periodicidad, metodo_calculo, fecha_inicio, fecha_primer_pago, cantidad_cuotas, comision, " &
                    "gastos_asociados, total_pagar, saldo_pendiente, monto_neto, tasa_efectiva, costo_total, saldo_capital, estado) " &
                    "VALUES (@numero, @cliente_id, @producto_id, @solicitud_id, @usuario_id, " &
                    "CURDATE(), CURDATE(), CURDATE(), @monto, @monto, @monto, @tasa, @tipo_tasa, " &
                    "@plazo, @periodicidad, @metodo, @fecha_inicio, @fecha_primer_pago, @cantidad, 0.00, 0.00, " &
                    "@total_pagar, @saldo_pendiente, @monto, @tie, @costo, @monto, 'VIGENTE')"
                Dim comandoNuevo As New MySqlCommand(sqlNuevo, conexion, transaccion)
                comandoNuevo.Parameters.AddWithValue("@numero", numeroPrestamo)
                comandoNuevo.Parameters.AddWithValue("@cliente_id", clienteId)
                comandoNuevo.Parameters.AddWithValue("@producto_id", productoId)
                comandoNuevo.Parameters.AddWithValue("@solicitud_id", solicitudId)
                comandoNuevo.Parameters.AddWithValue("@usuario_id", usuarioId)
                comandoNuevo.Parameters.AddWithValue("@monto", saldo)
                comandoNuevo.Parameters.AddWithValue("@tasa", tasa)
                comandoNuevo.Parameters.AddWithValue("@tipo_tasa", tipoTasa)
                comandoNuevo.Parameters.AddWithValue("@plazo", plazo)
                comandoNuevo.Parameters.AddWithValue("@periodicidad", periodicidad)
                comandoNuevo.Parameters.AddWithValue("@metodo", metodo)
                comandoNuevo.Parameters.AddWithValue("@fecha_inicio", fechaHoy)
                comandoNuevo.Parameters.AddWithValue("@fecha_primer_pago", cuotas(0).FechaVencimiento)
                comandoNuevo.Parameters.AddWithValue("@cantidad", cuotas.Count)
                comandoNuevo.Parameters.AddWithValue("@total_pagar", totalPagar)
                comandoNuevo.Parameters.AddWithValue("@saldo_pendiente", totalPagar)
                comandoNuevo.Parameters.AddWithValue("@tie", resumen.TasaEfectiva)
                comandoNuevo.Parameters.AddWithValue("@costo", resumen.CostoTotal)
                comandoNuevo.ExecuteNonQuery()

                Dim comandoNuevoId As New MySqlCommand("SELECT LAST_INSERT_ID()", conexion, transaccion)
                Dim nuevoId As Integer = Convert.ToInt32(comandoNuevoId.ExecuteScalar())

                Dim sqlCuota As String =
                    "INSERT INTO cuotas (prestamo_id, numero_cuota, fecha_vencimiento, monto_cuota, interes, capital, saldo_programado, estado) " &
                    "VALUES (@prestamo_id, @numero, @fecha, @monto, @interes, @capital, @saldo, 'PENDIENTE')"
                For Each cuota As CuotaPrestamo In cuotas
                    Dim comandoCuota As New MySqlCommand(sqlCuota, conexion, transaccion)
                    comandoCuota.Parameters.AddWithValue("@prestamo_id", nuevoId)
                    comandoCuota.Parameters.AddWithValue("@numero", cuota.Numero)
                    comandoCuota.Parameters.AddWithValue("@fecha", cuota.FechaVencimiento)
                    comandoCuota.Parameters.AddWithValue("@monto", cuota.Cuota)
                    comandoCuota.Parameters.AddWithValue("@interes", cuota.Interes)
                    comandoCuota.Parameters.AddWithValue("@capital", cuota.Capital)
                    comandoCuota.Parameters.AddWithValue("@saldo", cuota.Saldo)
                    comandoCuota.ExecuteNonQuery()
                Next

                Dim comandoCuotasOrigen As New MySqlCommand(
                    "UPDATE cuotas SET estado = 'REFINANCIADA' " &
                    "WHERE prestamo_id = @id AND estado IN ('PENDIENTE', 'VENCIDA')", conexion, transaccion)
                comandoCuotasOrigen.Parameters.AddWithValue("@id", id)
                comandoCuotasOrigen.ExecuteNonQuery()

                Dim comandoMarcar As New MySqlCommand(
                    "UPDATE prestamos SET estado = 'REFINANCIADO', saldo_pendiente = 0.00, saldo_capital = 0.00 " &
                    "WHERE id = @id", conexion, transaccion)
                comandoMarcar.Parameters.AddWithValue("@id", id)
                comandoMarcar.ExecuteNonQuery()

                transaccion.Commit()
                resultado.Exito = True
                resultado.IdRegistro = nuevoId
                resultado.NuevoSaldo = totalPagar
                resultado.Mensaje = "Refinanciamiento aprobado: nuevo prestamo " & numeroPrestamo &
                    " con " & cuotas.Count & " cuotas por un capital de B/. " & saldo.ToString("N2") & "."
            Catch ex As Exception
                Try
                    transaccion.Rollback()
                Catch
                End Try
                resultado.Mensaje = "No se pudo refinanciar el prestamo: " & ex.Message
            End Try
        End Using
        Return resultado
    End Function

    Public Shared Function Insertar(prestamo As Prestamo) As Integer
        Dim sql As String =
            "INSERT INTO prestamos (numero_prestamo, cliente_id, producto_financiero_id, solicitud_id, usuario_id, " &
            "fecha_solicitud, fecha_aprobacion, fecha_desembolso, monto_solicitado, monto_aprobado, monto, tasa_interes, tipo_tasa, " &
            "plazo, periodicidad, metodo_calculo, fecha_inicio, fecha_primer_pago, cantidad_cuotas, comision, gastos_asociados, " &
            "total_pagar, saldo_pendiente, estado) " &
            "VALUES (@numero, @cliente_id, @producto_financiero_id, @solicitud_id, @usuario_id, " &
            "@fecha_solicitud, @fecha_aprobacion, @fecha_desembolso, @monto_solicitado, @monto_aprobado, @monto, @tasa, @tipo_tasa, " &
            "@plazo, @periodicidad, @metodo, @fecha_inicio, @fecha_primer_pago, @cantidad_cuotas, @comision, @gastos_asociados, " &
            "@total_pagar, @saldo_pendiente, @estado); " &
            "SELECT LAST_INSERT_ID();"
        Dim comando As New MySqlCommand(sql)
        comando.Parameters.AddWithValue("@numero", prestamo.NumeroPrestamo)
        comando.Parameters.AddWithValue("@cliente_id", prestamo.ClienteId)
        comando.Parameters.AddWithValue("@producto_financiero_id", If(prestamo.ProductoFinancieroId > 0, prestamo.ProductoFinancieroId, 1))
        comando.Parameters.AddWithValue("@solicitud_id", If(prestamo.SolicitudId.HasValue, CType(prestamo.SolicitudId.Value, Object), DBNull.Value))
        comando.Parameters.AddWithValue("@usuario_id", prestamo.UsuarioId)
        comando.Parameters.AddWithValue("@fecha_solicitud", If(prestamo.FechaSolicitud = Date.MinValue, prestamo.FechaInicio, prestamo.FechaSolicitud))
        comando.Parameters.AddWithValue("@fecha_aprobacion", If(prestamo.FechaAprobacion.HasValue, CType(prestamo.FechaAprobacion.Value, Object), DBNull.Value))
        comando.Parameters.AddWithValue("@fecha_desembolso", If(prestamo.FechaDesembolso.HasValue, CType(prestamo.FechaDesembolso.Value, Object), DBNull.Value))
        comando.Parameters.AddWithValue("@monto_solicitado", If(prestamo.MontoSolicitado > 0D, prestamo.MontoSolicitado, prestamo.Monto))
        comando.Parameters.AddWithValue("@monto_aprobado", If(prestamo.MontoAprobado > 0D, prestamo.MontoAprobado, prestamo.Monto))
        comando.Parameters.AddWithValue("@monto", prestamo.Monto)
        comando.Parameters.AddWithValue("@tasa", prestamo.TasaInteres)
        comando.Parameters.AddWithValue("@tipo_tasa", If(String.IsNullOrWhiteSpace(prestamo.TipoTasa), "FIJA", prestamo.TipoTasa))
        comando.Parameters.AddWithValue("@plazo", prestamo.Plazo)
        comando.Parameters.AddWithValue("@periodicidad", prestamo.Periodicidad)
        comando.Parameters.AddWithValue("@metodo", prestamo.MetodoCalculo)
        Dim mesesPeriodo As Integer = MetodoCalculoPrestamo.MesesPorPeriodicidad(prestamo.Periodicidad)
        Dim cuotasCalculadas As Integer = prestamo.Plazo \ mesesPeriodo

        comando.Parameters.AddWithValue("@fecha_inicio", prestamo.FechaInicio)
        comando.Parameters.AddWithValue("@fecha_primer_pago", If(prestamo.FechaPrimerPago = Date.MinValue, prestamo.FechaInicio.AddMonths(mesesPeriodo), prestamo.FechaPrimerPago))
        comando.Parameters.AddWithValue("@cantidad_cuotas", If(prestamo.CantidadCuotas > 0, prestamo.CantidadCuotas, cuotasCalculadas))
        comando.Parameters.AddWithValue("@comision", prestamo.Comision)
        comando.Parameters.AddWithValue("@gastos_asociados", prestamo.GastosAsociados)
        comando.Parameters.AddWithValue("@total_pagar", prestamo.TotalPagar)
        comando.Parameters.AddWithValue("@saldo_pendiente", prestamo.SaldoPendiente)
        comando.Parameters.AddWithValue("@estado", prestamo.Estado)

        Using conexion As MySqlConnection = ConexionBD.Abrir()
            comando.Connection = conexion
            Return Convert.ToInt32(comando.ExecuteScalar())
        End Using
    End Function

    Public Shared Function ObtenerKPIs() As Dictionary(Of String, Decimal)
        Dim sql As String =
            "SELECT " &
            "(SELECT COUNT(*) FROM prestamos WHERE estado = 'VIGENTE') AS prestamos_vigentes, " &
            "(SELECT COALESCE(SUM(saldo_pendiente), 0) FROM prestamos WHERE estado IN ('VIGENTE', 'EN_MORA')) AS cartera_pendiente, " &
            "(SELECT COALESCE(SUM(saldo_pendiente), 0) FROM prestamos WHERE estado = 'EN_MORA') AS total_mora, " &
            "(SELECT COALESCE(SUM(monto), 0) FROM prestamos) AS cartera_origen, " &
            "(SELECT COUNT(*) FROM clientes WHERE estado <> 'INACTIVO') AS clientes_activos, " &
            "(SELECT COUNT(*) FROM clientes WHERE estado = 'EN_MORA') AS clientes_mora, " &
            "(SELECT COALESCE(SUM(p.monto), 0) FROM pagos p WHERE p.fecha_pago >= DATE_FORMAT(CURDATE(), '%Y-%m-01')) AS pagos_mes"
        Dim tabla As DataTable = ConexionBD.TraerTabla(New MySqlCommand(sql))
        Dim kpis As New Dictionary(Of String, Decimal)()
        kpis("prestamos_vigentes") = 0D
        kpis("cartera_pendiente") = 0D
        kpis("total_mora") = 0D
        kpis("cartera_origen") = 0D
        kpis("clientes_activos") = 0D
        kpis("clientes_mora") = 0D
        kpis("pagos_mes") = 0D

        If tabla.Rows.Count > 0 Then
            Dim fila As DataRow = tabla.Rows(0)
            For Each clave As String In kpis.Keys.ToList()
                kpis(clave) = Convert.ToDecimal(fila(clave))
            Next
        End If
        Return kpis
    End Function

End Class
