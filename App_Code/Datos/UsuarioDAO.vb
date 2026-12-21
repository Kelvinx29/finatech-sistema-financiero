Imports System.Data
Imports MySql.Data.MySqlClient

Public Class UsuarioDAO

    ' Devuelve el usuario activo por nombre. La verificacion de la clave se hace
    ' en la capa de negocio porque PBKDF2 necesita la sal almacenada en el hash.
    Public Shared Function ObtenerParaLogin(usuario As String) As DataTable
        Dim sql As String = "SELECT id, usuario, clave_hash, nombre_completo, email, rol, estado " &
                            "FROM usuarios WHERE usuario = @usuario AND estado = 'ACTIVO'"
        Dim comando As New MySqlCommand(sql)
        comando.Parameters.AddWithValue("@usuario", usuario)
        Return ConexionBD.TraerTabla(comando)
    End Function

    Public Shared Function ObtenerPorId(id As Integer) As DataTable
        Dim sql As String = "SELECT id, usuario, nombre_completo, email, rol, estado FROM usuarios WHERE id = @id"
        Dim comando As New MySqlCommand(sql)
        comando.Parameters.AddWithValue("@id", id)
        Return ConexionBD.TraerTabla(comando)
    End Function

    ' Listado completo de usuarios del sistema para la pantalla de gestion (rol administrador).
    Public Shared Function Listar() As DataTable
        Dim sql As String =
            "SELECT id, usuario, nombre_completo, email, rol, estado, fecha_creacion " &
            "FROM usuarios ORDER BY usuario"
        Return ConexionBD.TraerTabla(New MySqlCommand(sql))
    End Function

    ' Indica si el nombre de usuario ya esta en uso.
    Public Shared Function ExisteUsuario(usuario As String, excluirId As Integer) As Boolean
        Dim sql As String = "SELECT COUNT(*) FROM usuarios WHERE usuario = @usuario AND id <> @id"
        Dim comando As New MySqlCommand(sql)
        comando.Parameters.AddWithValue("@usuario", usuario)
        comando.Parameters.AddWithValue("@id", excluirId)
        Return Convert.ToInt32(ConexionBD.ValorEscalar(comando)) > 0
    End Function

    ' Indica si el correo electronico ya esta en uso.
    Public Shared Function ExisteEmail(email As String, excluirId As Integer) As Boolean
        If String.IsNullOrEmpty(email) Then
            Return False
        End If
        Dim sql As String = "SELECT COUNT(*) FROM usuarios WHERE email = @email AND id <> @id"
        Dim comando As New MySqlCommand(sql)
        comando.Parameters.AddWithValue("@email", email)
        comando.Parameters.AddWithValue("@id", excluirId)
        Return Convert.ToInt32(ConexionBD.ValorEscalar(comando)) > 0
    End Function

    ' Crea un usuario nuevo con su clave ya hasheada con PBKDF2.
    Public Shared Function Insertar(usuario As String, claveHash As String, nombreCompleto As String,
                                    email As String, rol As String, estado As String) As Integer
        Dim sql As String =
            "INSERT INTO usuarios (usuario, clave_hash, nombre_completo, email, rol, estado) " &
            "VALUES (@usuario, @clave_hash, @nombre_completo, @email, @rol, @estado); " &
            "SELECT LAST_INSERT_ID();"
        Dim comando As New MySqlCommand(sql)
        comando.Parameters.AddWithValue("@usuario", usuario)
        comando.Parameters.AddWithValue("@clave_hash", claveHash)
        comando.Parameters.AddWithValue("@nombre_completo", nombreCompleto)
        comando.Parameters.AddWithValue("@email", If(String.IsNullOrEmpty(email), DBNull.Value, CType(email, Object)))
        comando.Parameters.AddWithValue("@rol", rol)
        comando.Parameters.AddWithValue("@estado", estado)
        Using conexion As MySqlConnection = ConexionBD.Abrir()
            comando.Connection = conexion
            Return Convert.ToInt32(comando.ExecuteScalar())
        End Using
    End Function

    ' Actualiza los datos personales, rol y estado de un usuario.
    Public Shared Sub Actualizar(id As Integer, nombreCompleto As String, email As String, rol As String, estado As String)
        Dim sql As String =
            "UPDATE usuarios SET nombre_completo = @nombre_completo, email = @email, rol = @rol, estado = @estado " &
            "WHERE id = @id"
        Dim comando As New MySqlCommand(sql)
        comando.Parameters.AddWithValue("@nombre_completo", nombreCompleto)
        comando.Parameters.AddWithValue("@email", If(String.IsNullOrEmpty(email), DBNull.Value, CType(email, Object)))
        comando.Parameters.AddWithValue("@rol", rol)
        comando.Parameters.AddWithValue("@estado", estado)
        comando.Parameters.AddWithValue("@id", id)
        ConexionBD.Ejecutar(comando)
    End Sub

    ' Cambia la clave de un usuario (clave ya hasheada).
    Public Shared Sub CambiarClave(id As Integer, claveHash As String)
        Dim sql As String = "UPDATE usuarios SET clave_hash = @clave_hash WHERE id = @id"
        Dim comando As New MySqlCommand(sql)
        comando.Parameters.AddWithValue("@clave_hash", claveHash)
        comando.Parameters.AddWithValue("@id", id)
        ConexionBD.Ejecutar(comando)
    End Sub

    ' Activa o desactiva un usuario sin tocar el resto de sus datos.
    Public Shared Sub CambiarEstado(id As Integer, estado As String)
        Dim sql As String = "UPDATE usuarios SET estado = @estado WHERE id = @id"
        Dim comando As New MySqlCommand(sql)
        comando.Parameters.AddWithValue("@estado", estado)
        comando.Parameters.AddWithValue("@id", id)
        ConexionBD.Ejecutar(comando)
    End Sub

End Class
