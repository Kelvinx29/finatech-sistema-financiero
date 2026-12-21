' ========================================================================
' FINATECH - Sistema de Gestion Financiera
' Archivo: PagoDAO.vb
' DAO de pagos: registra pagos en transaccion, actualiza saldos y estados de cuotas/prestamos. Define la clase ResultadoOperacion usada por todas las BLL.
' ========================================================================

Imports System.Data
Imports MySql.Data.MySqlClient

Public Class ResultadoOperacion
    Public Property Exito As Boolean
    Public Property Mensaje As String
    Public Property NuevoSaldo As Decimal
    Public Property IdRegistro As Integer
    Public Property MontoCobrado As Decimal
    Public Property NumeroCuota As Integer
    Public Property MontoAbonadoCapital As Decimal
    Public Property InteresCobrado As Decimal
    Public Property MoraCobrada As Decimal
    Public Property TipoPago As String
    Public Property CuotasRestantes As Integer
End Class

Public Class PagoDAO

    ' Tope legal de mora: 2% mensual, proporcional a los dias de atraso.
    Public Const PorcentajeMoraMensual As Decimal = 0.02D

    ' Calcula la mora de una cuota: 0.00 si aun no vence; en caso contrario,
    ' cuota vencida x 2% x dias de atraso / 30, sin capitalizar intereses.
    Public Shared Function CalcularMora(montoCuota As Decimal, fechaVencimiento As Date, fechaPago As Date) As Decimal
        If fechaPago.Date <= fechaVencimiento.Date Then
            Return 0D
        End If
        Dim dias As Integer = (fechaPago.Date - fechaVencimiento.Date).Days
        Dim mora As Decimal = montoCuota * PorcentajeMoraMensual * dias / 30D
        Return Math.Round(mora, 2, MidpointRounding.AwayFromZero)
    End Function

    ' Cuotas que aun se pueden cobrar, ordenadas de la mas antigua a la mas
    ' nueva para que el cajero no salte cuotas pendientes.
    Public Shared Function ListarCuotasCobrables(prestamoId As Integer) As DataTable
        Dim sql As String =
            "SELECT id, numero_cuota, fecha_vencimiento, monto_cuota, interes, capital, estado " &
            "FROM cuotas " &
            "WHERE prestamo_id = @prestamo_id AND estado IN ('PENDIENTE', 'VENCIDA') " &
            "ORDER BY numero_cuota ASC"
        Dim comando As New MySqlCommand(sql)
        comando.Parameters.AddWithValue("@prestamo_id", prestamoId)
        Return ConexionBD.TraerTabla(comando)
    End Function

    ' Datos exactos de una cuota cobrable. La pantalla los muestra bloqueados
    ' y el registro del pago los vuelve a leer dentro de la transaccion.
    Public Shared Function ObtenerCuotaCobrable(prestamoId As Integer, cuotaId As Integer) As DataTable
        Dim sql As String =
            "SELECT id, numero_cuota, fecha_vencimiento, monto_cuota, interes, capital, estado " &
            "FROM cuotas " &
            "WHERE id = @cuota_id AND prestamo_id = @prestamo_id " &
            "AND estado IN ('PENDIENTE', 'VENCIDA')"
        Dim comando As New MySqlCommand(sql)
        comando.Parameters.AddWithValue("@cuota_id", cuotaId)
        comando.Parameters.AddWithValue("@prestamo_id", prestamoId)
        Return ConexionBD.TraerTabla(comando)
    End Function

    ' Marca como VENCIDA las cuotas con fecha pasada y ajusta el estado del
    ' prestamo: EN_MORA si tiene cuotas vencidas sin pagar, VIGENTE si ya no.
    ' Se ejecuta al consultar el prestamo en Caja y es idempotente.
    Public Shared Sub ActualizarEstadosVencidos(prestamoId As Integer)
        Using conexion As MySqlConnection = ConexionBD.Abrir()
            Dim transaccion As MySqlTransaction = conexion.BeginTransaction()
            Try
                Dim comandoCuotas As New MySqlCommand(
                    "UPDATE cuotas SET estado = 'VENCIDA' " &
                    "WHERE prestamo_id = @id AND estado = 'PENDIENTE' AND fecha_vencimiento < CURDATE()",
                    conexion, transaccion)
                comandoCuotas.Parameters.AddWithValue("@id", prestamoId)
                comandoCuotas.ExecuteNonQuery()

                Dim comandoPrestamo As New MySqlCommand(
                    "UPDATE prestamos pr SET pr.estado = CASE " &
                    "WHEN EXISTS (SELECT 1 FROM cuotas c WHERE c.prestamo_id = pr.id " &
                    "AND c.estado <> 'PAGADA' AND c.fecha_vencimiento < CURDATE()) THEN 'EN_MORA' " &
                    "ELSE 'VIGENTE' END " &
                    "WHERE pr.id = @id AND pr.estado IN ('DESEMBOLSADO', 'VIGENTE', 'EN_MORA') " &
                    "AND EXISTS (SELECT 1 FROM cuotas c2 WHERE c2.prestamo_id = pr.id AND c2.estado <> 'PAGADA')",
                    conexion, transaccion)
                comandoPrestamo.Parameters.AddWithValue("@id", prestamoId)
                comandoPrestamo.ExecuteNonQuery()

                transaccion.Commit()
            Catch
                Try
                    transaccion.Rollback()
                Catch
                End Try
                Throw
            End Try
        End Using
    End Sub

    ' Registra el pago de UNA cuota concreta en una sola transaccion:
    '   1. Inserta el pago con los valores exactos de la cuota, la mora y los
    '      otros cargos.
    '   2. Marca la cuota como PAGADA.
    '   3. Actualiza el saldo del prestamo y su estado (PAGADO, EN_MORA o VIGENTE).
    Public Shared Function RegistrarPago(prestamoId As Integer,
                                          cuotaId As Integer,
                                          metodoPago As String,
                                          usuarioId As Integer,
                                          otrosCargos As Decimal,
                                          observacion As String) As ResultadoOperacion
        Dim resultado As New ResultadoOperacion() With {.Exito = False}

        Using conexion As MySqlConnection = ConexionBD.Abrir()
            Dim transaccion As MySqlTransaction = conexion.BeginTransaction()
            Try
                If otrosCargos < 0D Then
                    transaccion.Rollback()
                    resultado.Mensaje = "Los otros cargos no pueden ser negativos."
                    Return resultado
                End If

                Dim comandoPrestamo As New MySqlCommand(
                    "SELECT id, saldo_pendiente, saldo_capital, cantidad_cuotas, total_pagar, estado " &
                    "FROM prestamos WHERE id = @id FOR UPDATE",
                    conexion, transaccion)
                comandoPrestamo.Parameters.AddWithValue("@id", prestamoId)

                Dim saldoPendiente As Decimal = 0D
                Dim saldoCapital As Decimal = 0D
                Dim cantidadCuotas As Integer = 0
                Dim totalPagar As Decimal = 0D
                Dim estadoActual As String = ""
                Using lector As MySqlDataReader = comandoPrestamo.ExecuteReader()
                    If Not lector.Read() Then
                        lector.Close()
                        transaccion.Rollback()
                        resultado.Mensaje = "El prestamo indicado no existe."
                        Return resultado
                    End If
                    saldoPendiente = Convert.ToDecimal(lector("saldo_pendiente"))
                    saldoCapital = Convert.ToDecimal(lector("saldo_capital"))
                    cantidadCuotas = Convert.ToInt32(lector("cantidad_cuotas"))
                    totalPagar = Convert.ToDecimal(lector("total_pagar"))
                    estadoActual = lector("estado").ToString()
                    lector.Close()
                End Using

                If estadoActual <> "DESEMBOLSADO" AndAlso estadoActual <> "VIGENTE" AndAlso estadoActual <> "EN_MORA" Then
                    transaccion.Rollback()
                    Select Case estadoActual
                        Case "APROBADO"
                            resultado.Mensaje = "El prestamo esta aprobado pero aun no ha sido desembolsado. Registre el desembolso en Prestamos antes de cobrar."
                        Case "PAGADO", "CANCELADO"
                            resultado.Mensaje = "El prestamo ya esta " & estadoActual &
                                " y no admite mas pagos. Saldo pendiente: B/. " & saldoPendiente.ToString("N2") & "."
                        Case Else
                            resultado.Mensaje = "Solo se pueden registrar pagos de prestamos desembolsados, VIGENTES o EN MORA. Estado actual: " & estadoActual & "."
                    End Select
                    Return resultado
                End If

                ' La tabla de amortizacion debe estar completa; de lo contrario
                ' no se puede determinar correctamente el cierre del prestamo.
                Dim comandoTabla As New MySqlCommand(
                    "SELECT COUNT(*), COALESCE(SUM(monto_cuota), 0) FROM cuotas WHERE prestamo_id = @id",
                    conexion, transaccion)
                comandoTabla.Parameters.AddWithValue("@id", prestamoId)
                Using lector As MySqlDataReader = comandoTabla.ExecuteReader()
                    If lector.Read() Then
                        Dim cuotasRegistradas As Integer = Convert.ToInt32(lector.GetValue(0))
                        Dim sumaCuotas As Decimal = Convert.ToDecimal(lector.GetValue(1))
                        If cuotasRegistradas <> cantidadCuotas OrElse
                           Math.Abs(sumaCuotas - totalPagar) > 0.01D Then
                            lector.Close()
                            transaccion.Rollback()
                            resultado.Mensaje = "La tabla de amortizacion esta incompleta o no coincide con el total del prestamo " &
                                "(" & cuotasRegistradas & " de " & cantidadCuotas & " cuotas). No se puede cobrar hasta corregirla."
                            Return resultado
                        End If
                    End If
                    lector.Close()
                End Using

                ' Bloqueo de la cuota elegida para evitar que dos cajeros la cobren a la vez.
                Dim comandoCuota As New MySqlCommand(
                    "SELECT id, numero_cuota, fecha_vencimiento, monto_cuota, interes, capital, estado " &
                    "FROM cuotas WHERE id = @cuota_id AND prestamo_id = @prestamo_id FOR UPDATE",
                    conexion, transaccion)
                comandoCuota.Parameters.AddWithValue("@cuota_id", cuotaId)
                comandoCuota.Parameters.AddWithValue("@prestamo_id", prestamoId)

                Dim cuotaExiste As Boolean = False
                Dim numeroCuota As Integer = 0
                Dim fechaVencimiento As Date = Date.MinValue
                Dim montoCuota As Decimal = 0D
                Dim interesCuota As Decimal = 0D
                Dim capitalCuota As Decimal = 0D
                Dim estadoCuota As String = ""
                Using lector As MySqlDataReader = comandoCuota.ExecuteReader()
                    If lector.Read() Then
                        cuotaExiste = True
                        numeroCuota = Convert.ToInt32(lector("numero_cuota"))
                        fechaVencimiento = Convert.ToDateTime(lector("fecha_vencimiento"))
                        montoCuota = Convert.ToDecimal(lector("monto_cuota"))
                        interesCuota = Convert.ToDecimal(lector("interes"))
                        capitalCuota = Convert.ToDecimal(lector("capital"))
                        estadoCuota = lector("estado").ToString()
                    End If
                    lector.Close()
                End Using

                If Not cuotaExiste Then
                    transaccion.Rollback()
                    resultado.Mensaje = "La cuota seleccionada no pertenece a este prestamo."
                    Return resultado
                End If

                If estadoCuota <> "PENDIENTE" AndAlso estadoCuota <> "VENCIDA" Then
                    transaccion.Rollback()
                    resultado.Mensaje = "La cuota #" & numeroCuota & " ya fue pagada y no se puede cobrar de nuevo."
                    Return resultado
                End If

                ' Orden cronologico: se debe cobrar primero la cuota pendiente mas antigua.
                Dim comandoOrden As New MySqlCommand(
                    "SELECT MIN(numero_cuota) FROM cuotas " &
                    "WHERE prestamo_id = @prestamo_id AND estado IN ('PENDIENTE', 'VENCIDA')",
                    conexion, transaccion)
                comandoOrden.Parameters.AddWithValue("@prestamo_id", prestamoId)
                Dim primeraPendiente As Object = comandoOrden.ExecuteScalar()
                If primeraPendiente IsNot Nothing AndAlso primeraPendiente IsNot DBNull.Value Then
                    Dim numeroPrimera As Integer = Convert.ToInt32(primeraPendiente)
                    If numeroPrimera <> numeroCuota Then
                        transaccion.Rollback()
                        resultado.Mensaje = "Debe pagar primero la cuota #" & numeroPrimera &
                            ". No se puede cobrar la cuota #" & numeroCuota & " dejando cuotas anteriores sin pagar."
                        Return resultado
                    End If
                End If

                Dim mora As Decimal = CalcularMora(montoCuota, fechaVencimiento, Date.Today)
                Dim cargos As Decimal = Math.Round(otrosCargos, 2, MidpointRounding.AwayFromZero)
                Dim totalPago As Decimal = Math.Round(montoCuota + mora + cargos, 2, MidpointRounding.AwayFromZero)

                If totalPago <= 0D OrElse totalPago > 999999999.99D Then
                    transaccion.Rollback()
                    resultado.Mensaje = "El total del pago debe estar entre 0.01 y 999,999,999.99."
                    Return resultado
                End If

                ' Se marca la cuota como pagada antes de recalcular el saldo para
                ' que la ultima cuota deje el saldo exactamente en cero.
                Dim comandoCuotaPagada As New MySqlCommand(
                    "UPDATE cuotas SET estado = 'PAGADA' " &
                    "WHERE id = @cuota_id AND prestamo_id = @prestamo_id AND estado IN ('PENDIENTE', 'VENCIDA')",
                    conexion, transaccion)
                comandoCuotaPagada.Parameters.AddWithValue("@cuota_id", cuotaId)
                comandoCuotaPagada.Parameters.AddWithValue("@prestamo_id", prestamoId)
                If comandoCuotaPagada.ExecuteNonQuery() <> 1 Then
                    transaccion.Rollback()
                    resultado.Mensaje = "La cuota cambio de estado antes de registrar el pago. Actualice la pantalla e intente de nuevo."
                    Return resultado
                End If

                Dim comandoPendientes As New MySqlCommand(
                    "SELECT COUNT(*) FROM cuotas WHERE prestamo_id = @id AND estado IN ('PENDIENTE', 'VENCIDA')",
                    conexion, transaccion)
                comandoPendientes.Parameters.AddWithValue("@id", prestamoId)
                Dim cuotasPendientes As Integer = Convert.ToInt32(comandoPendientes.ExecuteScalar())

                Dim comandoVencidas As New MySqlCommand(
                    "SELECT COUNT(*) FROM cuotas WHERE prestamo_id = @id " &
                    "AND estado IN ('PENDIENTE', 'VENCIDA') AND fecha_vencimiento < CURDATE()",
                    conexion, transaccion)
                comandoVencidas.Parameters.AddWithValue("@id", prestamoId)
                Dim cuotasVencidas As Integer = Convert.ToInt32(comandoVencidas.ExecuteScalar())

                Dim saldoPosterior As Decimal = Math.Max(0D,
                    Math.Round(saldoPendiente - montoCuota, 2, MidpointRounding.AwayFromZero))
                Dim saldoCapitalPosterior As Decimal = Math.Max(0D,
                    Math.Round(saldoCapital - capitalCuota, 2, MidpointRounding.AwayFromZero))

                Dim nuevoEstado As String
                If cuotasPendientes = 0 Then
                    If saldoCapitalPosterior > 0.01D Then
                        transaccion.Rollback()
                        resultado.Mensaje = "La ultima cuota no cubre el capital pendiente (B/. " &
                            saldoCapitalPosterior.ToString("N2") & "). Corrija la tabla de amortizacion antes de cerrar el prestamo."
                        Return resultado
                    End If
                    saldoPosterior = 0D
                    saldoCapitalPosterior = 0D
                    nuevoEstado = "PAGADO"
                ElseIf cuotasVencidas > 0 Then
                    nuevoEstado = "EN_MORA"
                Else
                    nuevoEstado = "VIGENTE"
                End If

                Dim comandoInsert As New MySqlCommand(
                    "INSERT INTO pagos (prestamo_id, usuario_id, numero_cuota, monto, interes, capital, mora, otros_cargos, saldo_posterior, metodo_pago, tipo_pago, observacion) " &
                    "VALUES (@prestamo_id, @usuario_id, @numero_cuota, @monto, @interes, @capital, @mora, @otros_cargos, @saldo_posterior, @metodo_pago, 'CUOTA', @observacion)",
                    conexion, transaccion)
                comandoInsert.Parameters.AddWithValue("@prestamo_id", prestamoId)
                comandoInsert.Parameters.AddWithValue("@usuario_id", usuarioId)
                comandoInsert.Parameters.AddWithValue("@numero_cuota", numeroCuota)
                comandoInsert.Parameters.AddWithValue("@monto", totalPago)
                comandoInsert.Parameters.AddWithValue("@interes", interesCuota)
                comandoInsert.Parameters.AddWithValue("@capital", capitalCuota)
                comandoInsert.Parameters.AddWithValue("@mora", mora)
                comandoInsert.Parameters.AddWithValue("@otros_cargos", cargos)
                comandoInsert.Parameters.AddWithValue("@saldo_posterior", saldoPosterior)
                comandoInsert.Parameters.AddWithValue("@metodo_pago", metodoPago)
                comandoInsert.Parameters.AddWithValue("@observacion", If(String.IsNullOrEmpty(observacion), DBNull.Value, CType(observacion, Object)))
                comandoInsert.ExecuteNonQuery()

                Dim comandoUpdate As New MySqlCommand(
                    "UPDATE prestamos SET saldo_pendiente = @nuevo_saldo, saldo_capital = @nuevo_capital, " &
                    "estado = @nuevo_estado WHERE id = @id",
                    conexion, transaccion)
                comandoUpdate.Parameters.AddWithValue("@nuevo_saldo", saldoPosterior)
                comandoUpdate.Parameters.AddWithValue("@nuevo_capital", saldoCapitalPosterior)
                comandoUpdate.Parameters.AddWithValue("@nuevo_estado", nuevoEstado)
                comandoUpdate.Parameters.AddWithValue("@id", prestamoId)
                comandoUpdate.ExecuteNonQuery()

                Dim comandoId As New MySqlCommand("SELECT LAST_INSERT_ID()", conexion, transaccion)
                resultado.IdRegistro = Convert.ToInt32(comandoId.ExecuteScalar())

                transaccion.Commit()
                resultado.Exito = True
                resultado.NuevoSaldo = saldoPosterior
                resultado.MontoCobrado = totalPago
                resultado.NumeroCuota = numeroCuota

                Dim detalle As String = String.Format(
                    "Pago de la cuota #{0} registrado: B/. {1:N2} (cuota B/. {2:N2} + mora B/. {3:N2} + otros cargos B/. {4:N2}). ",
                    numeroCuota, totalPago, montoCuota, mora, cargos)
                If nuevoEstado = "PAGADO" Then
                    resultado.Mensaje = detalle & "El prestamo quedo PAGADO por completo."
                Else
                    resultado.Mensaje = detalle & "Nuevo saldo pendiente: B/. " & saldoPosterior.ToString("N2") & "."
                End If
            Catch ex As Exception
                Try
                    transaccion.Rollback()
                Catch
                End Try
                resultado.Exito = False
                resultado.Mensaje = "No se pudo registrar el pago: " & ex.Message
            End Try
        End Using

        Return resultado
    End Function

    Public Shared Function ListarPrestamosDesembolsados() As DataTable
        Dim sql As String =
            "SELECT pr.numero_prestamo, pr.estado, pr.saldo_pendiente, " &
            "CONCAT_WS(' ', cl.nombre, cl.segundo_nombre, cl.apellidos, cl.segundo_apellido) AS cliente_nombre " &
            "FROM prestamos pr " &
            "INNER JOIN clientes cl ON cl.id = pr.cliente_id " &
            "WHERE pr.estado IN ('DESEMBOLSADO', 'VIGENTE', 'EN_MORA') " &
            "ORDER BY pr.fecha_desembolso DESC, pr.numero_prestamo DESC"
        Return ConexionBD.TraerTabla(New MySqlCommand(sql))
    End Function

    Public Shared Function ListarPorPrestamo(prestamoId As Integer) As DataTable
        Dim sql As String =
            "SELECT p.id, p.numero_cuota, p.tipo_pago, p.monto, p.interes, p.capital, p.mora, p.otros_cargos, " &
            "p.saldo_posterior, p.metodo_pago, p.fecha_pago, p.observacion, u.nombre_completo AS cajero " &
            "FROM pagos p " &
            "INNER JOIN usuarios u ON u.id = p.usuario_id " &
            "WHERE p.prestamo_id = @prestamo_id " &
            "ORDER BY p.fecha_pago DESC"
        Dim comando As New MySqlCommand(sql)
        comando.Parameters.AddWithValue("@prestamo_id", prestamoId)
        Return ConexionBD.TraerTabla(comando)
    End Function

End Class
