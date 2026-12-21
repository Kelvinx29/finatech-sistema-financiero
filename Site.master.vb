' ========================================================================
' FINATECH - Sistema de Gestion Financiera
' Archivo: Site.master.vb
' Master page: menu lateral dinamico por rol (marcado de opcion activa) y control de sesion global.
' ========================================================================

Imports System.Web.UI
Imports System.Web.UI.WebControls

Public Partial Class SiteMaster
    Inherits MasterPage

    Protected Sub Page_Load(sender As Object, e As EventArgs)
        Dim usuario As Usuario = TryCast(Session("UsuarioActual"), Usuario)

        If usuario Is Nothing Then
            lblUsuario.InnerText = "Invitado"
            lblRol.InnerText = "Sin sesion"
            lblIniciales.InnerText = "?"
            btnSalir.Visible = False
            Return
        End If

        lblUsuario.InnerText = usuario.NombreCompleto
        lblRol.InnerText = usuario.NombreRol
        lblIniciales.InnerText = Iniciales(usuario.NombreCompleto)
        btnSalir.Visible = True

        itemClientes.Visible = TieneRol(usuario, "ADMINISTRADOR", "OFICIAL_CREDITO", "CONSULTA")
        itemSolicitudes.Visible = TieneRol(usuario, "ADMINISTRADOR", "OFICIAL_CREDITO")
        itemPrestamos.Visible = TieneRol(usuario, "ADMINISTRADOR", "OFICIAL_CREDITO", "CAJERO", "CONSULTA")
        itemSimulador.Visible = TieneRol(usuario, "ADMINISTRADOR", "OFICIAL_CREDITO", "CONSULTA")
        itemPagos.Visible = TieneRol(usuario, "ADMINISTRADOR", "CAJERO", "CONSULTA")
        itemReportes.Visible = TieneRol(usuario, "ADMINISTRADOR", "OFICIAL_CREDITO", "CAJERO", "CONSULTA")
        itemProductos.Visible = TieneRol(usuario, "ADMINISTRADOR")
        itemUsuarios.Visible = TieneRol(usuario, "ADMINISTRADOR")
        seccionOperacion.Visible = itemClientes.Visible OrElse itemPagos.Visible OrElse itemReportes.Visible
        seccionAdministracion.Visible = itemProductos.Visible OrElse itemUsuarios.Visible

        MarcarActivo(lnkDashboard, "~/Default.aspx")
        MarcarActivo(lnkClientes, "~/Clientes.aspx")
        MarcarActivo(lnkSolicitudes, "~/Solicitudes.aspx")
        MarcarActivo(lnkPrestamos, "~/Prestamos.aspx")
        MarcarActivo(lnkSimulador, "~/Simulador.aspx")
        MarcarActivo(lnkPagos, "~/Pagos.aspx")
        MarcarActivo(lnkReportes, "~/Reportes.aspx")
        MarcarActivo(lnkProductos, "~/Productos.aspx")
        MarcarActivo(lnkUsuarios, "~/Usuarios.aspx")
    End Sub

    Private Function TieneRol(usuario As Usuario, ParamArray roles As String()) As Boolean
        Return Array.IndexOf(roles, usuario.Rol) >= 0
    End Function

    Private Sub MarcarActivo(enlace As HyperLink, ruta As String)
        Dim actual As String = Request.AppRelativeCurrentExecutionFilePath
        Dim destino As String = VirtualPathUtility.ToAppRelative(ruta)
        enlace.CssClass = If(String.Equals(actual, destino, StringComparison.OrdinalIgnoreCase),
                             "menu-item activo",
                             "menu-item")
    End Sub

    Private Function Iniciales(nombre As String) As String
        Dim partes As String() = (nombre & "").Trim().Split(New Char() {" "c}, StringSplitOptions.RemoveEmptyEntries)
        If partes.Length = 0 Then
            Return "?"
        End If
        If partes.Length = 1 Then
            Return partes(0).Substring(0, 1).ToUpperInvariant()
        End If
        Return (partes(0).Substring(0, 1) & partes(partes.Length - 1).Substring(0, 1)).ToUpperInvariant()
    End Function

    Protected Sub btnSalir_Click(sender As Object, e As EventArgs)
        Session.Abandon()
        Response.Redirect("~/Login.aspx", False)
        Context.ApplicationInstance.CompleteRequest()
    End Sub

End Class
