Imports System.Data
Imports System.Linq
Imports MySql.Data.MySqlClient

Public Class PagoAnticipadoDAO

    Private NotInheritable Class CuotaInfo
        Public Property Id As Integer
        Public Property Numero As Integer
        Public Property FechaVencimiento As Date
        Public Property MontoCuota As Decimal
        Public Property Interes As Decimal
        Public Property Capital As Decimal
        Public Property Estado As String
    End Class

    Private NotInheritable Class DatosPrestamo
        Public Property Id As Integer
        Public Property NumeroPrestamo As String
        Public Property Estado As String
        Public Property MetodoCalculo As String
        Public Property Periodicidad As String
        Public Property TasaInteres As Decimal
        Public Property SaldoCapital As Decimal
        Public Property SaldoPendiente As Decimal
        Public Property TotalPagar As Decimal
        Public Property CantidadCuotas As Integer
        Public Property FechaInicio As Date
        Public Property Cuotas As New List(Of CuotaInfo)()
        Public Property CuotasPendientes As New List(Of CuotaInfo)()
        Public Property CuotasPagadas As Integer
        Public Property TotalCuotasPagadas As Decimal
    End Class

    Private NotInheritable Class ResumenAnticipo
        Public Property SaldoCapital As Decimal
        Public Property SaldoPendiente As Decimal
        Public Property InteresesPagados As Decimal
        Public Property InteresDevengado As Decimal
        Public Property MoraVencidas As Decimal
        Public Property CapitalAbonado As Decimal
        Public Property NuevoCapital As Decimal
        Public Property NuevasCuotas As Integer
        Public Property NuevaCuota As Decimal
        Public Property AhorroIntereses As Decimal
        Public Property NuevoTotalPagar As Decimal
        Public Property CuotasVencidas As Integer
    End Class

    Public Shared Function ObtenerResumenAnticipo(prestamoId As Integer, monto As Decimal, modo As String) As DataTable
        Using conexion As MySqlConnection = ConexionBD.Abrir()
            Dim datos As DatosPrestamo = LeerDatosPrestamo(conexion, Nothing, prestamoId, False)
            Dim resumen As ResumenAnticipo = CalcularResumen(datos, monto, modo, ObtenerInteresesPagados(conexion, Nothing, prestamoId))
            Return TablaResumenAnticipo(datos, resumen)
        End Using
    End Function

    Public Shared Function ObtenerResumenCancelacion(prestamoId As Integer) As DataTable
        Using conexion As MySqlConnection = ConexionBD.Abrir()
            Dim datos As DatosPrestamo = LeerDatosPrestamo(conexion, Nothing, prestamoId, False)
            Dim devengado As Decimal = CalcularInteresDevengado(datos)
            Dim mora As Decimal = CalcularMoraVencidas(datos)
            Dim total As Decimal = Redondear(datos.SaldoCapital + devengado + mora)

            Dim tabla As New DataTable()
            tabla.Columns.Add("numero_prestamo", GetType(String))
            tabla.Columns.Add("saldo_capital", GetType(Decimal))
            tabla.Columns.Add("interes_devengado", GetType(Decimal))
            tabla.Columns.Add("mora_vencidas", GetType(Decimal))
            tabla.Columns.Add("total_cancelacion", GetType(Decimal))
            tabla.Columns.Add("cuotas_pendientes", GetType(Integer))

            Dim fila As DataRow = tabla.NewRow()
            fila("numero_prestamo") = datos.NumeroPrestamo
            fila("saldo_capital") = datos.SaldoCapital
            fila("interes_devengado") = devengado
            fila("mora_vencidas") = mora
            fila("total_cancelacion") = total
            fila("cuotas_pendientes") = datos.CuotasPendientes.Count
            tabla.Rows.Add(fila)
            Return tabla
        End Using
    End Function

    Public Shared Function RegistrarPagoAnticipado(prestamoId As Integer,
                                                   monto As Decimal,
                                                   modo As String,
                                                   metodoPago As String,
                                                   usuarioId As Integer,
                                                   observacion As String) As ResultadoOperacion
        Dim resultado As New ResultadoOperacion() With {.Exito = False}

        Using conexion As MySqlConnection = ConexionBD.Abrir()
            Dim transaccion As MySqlTransaction = conexion.BeginTransaction()
            Try
                Dim datos As DatosPrestamo = LeerDatosPrestamo(conexion, transaccion, prestamoId, True)
                Dim mensajeEstado As String = ValidarEstado(datos.Estado)
                If mensajeEstado <> "" Then
                    transaccion.Rollback()
                    resultado.Mensaje = mensajeEstado
                    Return resultado
                End If

                Dim resumen As ResumenAnticipo = CalcularResumen(
                    datos, monto, modo, ObtenerInteresesPagados(conexion, transaccion, prestamoId))

                If resumen.CuotasVencidas > 0 Then
                    transaccion.Rollback()
                    resultado.Mensaje = "El prestamo tiene cuotas vencidas. Cobrelas primero; el anticipo no capitaliza intereses ni mora."
                    Return resultado
                End If
                If resumen.CapitalAbonado <= 0D Then
                    transaccion.Rollback()
                    resultado.Mensaje = "El monto debe cubrir los intereses devengados de B/. " &
                        resumen.InteresDevengado.ToString("N2") & "."
                    Return resultado
                End If
                If resumen.CapitalAbonado > datos.SaldoCapital + 0.01D Then
                    transaccion.Rollback()
                    resultado.Mensaje = "El abono a capital no puede superar el saldo de B/. " &
                        datos.SaldoCapital.ToString("N2") & ". Para cancelar totalmente use Cancelacion anticipada."
                    Return resultado
                End If

                Dim comandoPago As MySqlCommand = NuevoComando(
                    "INSERT INTO pagos (prestamo_id, usuario_id, numero_cuota, monto, interes, capital, mora, " &
                    "otros_cargos, saldo_posterior, metodo_pago, tipo_pago, observacion) " &
                    "VALUES (@prestamo_id, @usuario_id, NULL, @monto, @interes, @capital, 0, " &
                    "0, @saldo, @metodo, 'ANTICIPO', @observacion)", conexion, transaccion)
                comandoPago.Parameters.AddWithValue("@prestamo_id", prestamoId)
                comandoPago.Parameters.AddWithValue("@usuario_id", usuarioId)
                comandoPago.Parameters.AddWithValue("@monto", monto)
                comandoPago.Parameters.AddWithValue("@interes", resumen.InteresDevengado)
                comandoPago.Parameters.AddWithValue("@capital", resumen.CapitalAbonado)
                comandoPago.Parameters.AddWithValue("@saldo", resumen.NuevoCapital)
                comandoPago.Parameters.AddWithValue("@metodo", metodoPago)
                comandoPago.Parameters.AddWithValue("@observacion", If(String.IsNullOrEmpty(observacion), DBNull.Value, CType(observacion, Object)))
                comandoPago.ExecuteNonQuery()

                Dim comandoId As MySqlCommand = NuevoComando("SELECT LAST_INSERT_ID()", conexion, transaccion)
                Dim pagoId As Integer = Convert.ToInt32(comandoId.ExecuteScalar())

                Dim nuevasCuotas As List(Of CuotaPrestamo) = GenerarCuotas(datos, resumen.NuevoCapital, modo)
                ActualizarCuotas(conexion, transaccion, datos, nuevasCuotas)

                Dim nuevoTotal As Decimal = Redondear(datos.TotalCuotasPagadas +
                    nuevasCuotas.Sum(Function(c) c.Cuota))
                Dim comandoPrestamo As MySqlCommand = NuevoComando(
                    "UPDATE prestamos SET saldo_pendiente = @saldo_pendiente, saldo_capital = @saldo_capital, " &
                    "total_pagar = @total_pagar, cantidad_cuotas = @cantidad, estado = 'VIGENTE' WHERE id = @id",
                    conexion, transaccion)
                comandoPrestamo.Parameters.AddWithValue("@saldo_pendiente", Redondear(nuevasCuotas.Sum(Function(c) c.Cuota)))
                comandoPrestamo.Parameters.AddWithValue("@saldo_capital", resumen.NuevoCapital)
                comandoPrestamo.Parameters.AddWithValue("@total_pagar", nuevoTotal)
                comandoPrestamo.Parameters.AddWithValue("@cantidad", datos.CuotasPagadas + nuevasCuotas.Count)
                comandoPrestamo.Parameters.AddWithValue("@id", prestamoId)
                If comandoPrestamo.ExecuteNonQuery() <> 1 Then
                    transaccion.Rollback()
                    resultado.Mensaje = "El prestamo cambio de estado antes de registrar el anticipo. Actualice la pantalla e intente de nuevo."
                    Return resultado
                End If

                transaccion.Commit()
                resultado.Exito = True
                resultado.IdRegistro = pagoId
                resultado.MontoCobrado = monto
                resultado.MontoAbonadoCapital = resumen.CapitalAbonado
                resultado.InteresCobrado = resumen.InteresDevengado
                resultado.TipoPago = "ANTICIPO"
                resultado.NuevoSaldo = resumen.NuevoCapital
                resultado.CuotasRestantes = nuevasCuotas.Count
                resultado.Mensaje = "Anticipo registrado: B/. " & monto.ToString("N2") &
                    " (capital B/. " & resumen.CapitalAbonado.ToString("N2") & " + intereses B/. " &
                    resumen.InteresDevengado.ToString("N2") & "). Nuevo capital B/. " &
                    resumen.NuevoCapital.ToString("N2") & ", " & nuevasCuotas.Count &
                    " cuotas pendientes y ahorro estimado de B/. " & resumen.AhorroIntereses.ToString("N2") & "."
            Catch ex As Exception
                Try
                    transaccion.Rollback()
                Catch
                End Try
                resultado.Exito = False
                resultado.Mensaje = "No se pudo registrar el anticipo: " & ex.Message
            End Try
        End Using

        Return resultado
    End Function

    Public Shared Function RegistrarCancelacionAnticipada(prestamoId As Integer,
                                                          metodoPago As String,
                                                          usuarioId As Integer,
                                                          observacion As String) As ResultadoOperacion
        Dim resultado As New ResultadoOperacion() With {.Exito = False}

        Using conexion As MySqlConnection = ConexionBD.Abrir()
            Dim transaccion As MySqlTransaction = conexion.BeginTransaction()
            Try
                Dim datos As DatosPrestamo = LeerDatosPrestamo(conexion, transaccion, prestamoId, True)
                Dim mensajeEstado As String = ValidarEstado(datos.Estado)
                If mensajeEstado <> "" Then
                    transaccion.Rollback()
                    resultado.Mensaje = mensajeEstado
                    Return resultado
                End If
                If datos.CuotasPendientes.Count = 0 Then
                    transaccion.Rollback()
                    resultado.Mensaje = "El prestamo no tiene cuotas pendientes por cancelar."
                    Return resultado
                End If

                Dim devengado As Decimal = CalcularInteresDevengado(datos)
                Dim mora As Decimal = CalcularMoraVencidas(datos)
                Dim total As Decimal = Redondear(datos.SaldoCapital + devengado + mora)

                Dim comandoPago As MySqlCommand = NuevoComando(
                    "INSERT INTO pagos (prestamo_id, usuario_id, numero_cuota, monto, interes, capital, mora, " &
                    "otros_cargos, saldo_posterior, metodo_pago, tipo_pago, observacion) " &
                    "VALUES (@prestamo_id, @usuario_id, NULL, @monto, @interes, @capital, @mora, " &
                    "0, 0, @metodo, 'CANCELACION', @observacion)", conexion, transaccion)
                comandoPago.Parameters.AddWithValue("@prestamo_id", prestamoId)
                comandoPago.Parameters.AddWithValue("@usuario_id", usuarioId)
                comandoPago.Parameters.AddWithValue("@monto", total)
                comandoPago.Parameters.AddWithValue("@interes", devengado)
                comandoPago.Parameters.AddWithValue("@capital", datos.SaldoCapital)
                comandoPago.Parameters.AddWithValue("@mora", mora)
                comandoPago.Parameters.AddWithValue("@metodo", metodoPago)
                comandoPago.Parameters.AddWithValue("@observacion", If(String.IsNullOrEmpty(observacion), DBNull.Value, CType(observacion, Object)))
                comandoPago.ExecuteNonQuery()

                Dim comandoId As MySqlCommand = NuevoComando("SELECT LAST_INSERT_ID()", conexion, transaccion)
                Dim pagoId As Integer = Convert.ToInt32(comandoId.ExecuteScalar())

                Dim comandoCuotas As MySqlCommand = NuevoComando(
                    "UPDATE cuotas SET estado = 'CANCELADA' " &
                    "WHERE prestamo_id = @id AND estado IN ('PENDIENTE', 'VENCIDA')", conexion, transaccion)
                comandoCuotas.Parameters.AddWithValue("@id", prestamoId)
                If comandoCuotas.ExecuteNonQuery() <> datos.CuotasPendientes.Count Then
                    transaccion.Rollback()
                    resultado.Mensaje = "El estado de las cuotas cambio antes de cancelar. Actualice la pantalla e intente de nuevo."
                    Return resultado
                End If

                Dim comandoPrestamo As MySqlCommand = NuevoComando(
                    "UPDATE prestamos SET saldo_pendiente = 0, saldo_capital = 0, estado = 'CANCELADO', " &
                    "fecha_cancelacion = @fecha WHERE id = @id AND estado IN ('DESEMBOLSADO', 'VIGENTE', 'EN_MORA')",
                    conexion, transaccion)
                comandoPrestamo.Parameters.AddWithValue("@fecha", Date.Today)
                comandoPrestamo.Parameters.AddWithValue("@id", prestamoId)
                If comandoPrestamo.ExecuteNonQuery() <> 1 Then
                    transaccion.Rollback()
                    resultado.Mensaje = "El prestamo cambio de estado antes de cancelar. Actualice la pantalla e intente de nuevo."
                    Return resultado
                End If

                transaccion.Commit()
                resultado.Exito = True
                resultado.IdRegistro = pagoId
                resultado.MontoCobrado = total
                resultado.MontoAbonadoCapital = datos.SaldoCapital
                resultado.InteresCobrado = devengado
                resultado.MoraCobrada = mora
                resultado.TipoPago = "CANCELACION"
                resultado.NuevoSaldo = 0D
                resultado.Mensaje = "Cancelacion anticipada registrada por B/. " & total.ToString("N2") &
                    " (capital B/. " & datos.SaldoCapital.ToString("N2") & " + intereses B/. " &
                    devengado.ToString("N2") & " + mora B/. " & mora.ToString("N2") & "). El prestamo quedo CANCELADO."
            Catch ex As Exception
                Try
                    transaccion.Rollback()
                Catch
                End Try
                resultado.Exito = False
                resultado.Mensaje = "No se pudo cancelar el prestamo: " & ex.Message
            End Try
        End Using

        Return resultado
    End Function

    Private Shared Function ValidarEstado(estado As String) As String
        If estado = "DESEMBOLSADO" OrElse estado = "VIGENTE" OrElse estado = "EN_MORA" Then
            Return ""
        End If
        Select Case estado
            Case "APROBADO"
                Return "El prestamo esta aprobado pero aun no ha sido desembolsado."
            Case "PAGADO"
                Return "El prestamo ya esta PAGADO y no admite anticipos ni cancelacion."
            Case "CANCELADO"
                Return "El prestamo ya esta CANCELADO."
            Case Else
                Return "Solo se pueden anticipar o cancelar prestamos desembolsados, VIGENTES o EN_MORA. Estado actual: " & estado & "."
        End Select
    End Function

    Private Shared Function LeerDatosPrestamo(conexion As MySqlConnection,
                                              transaccion As MySqlTransaction,
                                              prestamoId As Integer,
                                              bloquear As Boolean) As DatosPrestamo
        Dim sufijo As String = If(bloquear, " FOR UPDATE", "")
        Dim comando As MySqlCommand = NuevoComando(
            "SELECT id, numero_prestamo, estado, metodo_calculo, periodicidad, tasa_interes, " &
            "saldo_capital, saldo_pendiente, total_pagar, cantidad_cuotas, fecha_inicio " &
            "FROM prestamos WHERE id = @id" & sufijo, conexion, transaccion)
        comando.Parameters.AddWithValue("@id", prestamoId)

        Dim datos As New DatosPrestamo()
        Using lector As MySqlDataReader = comando.ExecuteReader()
            If Not lector.Read() Then
                Throw New InvalidOperationException("El prestamo indicado no existe.")
            End If
            datos.Id = Convert.ToInt32(lector("id"))
            datos.NumeroPrestamo = lector("numero_prestamo").ToString()
            datos.Estado = lector("estado").ToString()
            datos.MetodoCalculo = lector("metodo_calculo").ToString()
            datos.Periodicidad = lector("periodicidad").ToString()
            datos.TasaInteres = Convert.ToDecimal(lector("tasa_interes"))
            datos.SaldoCapital = Convert.ToDecimal(lector("saldo_capital"))
            datos.SaldoPendiente = Convert.ToDecimal(lector("saldo_pendiente"))
            datos.TotalPagar = Convert.ToDecimal(lector("total_pagar"))
            datos.CantidadCuotas = Convert.ToInt32(lector("cantidad_cuotas"))
            datos.FechaInicio = Convert.ToDateTime(lector("fecha_inicio"))
        End Using

        Dim comandoCuotas As MySqlCommand = NuevoComando(
            "SELECT id, numero_cuota, fecha_vencimiento, monto_cuota, interes, capital, estado " &
            "FROM cuotas WHERE prestamo_id = @id ORDER BY numero_cuota ASC" & sufijo,
            conexion, transaccion)
        comandoCuotas.Parameters.AddWithValue("@id", prestamoId)
        Using lector As MySqlDataReader = comandoCuotas.ExecuteReader()
            While lector.Read()
                Dim cuota As New CuotaInfo() With {
                    .Id = Convert.ToInt32(lector("id")),
                    .Numero = Convert.ToInt32(lector("numero_cuota")),
                    .FechaVencimiento = Convert.ToDateTime(lector("fecha_vencimiento")),
                    .MontoCuota = Convert.ToDecimal(lector("monto_cuota")),
                    .Interes = Convert.ToDecimal(lector("interes")),
                    .Capital = Convert.ToDecimal(lector("capital")),
                    .Estado = lector("estado").ToString()
                }
                datos.Cuotas.Add(cuota)
                If cuota.Estado = "PENDIENTE" OrElse cuota.Estado = "VENCIDA" Then
                    datos.CuotasPendientes.Add(cuota)
                ElseIf cuota.Estado = "PAGADA" Then
                    datos.CuotasPagadas += 1
                    datos.TotalCuotasPagadas = Redondear(datos.TotalCuotasPagadas + cuota.MontoCuota)
                End If
            End While
        End Using

        Return datos
    End Function

    Private Shared Function ObtenerInteresesPagados(conexion As MySqlConnection,
                                                    transaccion As MySqlTransaction,
                                                    prestamoId As Integer) As Decimal
        Dim comando As MySqlCommand = NuevoComando(
            "SELECT COALESCE(SUM(interes), 0) FROM pagos WHERE prestamo_id = @id", conexion, transaccion)
        comando.Parameters.AddWithValue("@id", prestamoId)
        Return Convert.ToDecimal(comando.ExecuteScalar())
    End Function

    Private Shared Function CalcularResumen(datos As DatosPrestamo,
                                            monto As Decimal,
                                            modo As String,
                                            interesesPagados As Decimal) As ResumenAnticipo
        Dim resumen As New ResumenAnticipo()
        resumen.SaldoCapital = datos.SaldoCapital
        resumen.SaldoPendiente = datos.SaldoPendiente
        resumen.InteresesPagados = interesesPagados
        resumen.InteresDevengado = CalcularInteresDevengado(datos)
        resumen.MoraVencidas = CalcularMoraVencidas(datos)
        resumen.CuotasVencidas = datos.CuotasPendientes.Where(Function(c) c.Estado = "VENCIDA").Count()
        resumen.CapitalAbonado = Redondear(Math.Max(0D, monto - resumen.InteresDevengado))
        resumen.NuevoCapital = Redondear(Math.Max(0D, datos.SaldoCapital - resumen.CapitalAbonado))

        Dim cuotas As List(Of CuotaPrestamo) = GenerarCuotas(datos, resumen.NuevoCapital, modo)
        resumen.NuevasCuotas = cuotas.Count
        If cuotas.Count > 0 Then
            resumen.NuevaCuota = cuotas(0).Cuota
        End If
        Dim interesNuevo As Decimal = cuotas.Sum(Function(c) c.Interes)
        Dim interesPendiente As Decimal = datos.CuotasPendientes.Sum(Function(c) c.Interes)
        resumen.AhorroIntereses = Redondear(Math.Max(0D, interesPendiente - interesNuevo))
        resumen.NuevoTotalPagar = Redondear(datos.TotalCuotasPagadas + cuotas.Sum(Function(c) c.Cuota))
        Return resumen
    End Function

    Private Shared Function CalcularInteresDevengado(datos As DatosPrestamo) As Decimal
        If datos.CuotasPendientes.Count = 0 Then
            Return 0D
        End If
        Dim meses As Integer = MetodoCalculoPrestamo.MesesPorPeriodicidad(datos.Periodicidad)
        Dim fechaUltimoVencimiento As Date = datos.CuotasPendientes(0).FechaVencimiento.AddMonths(-meses)
        Dim dias As Integer = Math.Max(0, (Date.Today - fechaUltimoVencimiento.Date).Days)
        Dim diasPeriodo As Integer = meses * 30
        Dim tasaPeriodo As Decimal = (datos.TasaInteres / 100D) / (12D / CDbl(meses))
        Dim bruto As Decimal = datos.SaldoCapital * tasaPeriodo * CDbl(dias) / CDbl(diasPeriodo)
        Dim tope As Decimal = datos.CuotasPendientes(0).Interes
        Return Math.Min(Redondear(bruto), tope)
    End Function

    Private Shared Function CalcularMoraVencidas(datos As DatosPrestamo) As Decimal
        Dim total As Decimal = 0D
        For Each cuota As CuotaInfo In datos.CuotasPendientes
            If cuota.Estado = "VENCIDA" Then
                total = Redondear(total + PagoDAO.CalcularMora(cuota.MontoCuota, cuota.FechaVencimiento, Date.Today))
            End If
        Next
        Return total
    End Function

    Private Shared Function GenerarCuotas(datos As DatosPrestamo,
                                          nuevoCapital As Decimal,
                                          modo As String) As List(Of CuotaPrestamo)
        Dim pendientes As Integer = datos.CuotasPendientes.Count
        Dim nuevasCuotas As Integer = pendientes
        If modo = "REDUCIR_PLAZO" AndAlso datos.SaldoCapital > 0D Then
            Dim proporcion As Decimal = nuevoCapital / datos.SaldoCapital
            nuevasCuotas = CInt(Math.Round(CDbl(pendientes) * CDbl(proporcion), 0, MidpointRounding.AwayFromZero))
        End If
        If nuevasCuotas < 1 Then
            nuevasCuotas = 1
        End If

        Dim meses As Integer = MetodoCalculoPrestamo.MesesPorPeriodicidad(datos.Periodicidad)
        Dim maximoCuotas As Integer = MetodoCalculoPrestamo.MaximoMesesPlazo \ meses
        If nuevasCuotas > maximoCuotas Then
            nuevasCuotas = maximoCuotas
        End If

        Dim fechaInicioNueva As Date = datos.CuotasPendientes(0).FechaVencimiento.AddMonths(-meses)
        Dim motor As MetodoCalculoPrestamo = MetodoCalculoPrestamo.Crear(
            datos.MetodoCalculo, nuevoCapital, datos.TasaInteres, nuevasCuotas * meses,
            datos.Periodicidad, fechaInicioNueva)
        Return motor.GenerarAmortizacion()
    End Function

    Private Shared Sub ActualizarCuotas(conexion As MySqlConnection,
                                        transaccion As MySqlTransaction,
                                        datos As DatosPrestamo,
                                        nuevasCuotas As List(Of CuotaPrestamo))
        For i As Integer = 0 To datos.CuotasPendientes.Count - 1
            Dim destino As CuotaInfo = datos.CuotasPendientes(i)
            If i < nuevasCuotas.Count Then
                Dim generada As CuotaPrestamo = nuevasCuotas(i)
                Dim comando As MySqlCommand = NuevoComando(
                    "UPDATE cuotas SET numero_cuota = @numero, fecha_vencimiento = @fecha, monto_cuota = @monto, " &
                    "interes = @interes, capital = @capital, saldo_programado = @saldo, estado = 'PENDIENTE' " &
                    "WHERE id = @id", conexion, transaccion)
                comando.Parameters.AddWithValue("@numero", datos.CuotasPagadas + i + 1)
                comando.Parameters.AddWithValue("@fecha", generada.FechaVencimiento)
                comando.Parameters.AddWithValue("@monto", generada.Cuota)
                comando.Parameters.AddWithValue("@interes", generada.Interes)
                comando.Parameters.AddWithValue("@capital", generada.Capital)
                comando.Parameters.AddWithValue("@saldo", generada.Saldo)
                comando.Parameters.AddWithValue("@id", destino.Id)
                If comando.ExecuteNonQuery() <> 1 Then
                    Throw New InvalidOperationException("No se pudo recalcular una cuota pendiente.")
                End If
            Else
                Dim comando As MySqlCommand = NuevoComando(
                    "UPDATE cuotas SET estado = 'CANCELADA' WHERE id = @id", conexion, transaccion)
                comando.Parameters.AddWithValue("@id", destino.Id)
                comando.ExecuteNonQuery()
            End If
        Next

        For i As Integer = datos.CuotasPendientes.Count To nuevasCuotas.Count - 1
            Dim generada As CuotaPrestamo = nuevasCuotas(i)
            Dim comando As MySqlCommand = NuevoComando(
                "INSERT INTO cuotas (prestamo_id, numero_cuota, fecha_vencimiento, monto_cuota, interes, " &
                "capital, saldo_programado, estado) VALUES (@prestamo_id, @numero, @fecha, @monto, @interes, " &
                "@capital, @saldo, 'PENDIENTE')", conexion, transaccion)
            comando.Parameters.AddWithValue("@prestamo_id", datos.Id)
            comando.Parameters.AddWithValue("@numero", datos.CuotasPagadas + i + 1)
            comando.Parameters.AddWithValue("@fecha", generada.FechaVencimiento)
            comando.Parameters.AddWithValue("@monto", generada.Cuota)
            comando.Parameters.AddWithValue("@interes", generada.Interes)
            comando.Parameters.AddWithValue("@capital", generada.Capital)
            comando.Parameters.AddWithValue("@saldo", generada.Saldo)
            comando.ExecuteNonQuery()
        Next
    End Sub

    Private Shared Function TablaResumenAnticipo(datos As DatosPrestamo, resumen As ResumenAnticipo) As DataTable
        Dim tabla As New DataTable()
        tabla.Columns.Add("numero_prestamo", GetType(String))
        tabla.Columns.Add("saldo_capital", GetType(Decimal))
        tabla.Columns.Add("saldo_pendiente", GetType(Decimal))
        tabla.Columns.Add("intereses_pagados", GetType(Decimal))
        tabla.Columns.Add("interes_devengado", GetType(Decimal))
        tabla.Columns.Add("mora_vencidas", GetType(Decimal))
        tabla.Columns.Add("capital_abonado", GetType(Decimal))
        tabla.Columns.Add("nuevo_capital", GetType(Decimal))
        tabla.Columns.Add("nuevas_cuotas", GetType(Integer))
        tabla.Columns.Add("nueva_cuota", GetType(Decimal))
        tabla.Columns.Add("ahorro_intereses", GetType(Decimal))
        tabla.Columns.Add("nuevo_total_pagar", GetType(Decimal))
        tabla.Columns.Add("cuotas_vencidas", GetType(Integer))

        Dim fila As DataRow = tabla.NewRow()
        fila("numero_prestamo") = datos.NumeroPrestamo
        fila("saldo_capital") = resumen.SaldoCapital
        fila("saldo_pendiente") = resumen.SaldoPendiente
        fila("intereses_pagados") = resumen.InteresesPagados
        fila("interes_devengado") = resumen.InteresDevengado
        fila("mora_vencidas") = resumen.MoraVencidas
        fila("capital_abonado") = resumen.CapitalAbonado
        fila("nuevo_capital") = resumen.NuevoCapital
        fila("nuevas_cuotas") = resumen.NuevasCuotas
        fila("nueva_cuota") = resumen.NuevaCuota
        fila("ahorro_intereses") = resumen.AhorroIntereses
        fila("nuevo_total_pagar") = resumen.NuevoTotalPagar
        fila("cuotas_vencidas") = resumen.CuotasVencidas
        tabla.Rows.Add(fila)
        Return tabla
    End Function

    Private Shared Function NuevoComando(sql As String,
                                         conexion As MySqlConnection,
                                         transaccion As MySqlTransaction) As MySqlCommand
        Dim comando As New MySqlCommand(sql, conexion)
        If transaccion IsNot Nothing Then
            comando.Transaction = transaccion
        End If
        Return comando
    End Function

    Private Shared Function Redondear(valor As Decimal) As Decimal
        Return Math.Round(valor, 2, MidpointRounding.AwayFromZero)
    End Function

End Class
