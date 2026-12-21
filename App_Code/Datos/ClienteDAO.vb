Imports System.Data
Imports MySql.Data.MySqlClient

Public Class ClienteDAO

    Public Shared Function Listar() As DataTable
        Dim sql As String =
            "SELECT c.id, c.tipo_persona, c.cedula, c.nombre, c.segundo_nombre, c.apellidos, c.segundo_apellido, " &
            "c.sexo, c.estado_civil, " &
            "c.email, c.telefono, c.estado, c.direccion, c.informacion_laboral, c.ingresos, c.referencias, " &
            "p.nombre AS provincia, d.nombre AS distrito, co.nombre AS corregimiento, " &
            "c.provincia_id, c.distrito_id, c.corregimiento_id " &
            "FROM clientes c " &
            "INNER JOIN provincias p ON p.id = c.provincia_id " &
            "INNER JOIN distritos d ON d.id = c.distrito_id " &
            "INNER JOIN corregimientos co ON co.id = c.corregimiento_id " &
            "ORDER BY c.fecha_registro DESC"
        Return ConexionBD.TraerTabla(New MySqlCommand(sql))
    End Function

    Public Shared Function ExisteCedula(cedula As String, clienteExcluirId As Integer) As Boolean
        Dim sql As String = "SELECT COUNT(*) FROM clientes WHERE cedula = @cedula AND id <> @id"
        Dim comando As New MySqlCommand(sql)
        comando.Parameters.AddWithValue("@cedula", cedula)
        comando.Parameters.AddWithValue("@id", clienteExcluirId)
        Return Convert.ToInt32(ConexionBD.ValorEscalar(comando)) > 0
    End Function

    ' Listado de clientes activos, para los listados de seleccion.
    Public Shared Function ListarActivos() As DataTable
        Dim sql As String =
            "SELECT c.id, c.cedula, CONCAT_WS(' ', c.nombre, c.segundo_nombre, c.apellidos, c.segundo_apellido) AS nombre_completo " &
            "FROM clientes c WHERE c.estado <> 'INACTIVO' " &
            "ORDER BY c.apellidos, c.segundo_apellido, c.nombre, c.segundo_nombre"
        Return ConexionBD.TraerTabla(New MySqlCommand(sql))
    End Function

    ' Obtiene un cliente por identificador para cargar el formulario en modo edicion.
    Public Shared Function ObtenerPorId(id As Integer) As DataTable
        Dim sql As String =
            "SELECT id, tipo_persona, cedula, nombre, segundo_nombre, apellidos, segundo_apellido, sexo, estado_civil, email, telefono, " &
            "fecha_nacimiento, provincia_id, distrito_id, corregimiento_id, direccion, informacion_laboral, " &
            "ingresos, referencias, estado " &
            "FROM clientes WHERE id = @id"
        Dim comando As New MySqlCommand(sql)
        comando.Parameters.AddWithValue("@id", id)
        Return ConexionBD.TraerTabla(comando)
    End Function

    ' Actualiza todos los datos de un cliente existente.
    Public Shared Sub Actualizar(cliente As Cliente)
        Dim sql As String =
            "UPDATE clientes SET tipo_persona = @tipo_persona, cedula = @cedula, nombre = @nombre, " &
            "segundo_nombre = @segundo_nombre, apellidos = @apellidos, segundo_apellido = @segundo_apellido, " &
            "sexo = @sexo, estado_civil = @estado_civil, email = @email, " &
            "telefono = @telefono, fecha_nacimiento = @fecha_nacimiento, provincia_id = @provincia_id, " &
            "distrito_id = @distrito_id, corregimiento_id = @corregimiento_id, direccion = @direccion, " &
            "informacion_laboral = @informacion_laboral, ingresos = @ingresos, referencias = @referencias " &
            "WHERE id = @id"
        Dim comando As New MySqlCommand(sql)
        comando.Parameters.AddWithValue("@tipo_persona", cliente.TipoPersona)
        comando.Parameters.AddWithValue("@cedula", cliente.Cedula)
        comando.Parameters.AddWithValue("@nombre", cliente.Nombre)
        comando.Parameters.AddWithValue("@segundo_nombre", If(String.IsNullOrEmpty(cliente.SegundoNombre), DBNull.Value, CType(cliente.SegundoNombre, Object)))
        comando.Parameters.AddWithValue("@apellidos", cliente.Apellidos)
        comando.Parameters.AddWithValue("@segundo_apellido", If(String.IsNullOrEmpty(cliente.SegundoApellido), DBNull.Value, CType(cliente.SegundoApellido, Object)))
        comando.Parameters.AddWithValue("@sexo", cliente.Sexo)
        comando.Parameters.AddWithValue("@estado_civil", cliente.EstadoCivil)
        comando.Parameters.AddWithValue("@email", If(String.IsNullOrEmpty(cliente.Email), DBNull.Value, CType(cliente.Email, Object)))
        comando.Parameters.AddWithValue("@telefono", If(String.IsNullOrEmpty(cliente.Telefono), DBNull.Value, CType(cliente.Telefono, Object)))
        comando.Parameters.AddWithValue("@fecha_nacimiento", If(cliente.FechaNacimiento.HasValue, CType(cliente.FechaNacimiento.Value, Object), DBNull.Value))
        comando.Parameters.AddWithValue("@provincia_id", cliente.ProvinciaId)
        comando.Parameters.AddWithValue("@distrito_id", cliente.DistritoId)
        comando.Parameters.AddWithValue("@corregimiento_id", cliente.CorregimientoId)
        comando.Parameters.AddWithValue("@direccion", If(String.IsNullOrEmpty(cliente.Direccion), DBNull.Value, CType(cliente.Direccion, Object)))
        comando.Parameters.AddWithValue("@informacion_laboral", If(String.IsNullOrEmpty(cliente.InformacionLaboral), DBNull.Value, CType(cliente.InformacionLaboral, Object)))
        comando.Parameters.AddWithValue("@ingresos", If(cliente.Ingresos.HasValue, CType(cliente.Ingresos.Value, Object), DBNull.Value))
        comando.Parameters.AddWithValue("@referencias", If(String.IsNullOrEmpty(cliente.Referencias), DBNull.Value, CType(cliente.Referencias, Object)))
        comando.Parameters.AddWithValue("@id", cliente.Id)
        ConexionBD.Ejecutar(comando)
    End Sub

    ' Activa o desactiva un cliente (requisito: desactivar clientes).
    Public Shared Sub CambiarEstado(id As Integer, estado As String)
        Dim sql As String = "UPDATE clientes SET estado = @estado WHERE id = @id"
        Dim comando As New MySqlCommand(sql)
        comando.Parameters.AddWithValue("@estado", estado)
        comando.Parameters.AddWithValue("@id", id)
        ConexionBD.Ejecutar(comando)
    End Sub

    Public Shared Function Insertar(cliente As Cliente) As Integer
        Dim sql As String =
            "INSERT INTO clientes (tipo_persona, cedula, nombre, segundo_nombre, apellidos, segundo_apellido, sexo, estado_civil, email, telefono, fecha_nacimiento, " &
            "provincia_id, distrito_id, corregimiento_id, direccion, informacion_laboral, ingresos, referencias, estado) " &
            "VALUES (@tipo_persona, @cedula, @nombre, @segundo_nombre, @apellidos, @segundo_apellido, @sexo, @estado_civil, @email, @telefono, @fecha_nacimiento, " &
            "@provincia_id, @distrito_id, @corregimiento_id, @direccion, @informacion_laboral, @ingresos, @referencias, @estado); " &
            "SELECT LAST_INSERT_ID();"
        Dim comando As New MySqlCommand(sql)
        comando.Parameters.AddWithValue("@tipo_persona", cliente.TipoPersona)
        comando.Parameters.AddWithValue("@cedula", cliente.Cedula)
        comando.Parameters.AddWithValue("@nombre", cliente.Nombre)
        comando.Parameters.AddWithValue("@segundo_nombre", If(String.IsNullOrEmpty(cliente.SegundoNombre), DBNull.Value, CType(cliente.SegundoNombre, Object)))
        comando.Parameters.AddWithValue("@apellidos", cliente.Apellidos)
        comando.Parameters.AddWithValue("@segundo_apellido", If(String.IsNullOrEmpty(cliente.SegundoApellido), DBNull.Value, CType(cliente.SegundoApellido, Object)))
        comando.Parameters.AddWithValue("@sexo", cliente.Sexo)
        comando.Parameters.AddWithValue("@estado_civil", cliente.EstadoCivil)
        comando.Parameters.AddWithValue("@email", If(String.IsNullOrEmpty(cliente.Email), DBNull.Value, CType(cliente.Email, Object)))
        comando.Parameters.AddWithValue("@telefono", If(String.IsNullOrEmpty(cliente.Telefono), DBNull.Value, CType(cliente.Telefono, Object)))
        comando.Parameters.AddWithValue("@fecha_nacimiento", If(cliente.FechaNacimiento.HasValue, CType(cliente.FechaNacimiento.Value, Object), DBNull.Value))
        comando.Parameters.AddWithValue("@provincia_id", cliente.ProvinciaId)
        comando.Parameters.AddWithValue("@distrito_id", cliente.DistritoId)
        comando.Parameters.AddWithValue("@corregimiento_id", cliente.CorregimientoId)
        comando.Parameters.AddWithValue("@direccion", If(String.IsNullOrEmpty(cliente.Direccion), DBNull.Value, CType(cliente.Direccion, Object)))
        comando.Parameters.AddWithValue("@informacion_laboral", If(String.IsNullOrEmpty(cliente.InformacionLaboral), DBNull.Value, CType(cliente.InformacionLaboral, Object)))
        comando.Parameters.AddWithValue("@ingresos", If(cliente.Ingresos.HasValue, CType(cliente.Ingresos.Value, Object), DBNull.Value))
        comando.Parameters.AddWithValue("@referencias", If(String.IsNullOrEmpty(cliente.Referencias), DBNull.Value, CType(cliente.Referencias, Object)))
        comando.Parameters.AddWithValue("@estado", cliente.Estado)

        Using conexion As MySqlConnection = ConexionBD.Abrir()
            comando.Connection = conexion
            Return Convert.ToInt32(comando.ExecuteScalar())
        End Using
    End Function

End Class
