' ========================================================================
' FINATECH - Sistema de Gestion Financiera
' Archivo: PaginaProtegida.vb
' Clase base de todas las paginas protegidas: controla sesion y roles con ExigirRol / TieneRol / UsuarioActual y expulsa usuarios no autenticados.
' ========================================================================

Imports System.Web.UI

Public MustInherit Class PaginaProtegida
    Inherits Page

    ' Vincula el ViewState a la sesion: un formulario capturado en otra sesion
    ' no puede reutilizarse contra esta aplicacion (mitigacion CSRF adicional).
    Protected Overrides Sub OnInit(e As System.EventArgs)
        MyBase.OnInit(e)
        If Session IsNot Nothing Then
            ViewStateUserKey = Session.SessionID
        End If
    End Sub

    Protected Overrides Sub OnPreInit(e As System.EventArgs)
        MyBase.OnPreInit(e)
        If Session("UsuarioActual") Is Nothing Then
            ' endResponse:=True detiene el ciclo de vida para que ninguna
            ' pagina ejecute su Page_Load ni emita otra redireccion.
            Response.Redirect("~/Login.aspx", True)
        End If
    End Sub

    Protected ReadOnly Property UsuarioActual As Usuario
        Get
            Return TryCast(Session("UsuarioActual"), Usuario)
        End Get
    End Property

    Protected Function TieneRol(ParamArray roles As String()) As Boolean
        Dim usuario As Usuario = UsuarioActual
        If usuario Is Nothing Then
            Return False
        End If
        Return Array.IndexOf(roles, usuario.Rol) >= 0
    End Function

    Protected Sub ExigirRol(ParamArray roles As String())
        If UsuarioActual Is Nothing Then
            Response.Redirect("~/Login.aspx", True)
        End If
        If Not TieneRol(roles) Then
            Response.Redirect("~/Default.aspx", True)
        End If
    End Sub

End Class
