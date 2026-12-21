Imports System.Data

Public Class UsuarioBLL

    Public Shared Function Autenticar(usuario As String, clave As String) As Usuario
        If String.IsNullOrWhiteSpace(usuario) OrElse String.IsNullOrWhiteSpace(clave) Then
            Return Nothing
        End If
        If usuario.Trim().Length > 30 OrElse clave.Trim().Length > 80 Then
            Return Nothing
        End If

        Dim tabla As DataTable = UsuarioDAO.ObtenerParaLogin(usuario.Trim())

        If tabla.Rows.Count = 0 Then
            Return Nothing
        End If

        Dim fila As DataRow = tabla.Rows(0)
        Dim hashGuardado As String = fila("clave_hash").ToString()
        Dim claveLimpia As String = clave.Trim()

        If Not SeguridadBLL.VerificarClave(claveLimpia, hashGuardado) Then
            Return Nothing
        End If

        ' Migra de forma transparente los hashes SHA-256 heredados a PBKDF2.
        If SeguridadBLL.EsHashHeredado(hashGuardado) Then
            Dim hashNuevo As String = SeguridadBLL.HashClave(claveLimpia)
            UsuarioDAO.CambiarClave(Convert.ToInt32(fila("id")), hashNuevo)
            hashGuardado = hashNuevo
        End If

        Return New Usuario() With {
            .Id = Convert.ToInt32(fila("id")),
            .Usuario = fila("usuario").ToString(),
            .ClaveHash = hashGuardado,
            .NombreCompleto = fila("nombre_completo").ToString(),
            .Email = If(fila("email") Is DBNull.Value, "", fila("email").ToString()),
            .Rol = fila("rol").ToString(),
            .Estado = fila("estado").ToString()
        }
    End Function

    Public Shared Function DestinoPorRol(rol As String) As String
        Select Case rol
            Case "OFICIAL_CREDITO"
                Return "~/Clientes.aspx"
            Case "CAJERO"
                Return "~/Pagos.aspx"
            Case Else
                Return "~/Default.aspx"
        End Select
    End Function

    ' Roles que el sistema permite asignar (seccion 11 del enunciado).
    Public Shared Function RolesValidos() As String()
        Return New String() {"ADMINISTRADOR", "OFICIAL_CREDITO", "CAJERO", "CONSULTA"}
    End Function

    ' Listado de usuarios para la pantalla de gestion.
    Public Shared Function Listar() As DataTable
        Return UsuarioDAO.Listar()
    End Function

    ' Crea un usuario nuevo con clave hasheada con PBKDF2 (nunca texto plano).
    Public Shared Function Crear(usuario As String, clave As String, nombreCompleto As String,
                                 email As String, rol As String, ByRef mensaje As String,
                                 Optional ejecutor As Usuario = Nothing) As Boolean
        Try
            Dim errores As List(Of String) = ValidarUsuario(usuario, clave, nombreCompleto, email, rol, 0)
            If errores.Count > 0 Then
                mensaje = String.Join(" ", errores)
                Return False
            End If
            Dim hash As String = SeguridadBLL.HashClave(clave.Trim())
            Dim nuevoId As Integer = UsuarioDAO.Insertar(usuario.Trim(), hash, nombreCompleto.Trim(), If(email, "").Trim(), rol, "ACTIVO")
            mensaje = "Usuario creado exitosamente."
            If ejecutor IsNot Nothing Then
                AuditoriaDAO.Registrar(ejecutor.Id, "USUARIOS", nuevoId, "CREAR", usuario.Trim() & " (" & rol & ")")
            End If
            Return True
        Catch ex As Exception
            mensaje = "No se pudo crear el usuario: " & ex.Message
            Return False
        End Try
    End Function

    ' Modifica los datos de un usuario y opcionalmente su clave.
    Public Shared Function Modificar(id As Integer, nombreCompleto As String, email As String,
                                     rol As String, estado As String, claveNueva As String,
                                     ByRef mensaje As String, Optional ejecutor As Usuario = Nothing) As Boolean
        Try
            If id <= 0 Then
                mensaje = "Debe seleccionar un usuario."
                Return False
            End If
            Dim errores As List(Of String) = ValidarUsuario("", claveNueva, nombreCompleto, email, rol, id)
            If errores.Count > 0 Then
                mensaje = String.Join(" ", errores)
                Return False
            End If
            If Array.IndexOf(RolesValidos(), rol) < 0 Then
                mensaje = "El rol seleccionado no es valido."
                Return False
            End If
            If estado <> "ACTIVO" AndAlso estado <> "INACTIVO" Then
                estado = "ACTIVO"
            End If

            UsuarioDAO.Actualizar(id, nombreCompleto.Trim(), If(email, "").Trim(), rol, estado)
            If Not String.IsNullOrWhiteSpace(claveNueva) Then
                UsuarioDAO.CambiarClave(id, SeguridadBLL.HashClave(claveNueva.Trim()))
            End If
            mensaje = "Usuario actualizado exitosamente."
            If ejecutor IsNot Nothing Then
                AuditoriaDAO.Registrar(ejecutor.Id, "USUARIOS", id, "MODIFICAR", nombreCompleto.Trim() & " (" & rol & ")")
            End If
            Return True
        Catch ex As Exception
            mensaje = "No se pudo actualizar el usuario: " & ex.Message
            Return False
        End Try
    End Function

    ' Activa o desactiva un usuario.
    Public Shared Function CambiarEstado(id As Integer, estado As String, ByRef mensaje As String,
                                         Optional ejecutor As Usuario = Nothing) As Boolean
        Try
            UsuarioDAO.CambiarEstado(id, estado)
            mensaje = "Usuario " & If(estado = "ACTIVO", "activado", "desactivado") & " correctamente."
            If ejecutor IsNot Nothing Then
                AuditoriaDAO.Registrar(ejecutor.Id, "USUARIOS", id, "ESTADO", estado)
            End If
            Return True
        Catch ex As Exception
            mensaje = "No se pudo cambiar el estado: " & ex.Message
            Return False
        End Try
    End Function

    Private Shared Function ValidarUsuario(usuario As String, clave As String, nombreCompleto As String,
                                           email As String, rol As String, id As Integer) As List(Of String)
        Dim errores As New List(Of String)()

        If Not String.IsNullOrEmpty(usuario) Then
            If usuario.Trim().Length < 3 OrElse usuario.Trim().Length > 30 Then
                errores.Add("El usuario debe tener entre 3 y 30 caracteres.")
            ElseIf Not ValidacionBLL.UsuarioValido(usuario) Then
                errores.Add("El usuario solo puede contener letras, numeros, punto, guion o guion bajo.")
            ElseIf UsuarioDAO.ExisteUsuario(usuario.Trim(), id) Then
                errores.Add("Ya existe un usuario con ese nombre.")
            End If
        End If

        If Not String.IsNullOrEmpty(clave) AndAlso (clave.Trim().Length < 6 OrElse clave.Trim().Length > 80) Then
            errores.Add("La clave debe tener entre 6 y 80 caracteres.")
        End If

        If String.IsNullOrWhiteSpace(nombreCompleto) OrElse nombreCompleto.Trim().Length < 3 Then
            errores.Add("El nombre completo es obligatorio (minimo 3 caracteres).")
        ElseIf nombreCompleto.Trim().Length > 120 Then
            errores.Add("El nombre completo no puede superar 120 caracteres.")
        ElseIf Not ValidacionBLL.SoloLetrasValidas(nombreCompleto) Then
            errores.Add("El nombre completo solo puede contener letras, espacios, guiones o apostrofes.")
        End If

        If Not String.IsNullOrEmpty(email) Then
            If email.Trim().Length > 120 Then
                errores.Add("El correo no puede superar 120 caracteres.")
            ElseIf Not ValidacionBLL.EmailValido(email) Then
                errores.Add("El correo electronico no es valido.")
            ElseIf UsuarioDAO.ExisteEmail(email.Trim(), id) Then
                errores.Add("Ya existe un usuario con ese correo.")
            End If
        End If

        If Not String.IsNullOrEmpty(rol) AndAlso Array.IndexOf(RolesValidos(), rol) < 0 Then
            errores.Add("El rol seleccionado no es valido.")
        End If

        Return errores
    End Function

End Class
