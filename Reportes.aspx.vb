' ========================================================================
' FINATECH - Sistema de Gestion Financiera
' Archivo: Reportes.aspx.vb
' Generador de los reportes exigidos: prestamos, saldos, pagos por periodo,
' estado de cuenta, comparativo de metodos, resumen de cartera, cuotas
' vencidas, listado de clientes y tabla de amortizacion individual.
' ========================================================================

Imports System.Data

Partial Class ReportesPagina
    Inherits PaginaProtegida

    Protected Sub Page_Load(sender As Object, e As EventArgs)
        ExigirRol("ADMINISTRADOR", "OFICIAL_CREDITO", "CAJERO", "CONSULTA")
        ' El rango de fechas de los reportes no puede superar la fecha de hoy.
        txtFechaInicio.Attributes("max") = DateTime.Today.ToString("yyyy-MM-dd")
        txtFechaFin.Attributes("max") = DateTime.Today.ToString("yyyy-MM-dd")
        If Not IsPostBack Then
            txtFechaInicio.Text = New Date(DateTime.Today.Year, DateTime.Today.Month, 1).ToString("yyyy-MM-dd")
            txtFechaFin.Text = DateTime.Today.ToString("yyyy-MM-dd")
            GenerarPrestamos("VIGENTE", "Prestamos vigentes")
        End If
    End Sub

    Protected Sub btnGenerar_Click(sender As Object, e As EventArgs)
        Try
            Select Case ddlReporte.SelectedValue
                Case "VIGENTE"
                    GenerarPrestamos("VIGENTE", "Prestamos vigentes")
                Case "PAGADO"
                    GenerarPrestamos("PAGADO", "Prestamos cancelados")
                Case "EN_MORA"
                    GenerarPrestamos("EN_MORA", "Prestamos en mora")
                Case "SALDOS"
                    GenerarPrestamos("", "Saldos pendientes")
                Case "PAGOS"
                    GenerarPagos()
                Case "ESTADO_CUENTA"
                    GenerarEstadoCuenta()
                Case "METODOS"
                    tituloResultado.InnerText = "Reporte comparativo por metodo de calculo"
                    gvReporte.DataSource = ReporteDAO.ComparativoPorMetodo()
                    gvReporte.DataBind()
                Case "RESUMEN"
                    tituloResultado.InnerText = "Resumen de cartera por producto y estado"
                    gvReporte.DataSource = ReporteDAO.ResumenCartera()
                    gvReporte.DataBind()
                Case "VENCIDAS"
                    tituloResultado.InnerText = "Cuotas vencidas"
                    gvReporte.DataSource = ReporteDAO.CuotasVencidas()
                    gvReporte.DataBind()
                Case "CLIENTES"
                    GenerarListadoClientes()
                Case "AMORTIZACION"
                    GenerarAmortizacion()
            End Select
            MostrarAlerta("", "")
        Catch ex As Exception
            gvReporte.DataSource = Nothing
            gvReporte.DataBind()
            MostrarAlerta("No se pudo generar el reporte. Detalle: " & Server.HtmlEncode(ex.Message), "dorado")
        End Try
    End Sub

    Private Sub GenerarPrestamos(estado As String, titulo As String)
        tituloResultado.InnerText = titulo
        gvReporte.DataSource = ReporteDAO.PrestamosPorEstado(estado)
        gvReporte.DataBind()
    End Sub

    Private Sub GenerarPagos()
        Dim inicio As Date
        Dim fin As Date
        If Not Date.TryParse(txtFechaInicio.Text, inicio) OrElse Not Date.TryParse(txtFechaFin.Text, fin) Then
            MostrarAlerta("Debe indicar un rango de fechas valido.", "dorado")
            Return
        End If
        If fin < inicio Then
            MostrarAlerta("La fecha final no puede ser menor que la fecha inicial.", "dorado")
            Return
        End If
        tituloResultado.InnerText = "Pagos realizados por periodo"
        gvReporte.DataSource = ReporteDAO.PagosPorPeriodo(inicio, fin)
        gvReporte.DataBind()
    End Sub

    Private Sub GenerarEstadoCuenta()
        If String.IsNullOrWhiteSpace(txtCedula.Text) Then
            MostrarAlerta("Debe indicar la cedula del cliente para generar el estado de cuenta.", "dorado")
            Return
        End If
        tituloResultado.InnerText = "Estado de cuenta por cliente"
        gvReporte.DataSource = ReporteDAO.EstadoCuentaCliente(txtCedula.Text)
        gvReporte.DataBind()
    End Sub

    Private Sub GenerarListadoClientes()
        tituloResultado.InnerText = "Listado de clientes"
        gvReporte.DataSource = ReporteDAO.ListadoClientes()
        gvReporte.DataBind()
    End Sub

    Private Sub GenerarAmortizacion()
        Dim numero As String = txtNumeroPrestamo.Text.Trim()
        If numero = "" Then
            MostrarAlerta("Debe indicar el numero de prestamo para generar la tabla de amortizacion.", "dorado")
            Return
        End If
        tituloResultado.InnerText = "Tabla de amortizacion del prestamo " & Server.HtmlEncode(numero.ToUpperInvariant())
        gvReporte.DataSource = ReporteDAO.AmortizacionPorNumero(numero)
        gvReporte.DataBind()
    End Sub

    Private Sub MostrarAlerta(texto As String, tipo As String)
        If texto = "" Then
            alertaReporte.Attributes("class") = "alerta"
            alertaReporte.InnerHtml = ""
        Else
            alertaReporte.Attributes("class") = "alerta alerta-" & tipo & " visible"
            alertaReporte.InnerHtml = texto
        End If
    End Sub

End Class
