Imports System.Data
Imports System.Web.UI.WebControls

' Pantalla de gestion de usuarios del sistema.
' Rol exclusivo: administrador (seccion 11: gestionar usuarios).
Partial Class UsuariosPagina
    Inherits PaginaProtegida

    Protected Sub Page_Load(sender As Object, e As EventArgs)
        ExigirRol("ADMINISTRADOR")
        If Not IsPostBack Then
            CargarGrilla()
        End If
    End Sub

    Private Sub CargarGrilla()
        gvUsuarios.DataSource = UsuarioBLL.Listar()
        gvUsuarios.DataBind()
    End Sub

    Protected Sub btnGuardar_Click(sender As Object, e As EventArgs)
        Try
            Dim id As Integer = Entero(hfUsuarioId.Value)
            Dim mensaje As String = ""
            Dim exito As Boolean

            If id > 0 Then
                ' En edicion la clave es opcional: vacia conserva la actual.
                exito = UsuarioBLL.Modificar(id, txtNombreCompleto.Text, txtEmail.Text,
                                             ddlRol.SelectedValue, ddlEstadoUsuario.SelectedValue,
                                             txtClave.Text, mensaje, UsuarioActual)
            Else
                exito = UsuarioBLL.Crear(txtUsuario.Text, txtClave.Text, txtNombreCompleto.Text,
                                         txtEmail.Text, ddlRol.SelectedValue, mensaje, UsuarioActual)
            End If

            MostrarAlerta(mensaje, If(exito, "exito", "dorado"))
            If exito Then
                LimpiarFormulario()
                CargarGrilla()
            End If
        Catch ex As Exception
            MostrarAlerta("No se pudo guardar el usuario. Detalle: " & Server.HtmlEncode(ex.Message), "dorado")
        End Try
    End Sub

    Protected Sub btnLimpiar_Click(sender As Object, e As EventArgs)
        LimpiarFormulario()
        MostrarAlerta("", "")
    End Sub

    Protected Sub gvUsuarios_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandArgument Is Nothing Then
            Return
        End If
        Dim usuarioId As Integer
        If Not Integer.TryParse(e.CommandArgument.ToString(), usuarioId) Then
            Return
        End If
        If usuarioId = UsuarioActual.Id AndAlso e.CommandName = "Estado" Then
            MostrarAlerta("No puede desactivar el usuario con el que inicio sesion.", "dorado")
            Return
        End If

        Dim mensaje As String = ""
        Try
            If e.CommandName = "Editar" Then
                CargarUsuario(usuarioId)
                Return
            End If

            If e.CommandName = "Estado" Then
                Dim tabla As DataTable = UsuarioBLL.Listar()
                Dim fila As DataRow() = tabla.Select("id = " & usuarioId)
                If fila.Length = 0 Then
                    MostrarAlerta("El usuario indicado no existe.", "dorado")
                    Return
                End If
                Dim estadoActual As String = fila(0)("estado").ToString()
                Dim estadoNuevo As String = If(estadoActual = "ACTIVO", "INACTIVO", "ACTIVO")
                Dim exito As Boolean = UsuarioBLL.CambiarEstado(usuarioId, estadoNuevo, mensaje, UsuarioActual)
                MostrarAlerta(mensaje, If(exito, "exito", "dorado"))
                CargarGrilla()
            End If
        Catch ex As Exception
            MostrarAlerta("No se pudo completar la accion. Detalle: " & Server.HtmlEncode(ex.Message), "dorado")
        End Try
    End Sub

    ' Carga los datos del usuario en el formulario para editar.
    Private Sub CargarUsuario(usuarioId As Integer)
        Dim tabla As DataTable = UsuarioBLL.Listar()
        Dim filas As DataRow() = tabla.Select("id = " & usuarioId)
        If filas.Length = 0 Then
            MostrarAlerta("El usuario indicado no existe.", "dorado")
            Return
        End If
        Dim fila As DataRow = filas(0)
        hfUsuarioId.Value = fila("id").ToString()
        txtUsuario.Text = fila("usuario").ToString()
        txtUsuario.ReadOnly = True
        txtNombreCompleto.Text = fila("nombre_completo").ToString()
        txtEmail.Text = If(fila("email") Is DBNull.Value, "", fila("email").ToString())
        ddlRol.SelectedValue = fila("rol").ToString()
        ddlEstadoUsuario.SelectedValue = fila("estado").ToString()
        txtClave.Text = ""
        MostrarAlerta("Usuario cargado en el formulario para editar. La clave queda vacia para conservar la actual.", "exito")
    End Sub

    Protected Sub gvUsuarios_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType <> DataControlRowType.DataRow Then
            Return
        End If
        Dim fila As DataRowView = TryCast(e.Row.DataItem, DataRowView)
        If fila Is Nothing Then
            Return
        End If
        Dim lnkEstado As LinkButton = TryCast(e.Row.FindControl("lnkEstado"), LinkButton)
        If lnkEstado IsNot Nothing Then
            lnkEstado.Text = If(fila("estado").ToString() = "ACTIVO", "Desactivar", "Activar")
            If Convert.ToInt32(fila("id")) = UsuarioActual.Id Then
                lnkEstado.Visible = False
            End If
        End If
    End Sub

    Private Sub LimpiarFormulario()
        hfUsuarioId.Value = "0"
        txtUsuario.Text = ""
        txtUsuario.ReadOnly = False
        txtNombreCompleto.Text = ""
        txtEmail.Text = ""
        txtClave.Text = ""
        ddlRol.SelectedValue = "CONSULTA"
        ddlEstadoUsuario.SelectedValue = "ACTIVO"
    End Sub

    Private Sub MostrarAlerta(texto As String, tipo As String)
        If texto = "" Then
            alertaUsuario.Attributes("class") = "alerta"
            alertaUsuario.InnerHtml = ""
        Else
            alertaUsuario.Attributes("class") = "alerta alerta-" & tipo & " visible"
            alertaUsuario.InnerHtml = texto
        End If
    End Sub

    Private Function Entero(valor As String) As Integer
        Dim resultado As Integer
        If Integer.TryParse(valor, resultado) Then
            Return resultado
        End If
        Return 0
    End Function

End Class
