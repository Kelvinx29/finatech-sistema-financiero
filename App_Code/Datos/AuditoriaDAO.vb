Imports System.Data
Imports MySql.Data.MySqlClient

' Clase encargada de registrar las operaciones importantes del sistema
' en la tabla auditoria_operaciones (requisito 15 del proyecto: registro de operaciones).
Public Class AuditoriaDAO

    ' Inserta una fila de auditoria. Nunca lanza excepciones para no
    ' interrumpir la operacion principal que se esta registrando.
    Public Shared Sub Registrar(usuarioId As Integer, entidad As String, entidadId As Integer?, accion As String, detalle As String)
        Try
            Dim sql As String =
                "INSERT INTO auditoria_operaciones (usuario_id, entidad, entidad_id, accion, detalle) " &
                "VALUES (@usuario_id, @entidad, @entidad_id, @accion, @detalle)"
            Dim comando As New MySqlCommand(sql)
            comando.Parameters.AddWithValue("@usuario_id", If(usuarioId > 0, CType(usuarioId, Object), DBNull.Value))
            comando.Parameters.AddWithValue("@entidad", Truncar(entidad, 60))
            comando.Parameters.AddWithValue("@entidad_id", If(entidadId.HasValue, CType(entidadId.Value, Object), DBNull.Value))
            comando.Parameters.AddWithValue("@accion", Truncar(accion, 60))
            comando.Parameters.AddWithValue("@detalle", If(String.IsNullOrEmpty(detalle), DBNull.Value, CType(Truncar(detalle, 500), Object)))
            ConexionBD.Ejecutar(comando)
        Catch
            ' El fallo de auditoria no debe romper el flujo de la aplicacion.
        End Try
    End Sub

    ' Consulta las ultimas operaciones registradas para el dashboard administrativo.
    Public Shared Function Listar(ultimas As Integer) As DataTable
        Dim sql As String =
            "SELECT a.id, a.fecha_operacion, u.nombre_completo AS usuario, a.entidad, a.entidad_id, a.accion, a.detalle " &
            "FROM auditoria_operaciones a " &
            "LEFT JOIN usuarios u ON u.id = a.usuario_id " &
            "ORDER BY a.fecha_operacion DESC LIMIT " & ultimas
        Return ConexionBD.TraerTabla(New MySqlCommand(sql))
    End Function

    Private Shared Function Truncar(valor As String, maximo As Integer) As String
        Dim texto As String = If(valor, "").Trim()
        If texto.Length > maximo Then
            Return texto.Substring(0, maximo)
        End If
        Return texto
    End Function

End Class
