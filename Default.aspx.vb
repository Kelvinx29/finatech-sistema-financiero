' ========================================================================
' FINATECH - Sistema de Gestion Financiera
' Archivo: Default.aspx.vb
' Pagina principal con el tablero de indicadores (KPI) del sistema financiero.
' ========================================================================

Partial Class _Default
    Inherits PaginaProtegida

    Protected Sub Page_Load(sender As Object, e As EventArgs)
        ExigirRol("ADMINISTRADOR", "OFICIAL_CREDITO", "CAJERO", "CONSULTA")
        If Not IsPostBack Then
            CargarKPIs()
        End If
    End Sub

    Private Sub CargarKPIs()
        Try
            Dim kpis As System.Collections.Generic.Dictionary(Of String, Decimal) = PrestamoBLL.KPIs()

            kpiPrestamos.InnerText = kpis("prestamos_vigentes").ToString("N0")
            kpiCartera.InnerText = PrestamoBLL.FormatoMoneda(kpis("cartera_pendiente"))
            kpiMora.InnerText = PrestamoBLL.FormatoMoneda(kpis("total_mora"))
            kpiClientes.InnerText = kpis("clientes_activos").ToString("N0")
            kpiClientesMora.InnerText = kpis("clientes_mora").ToString("N0")
            kpiOrigen.InnerText = PrestamoBLL.FormatoMoneda(kpis("cartera_origen"))
            kpiPagosMes.InnerText = PrestamoBLL.FormatoMoneda(kpis("pagos_mes"))
        Catch ex As Exception
            pnlKPIs.Visible = False
            alertaDashboard.Attributes("class") = "alerta alerta-dorado visible"
            alertaDashboard.InnerHtml = "No fue posible consultar la informacion del tablero. Verifique que el servidor de base de datos este activo o contacte al administrador."
        End Try
    End Sub

End Class
