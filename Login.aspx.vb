' ========================================================================
' FINATECH - Sistema de Gestion Financiera
' Archivo: Login.aspx.vb
' Autenticacion de usuarios. Registra LOGIN y LOGIN_FALLIDO en la auditoria y redirige segun el rol.
' ========================================================================

Partial Class LoginPagina
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs)
        If Not IsPostBack Then
            Dim usuarioExistente As Usuario = TryCast(Session("UsuarioActual"), Usuario)
            If usuarioExistente IsNot Nothing Then
                RedirigirPorRol(usuarioExistente)
            End If
        End If
    End Sub

    Protected Sub btnIngresar_Click(sender As Object, e As EventArgs)
        Dim usuario As Usuario = Nothing

        Try
            usuario = UsuarioBLL.Autenticar(txtUsuario.Text, txtClave.Text)
        Catch ex As Exception
            alertaLogin.Attributes("class") = "alerta alerta-dorado visible"
            alertaLogin.InnerHtml = "No fue posible iniciar sesion en este momento. Intente de nuevo o contacte al administrador."
            Return
        End Try

        If usuario Is Nothing Then
            AuditoriaDAO.Registrar(0, "USUARIO", Nothing, "LOGIN_FALLIDO", "Intento con usuario: " & txtUsuario.Text.Trim())
            alertaLogin.Attributes("class") = "alerta alerta-dorado visible"
            alertaLogin.InnerHtml = "Usuario o clave incorrectos, o la cuenta se encuentra inactiva."
            Return
        End If

        ' Limpia cualquier estado previo antes de autenticar para no reutilizar
        ' datos de una sesion anterior en el mismo navegador.
        Session.Clear()
        Session("UsuarioActual") = usuario
        AuditoriaDAO.Registrar(usuario.Id, "USUARIO", usuario.Id, "LOGIN", "Inicio de sesion exitoso")
        RedirigirPorRol(usuario)
    End Sub

    Private Sub RedirigirPorRol(usuario As Usuario)
        Response.Redirect(UsuarioBLL.DestinoPorRol(usuario.Rol), False)
        Context.ApplicationInstance.CompleteRequest()
    End Sub

End Class
