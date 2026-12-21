Imports System.Data

Public Class PrestamoBLL

    Public Shared Function ValidarSimulacion(monto As Decimal, tasa As Decimal, plazo As Integer,
                                             Optional periodicidad As String = "MENSUAL") As String
        If monto <= 0 Then
            Return "El monto debe ser mayor que cero."
        End If
        If monto > 999999999.99D Then
            Return "El monto no puede superar B/. 999,999,999.99."
        End If
        If tasa <= 0 Then
            Return "La tasa de interes debe ser mayor que cero."
        End If
        If tasa > 100D Then
            Return "La tasa de interes no puede superar 100%."
        End If
        If plazo < 1 OrElse plazo > MetodoCalculoPrestamo.MaximoMesesPlazo Then
            Return "El plazo debe estar entre 1 y " & MetodoCalculoPrestamo.MaximoMesesPlazo & " meses."
        End If

        ' Regla de negocio: el plazo en meses debe ser divisible entre los meses
        ' que abarca la periodicidad, para que las cuotas sean un entero exacto.
        Dim meses As Integer = MetodoCalculoPrestamo.MesesPorPeriodicidad(periodicidad)
        If meses > 1 AndAlso plazo Mod meses <> 0 Then
            Return "El plazo de " & plazo & " meses no es compatible con la periodicidad " &
                   MetodoCalculoPrestamo.NombrePeriodicidad(periodicidad) & " (cada " & meses &
                   " meses). Indique un plazo multiplo de " & meses & " meses (por ejemplo: " &
                   MetodoCalculoPrestamo.EjemplosMultiplos(meses) & ")."
        End If

        Return ""
    End Function

    Public Shared Function FormatoMoneda(valor As Decimal) As String
        Return "B/." & valor.ToString("N2")
    End Function

    Public Shared Function Listar() As DataTable
        Return PrestamoDAO.Listar()
    End Function

    ' Listado de prestamos con filtro opcional de estado y cedula.
    Public Shared Function Listar(estado As String, cedula As String) As DataTable
        Return PrestamoDAO.ListarFiltrado(estado, cedula)
    End Function

    ' Cuotas registradas de un prestamo (tabla de amortizacion individual).
    Public Shared Function ListarCuotas(prestamoId As Integer) As DataTable
        Return PrestamoDAO.ListarCuotas(prestamoId)
    End Function

    ' Detalle completo de un prestamo para la pantalla de consulta.
    Public Shared Function ObtenerDetalle(prestamoId As Integer) As DataTable
        Return PrestamoDAO.ObtenerDetalle(prestamoId)
    End Function

    ' Registra el desembolso de un prestamo aprobado y genera su amortizacion.
    Public Shared Function Desembolsar(prestamoId As Integer, fechaDesembolso As Date,
                                       usuario As Usuario, ByRef mensaje As String) As Boolean
        Dim resultado As ResultadoOperacion = PrestamoDAO.Desembolsar(prestamoId, fechaDesembolso, usuario.Id)
        mensaje = resultado.Mensaje
        If resultado.Exito Then
            AuditoriaDAO.Registrar(usuario.Id, "PRESTAMOS", prestamoId, "DESEMBOLSAR",
                                   "Desembolso del " & fechaDesembolso.ToString("dd/MM/yyyy") & ". " & resultado.Mensaje)
        End If
        Return resultado.Exito
    End Function

    ' Registra un refinanciamiento: crea un nuevo prestamo por el saldo
    ' pendiente y marca el original como REFINANCIADO (requisito 3).
    Public Shared Function Refinanciar(prestamoId As Integer, usuario As Usuario, ByRef mensaje As String) As Boolean
        Dim resultado As ResultadoOperacion = PrestamoDAO.Refinanciar(prestamoId, usuario.Id)
        mensaje = resultado.Mensaje
        If resultado.Exito Then
            AuditoriaDAO.Registrar(usuario.Id, "PRESTAMOS", prestamoId, "REFINANCIAR",
                                   "Nuevo prestamo id " & resultado.IdRegistro & " por saldo pendiente")
        End If
        Return resultado.Exito
    End Function

    Public Shared Function CancelarAnticipadamente(prestamoId As Integer,
                                                   metodoPago As String,
                                                   usuario As Usuario,
                                                   ByRef mensaje As String) As Boolean
        Dim resultado As ResultadoOperacion = PagoBLL.CancelarAnticipadamente(
            prestamoId, metodoPago, usuario.Id, "Cancelacion desde consulta de prestamos")
        mensaje = resultado.Mensaje
        Return resultado.Exito
    End Function

    Public Shared Function KPIs() As System.Collections.Generic.Dictionary(Of String, Decimal)
        Return PrestamoDAO.ObtenerKPIs()
    End Function

End Class
