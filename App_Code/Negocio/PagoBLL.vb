Imports System.Collections.Generic
Imports System.Data

Public Class PagoBLL

    Private Shared ReadOnly MetodosValidos As String() = {"EFECTIVO", "TRANSFERENCIA", "TARJETA", "DEPOSITO"}

    ' Cuotas que aun se pueden cobrar del prestamo, ordenadas de la mas antigua
    ' a la mas nueva (solo PENDIENTE y VENCIDA).
    Public Shared Function ListarCuotasCobrables(prestamoId As Integer) As DataTable
        If prestamoId <= 0 Then
            Return New DataTable()
        End If
        Return PagoDAO.ListarCuotasCobrables(prestamoId)
    End Function

    ' Datos exactos de la cuota seleccionada para mostrarlos en campos bloqueados.
    Public Shared Function ObtenerCuotaCobrable(prestamoId As Integer, cuotaId As Integer) As DataTable
        If prestamoId <= 0 OrElse cuotaId <= 0 Then
            Return New DataTable()
        End If
        Return PagoDAO.ObtenerCuotaCobrable(prestamoId, cuotaId)
    End Function

    ' Mora vigente de una cuota a la fecha de hoy: 2% mensual proporcional
    ' a los dias de atraso, 0.00 si aun no vence.
    Public Shared Function CalcularMora(montoCuota As Decimal, fechaVencimiento As Date) As Decimal
        Return PagoDAO.CalcularMora(montoCuota, fechaVencimiento, Date.Today)
    End Function

    ' Actualiza cuotas vencidas y el estado EN_MORA/VIGENTE del prestamo.
    Public Shared Sub ActualizarEstadosVencidos(prestamoId As Integer)
        If prestamoId > 0 Then
            PagoDAO.ActualizarEstadosVencidos(prestamoId)
        End If
    End Sub

    ' Registra el pago de una cuota. El monto de la cuota, el interes y el
    ' capital los toma PagoDAO directamente de la tabla cuotas dentro de la
    ' transaccion; el cliente solo puede agregar otros cargos.
    Public Shared Function Registrar(prestamoId As Integer,
                                     cuotaId As Integer,
                                     metodoPago As String,
                                     usuarioId As Integer,
                                     otrosCargos As Decimal,
                                     observacion As String) As ResultadoOperacion
        If prestamoId <= 0 Then
            Return New ResultadoOperacion() With {
                .Exito = False,
                .Mensaje = "Debe indicar un prestamo valido."
            }
        End If

        If cuotaId <= 0 Then
            Return New ResultadoOperacion() With {
                .Exito = False,
                .Mensaje = "Debe seleccionar la cuota que desea pagar."
            }
        End If

        If otrosCargos < 0D Then
            Return New ResultadoOperacion() With {
                .Exito = False,
                .Mensaje = "Los otros cargos no pueden ser negativos."
            }
        End If

        If otrosCargos > 999999999.99D Then
            Return New ResultadoOperacion() With {
                .Exito = False,
                .Mensaje = "Los otros cargos no pueden superar B/. 999,999,999.99."
            }
        End If

        If Not String.IsNullOrWhiteSpace(observacion) AndAlso observacion.Trim().Length > 200 Then
            Return New ResultadoOperacion() With {
                .Exito = False,
                .Mensaje = "La observacion no puede superar 200 caracteres."
            }
        End If

        Dim metodo As String = If(metodoPago, "EFECTIVO").Trim().ToUpperInvariant()
        If Array.IndexOf(MetodosValidos, metodo) < 0 Then
            metodo = "EFECTIVO"
        End If

        Dim resultado As ResultadoOperacion =
            PagoDAO.RegistrarPago(prestamoId, cuotaId, metodo, usuarioId,
                                  Math.Round(otrosCargos, 2, MidpointRounding.AwayFromZero),
                                  If(observacion, "").Trim())

        ' Registro de auditoria del pago efectivo (requisito 15).
        If resultado.Exito Then
            AuditoriaDAO.Registrar(usuarioId, "PAGOS", resultado.IdRegistro, "REGISTRAR",
                                   "Pago B/. " & resultado.MontoCobrado.ToString("N2") &
                                   " al prestamo #" & prestamoId & " (cuota #" & resultado.NumeroCuota & ")")
        End If
        Return resultado
    End Function

    Private Shared ReadOnly ModosAnticipoValidos As String() = {"REDUCIR_PLAZO", "REDUCIR_CUOTA"}

    Public Shared Function ObtenerResumenAnticipo(prestamoId As Integer,
                                                   monto As Decimal,
                                                   modo As String) As DataTable
        Dim errorValidacion As String = ValidarAnticipo(prestamoId, monto, modo, "")
        If errorValidacion <> "" Then
            Return New DataTable()
        End If
        Return PagoAnticipadoDAO.ObtenerResumenAnticipo(prestamoId, monto, modo)
    End Function

    Public Shared Function ObtenerResumenCancelacion(prestamoId As Integer) As DataTable
        If prestamoId <= 0 Then
            Return New DataTable()
        End If
        Return PagoAnticipadoDAO.ObtenerResumenCancelacion(prestamoId)
    End Function

    Public Shared Function RegistrarPagoAnticipado(prestamoId As Integer,
                                                   monto As Decimal,
                                                   modo As String,
                                                   metodoPago As String,
                                                   usuarioId As Integer,
                                                   observacion As String) As ResultadoOperacion
        Dim errorValidacion As String = ValidarAnticipo(prestamoId, monto, modo, observacion)
        If errorValidacion <> "" Then
            Return New ResultadoOperacion() With {.Exito = False, .Mensaje = errorValidacion}
        End If

        Dim resultado As ResultadoOperacion = PagoAnticipadoDAO.RegistrarPagoAnticipado(
            prestamoId, Math.Round(monto, 2, MidpointRounding.AwayFromZero), modo,
            NormalizarMetodoPago(metodoPago), usuarioId, If(observacion, "").Trim())

        If resultado.Exito Then
            AuditoriaDAO.Registrar(usuarioId, "PAGOS", resultado.IdRegistro, "PAGO_ANTICIPADO",
                "Abono B/. " & resultado.MontoCobrado.ToString("N2") & " al prestamo #" & prestamoId &
                "; capital B/. " & resultado.MontoAbonadoCapital.ToString("N2") &
                "; saldo B/. " & resultado.NuevoSaldo.ToString("N2") & "; modo " & modo)
            AuditoriaDAO.Registrar(usuarioId, "PRESTAMOS", prestamoId, "RECALCULAR_AMORTIZACION",
                "Nueva tabla de amortizacion con " & resultado.CuotasRestantes & " cuotas pendientes")
        End If
        Return resultado
    End Function

    Public Shared Function CancelarAnticipadamente(prestamoId As Integer,
                                                   metodoPago As String,
                                                   usuarioId As Integer,
                                                   observacion As String) As ResultadoOperacion
        If prestamoId <= 0 Then
            Return New ResultadoOperacion() With {.Exito = False, .Mensaje = "Debe indicar un prestamo valido."}
        End If
        If Not String.IsNullOrWhiteSpace(observacion) AndAlso observacion.Trim().Length > 200 Then
            Return New ResultadoOperacion() With {.Exito = False, .Mensaje = "La observacion no puede superar 200 caracteres."}
        End If

        Dim resultado As ResultadoOperacion = PagoAnticipadoDAO.RegistrarCancelacionAnticipada(
            prestamoId, NormalizarMetodoPago(metodoPago), usuarioId, If(observacion, "").Trim())

        If resultado.Exito Then
            AuditoriaDAO.Registrar(usuarioId, "PAGOS", resultado.IdRegistro, "CANCELACION_ANTICIPADA",
                "Total B/. " & resultado.MontoCobrado.ToString("N2") & " = capital B/. " &
                resultado.MontoAbonadoCapital.ToString("N2") & " + intereses B/. " &
                resultado.InteresCobrado.ToString("N2") & " + mora B/. " & resultado.MoraCobrada.ToString("N2"))
            AuditoriaDAO.Registrar(usuarioId, "PRESTAMOS", prestamoId, "CANCELAR",
                "Prestamo cancelado antes del vencimiento con saldo en cero")
        End If
        Return resultado
    End Function

    Private Shared Function ValidarAnticipo(prestamoId As Integer,
                                            monto As Decimal,
                                            modo As String,
                                            observacion As String) As String
        If prestamoId <= 0 Then
            Return "Debe indicar un prestamo valido."
        End If
        If monto < 0.01D OrElse monto > 999999999.99D Then
            Return "El monto del anticipo debe estar entre 0.01 y 999,999,999.99."
        End If
        If Array.IndexOf(ModosAnticipoValidos, If(modo, "").Trim().ToUpperInvariant()) < 0 Then
            Return "Seleccione un modo de anticipo valido."
        End If
        If Not String.IsNullOrWhiteSpace(observacion) AndAlso observacion.Trim().Length > 200 Then
            Return "La observacion no puede superar 200 caracteres."
        End If
        Return ""
    End Function

    Private Shared Function NormalizarMetodoPago(metodoPago As String) As String
        Dim metodo As String = If(metodoPago, "EFECTIVO").Trim().ToUpperInvariant()
        If Array.IndexOf(MetodosValidos, metodo) < 0 Then
            Return "EFECTIVO"
        End If
        Return metodo
    End Function

    Public Shared Function ListarPrestamosDesembolsados() As DataTable
        Return PagoDAO.ListarPrestamosDesembolsados()
    End Function

    Public Shared Function BuscarPrestamo(numeroPrestamo As String) As DataTable
        If String.IsNullOrWhiteSpace(numeroPrestamo) Then
            Return Nothing
        End If
        If numeroPrestamo.Trim().Length > 20 Then
            Return Nothing
        End If
        Return PrestamoDAO.BuscarPorNumero(numeroPrestamo.Trim().ToUpperInvariant())
    End Function

    Public Shared Function Historial(prestamoId As Integer) As DataTable
        Return PagoDAO.ListarPorPrestamo(prestamoId)
    End Function

End Class
