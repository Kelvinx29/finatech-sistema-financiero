Imports System.Data
Imports MySql.Data.MySqlClient

' Acceso a datos de la tabla productos_financieros.
' Permite administrar los productos que ofrece la empresa (requisito 3 y 11).
Public Class ProductoDAO

    ' Listado completo de productos financieros.
    Public Shared Function Listar() As DataTable
        Dim sql As String =
            "SELECT id, nombre, descripcion, monto_minimo, monto_maximo, tasa_base, comision_fija, comision_porcentaje, gastos_fijos, " &
            "metodo_calculo, plazo_minimo, plazo_maximo, estado " &
            "FROM productos_financieros ORDER BY nombre"
        Return ConexionBD.TraerTabla(New MySqlCommand(sql))
    End Function

    ' Solo los productos activos, para los listados de seleccion.
    Public Shared Function ListarActivos() As DataTable
        Dim sql As String =
            "SELECT id, nombre, monto_minimo, monto_maximo, tasa_base, comision_fija, comision_porcentaje, gastos_fijos, " &
            "metodo_calculo, plazo_minimo, plazo_maximo " &
            "FROM productos_financieros WHERE estado = 'ACTIVO' ORDER BY nombre"
        Return ConexionBD.TraerTabla(New MySqlCommand(sql))
    End Function

    ' Obtiene un producto por su identificador.
    Public Shared Function ObtenerPorId(id As Integer) As DataTable
        Dim sql As String =
            "SELECT id, nombre, descripcion, monto_minimo, monto_maximo, tasa_base, comision_fija, comision_porcentaje, gastos_fijos, " &
            "metodo_calculo, plazo_minimo, plazo_maximo, estado " &
            "FROM productos_financieros WHERE id = @id"
        Dim comando As New MySqlCommand(sql)
        comando.Parameters.AddWithValue("@id", id)
        Return ConexionBD.TraerTabla(comando)
    End Function

    ' Indica si ya existe un producto con el mismo nombre (evita duplicados).
    Public Shared Function ExisteNombre(nombre As String, excluirId As Integer) As Boolean
        Dim sql As String = "SELECT COUNT(*) FROM productos_financieros WHERE nombre = @nombre AND id <> @id"
        Dim comando As New MySqlCommand(sql)
        comando.Parameters.AddWithValue("@nombre", nombre)
        comando.Parameters.AddWithValue("@id", excluirId)
        Return Convert.ToInt32(ConexionBD.ValorEscalar(comando)) > 0
    End Function

    ' Inserta un producto nuevo y devuelve su identificador.
    Public Shared Function Insertar(producto As ProductoFinanciero) As Integer
        Dim sql As String =
            "INSERT INTO productos_financieros (nombre, descripcion, monto_minimo, monto_maximo, tasa_base, " &
            "comision_fija, comision_porcentaje, gastos_fijos, metodo_calculo, plazo_minimo, plazo_maximo, estado) " &
            "VALUES (@nombre, @descripcion, @monto_minimo, @monto_maximo, @tasa_base, " &
            "@comision_fija, @comision_porcentaje, @gastos_fijos, @metodo_calculo, @plazo_minimo, @plazo_maximo, @estado); " &
            "SELECT LAST_INSERT_ID();"
        Dim comando As New MySqlCommand(sql)
        CompletarParametros(comando, producto)
        Using conexion As MySqlConnection = ConexionBD.Abrir()
            comando.Connection = conexion
            Return Convert.ToInt32(comando.ExecuteScalar())
        End Using
    End Function

    ' Actualiza los datos de un producto existente.
    Public Shared Sub Actualizar(producto As ProductoFinanciero)
        Dim sql As String =
            "UPDATE productos_financieros SET nombre = @nombre, descripcion = @descripcion, " &
            "monto_minimo = @monto_minimo, monto_maximo = @monto_maximo, tasa_base = @tasa_base, " &
            "comision_fija = @comision_fija, comision_porcentaje = @comision_porcentaje, gastos_fijos = @gastos_fijos, metodo_calculo = @metodo_calculo, " &
            "plazo_minimo = @plazo_minimo, plazo_maximo = @plazo_maximo, estado = @estado " &
            "WHERE id = @id"
        Dim comando As New MySqlCommand(sql)
        CompletarParametros(comando, producto)
        comando.Parameters.AddWithValue("@id", producto.Id)
        ConexionBD.Ejecutar(comando)
    End Sub

    ' Activa o desactiva un producto sin modificar sus datos.
    Public Shared Sub CambiarEstado(id As Integer, estado As String)
        Dim sql As String = "UPDATE productos_financieros SET estado = @estado WHERE id = @id"
        Dim comando As New MySqlCommand(sql)
        comando.Parameters.AddWithValue("@estado", estado)
        comando.Parameters.AddWithValue("@id", id)
        ConexionBD.Ejecutar(comando)
    End Sub

    Private Shared Sub CompletarParametros(comando As MySqlCommand, producto As ProductoFinanciero)
        comando.Parameters.AddWithValue("@nombre", producto.Nombre)
        comando.Parameters.AddWithValue("@descripcion", If(String.IsNullOrEmpty(producto.Descripcion), DBNull.Value, CType(producto.Descripcion, Object)))
        comando.Parameters.AddWithValue("@monto_minimo", producto.MontoMinimo)
        comando.Parameters.AddWithValue("@monto_maximo", producto.MontoMaximo)
        comando.Parameters.AddWithValue("@tasa_base", producto.TasaBase)
        comando.Parameters.AddWithValue("@comision_fija", producto.ComisionFija)
        comando.Parameters.AddWithValue("@comision_porcentaje", producto.ComisionPorcentaje)
        comando.Parameters.AddWithValue("@gastos_fijos", producto.GastosFijos)
        comando.Parameters.AddWithValue("@metodo_calculo", producto.MetodoCalculo)
        comando.Parameters.AddWithValue("@plazo_minimo", producto.PlazoMinimo)
        comando.Parameters.AddWithValue("@plazo_maximo", producto.PlazoMaximo)
        comando.Parameters.AddWithValue("@estado", producto.Estado)
    End Sub

End Class
