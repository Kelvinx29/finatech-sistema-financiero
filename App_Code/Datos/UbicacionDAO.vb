' ========================================================================
' FINATECH - Sistema de Gestion Financiera
' Archivo: UbicacionDAO.vb
' DAO de ubicaciones de Panama: consulta provincias, distritos y corregimientos para los formularios de clientes.
' ========================================================================

Imports System.Collections.Generic
Imports System.Data
Imports MySql.Data.MySqlClient

Public Class OpcionUbicacion
    Public Property Id As Integer
    Public Property Nombre As String
End Class

Public Class UbicacionDAO

    Public Shared Function ListarProvincias() As List(Of OpcionUbicacion)
        Return LeerOpciones("SELECT id, nombre FROM provincias ORDER BY nombre")
    End Function

    Public Shared Function ListarDistritos(provinciaId As Integer) As List(Of OpcionUbicacion)
        Return LeerOpciones("SELECT id, nombre FROM distritos WHERE provincia_id = @provinciaId ORDER BY nombre", "@provinciaId", provinciaId)
    End Function

    Public Shared Function ListarCorregimientos(distritoId As Integer) As List(Of OpcionUbicacion)
        Return LeerOpciones("SELECT id, nombre FROM corregimientos WHERE distrito_id = @distritoId ORDER BY nombre", "@distritoId", distritoId)
    End Function

    Public Shared Function DistritoPerteneceAProvincia(distritoId As Integer, provinciaId As Integer) As Boolean
        Dim comando As New MySqlCommand("SELECT COUNT(*) FROM distritos WHERE id = @distritoId AND provincia_id = @provinciaId")
        comando.Parameters.AddWithValue("@distritoId", distritoId)
        comando.Parameters.AddWithValue("@provinciaId", provinciaId)
        Return Convert.ToInt32(ConexionBD.ValorEscalar(comando)) > 0
    End Function

    Public Shared Function CorregimientoPerteneceADistrito(corregimientoId As Integer, distritoId As Integer) As Boolean
        Dim comando As New MySqlCommand("SELECT COUNT(*) FROM corregimientos WHERE id = @corregimientoId AND distrito_id = @distritoId")
        comando.Parameters.AddWithValue("@corregimientoId", corregimientoId)
        comando.Parameters.AddWithValue("@distritoId", distritoId)
        Return Convert.ToInt32(ConexionBD.ValorEscalar(comando)) > 0
    End Function

    Private Shared Function LeerOpciones(sql As String) As List(Of OpcionUbicacion)
        Dim tabla As DataTable = ConexionBD.TraerTabla(New MySqlCommand(sql))
        Return Convertir(tabla)
    End Function

    Private Shared Function LeerOpciones(sql As String, nombreParametro As String, valor As Integer) As List(Of OpcionUbicacion)
        Dim comando As New MySqlCommand(sql)
        comando.Parameters.AddWithValue(nombreParametro, valor)
        Dim tabla As DataTable = ConexionBD.TraerTabla(comando)
        Return Convertir(tabla)
    End Function

    Private Shared Function Convertir(tabla As DataTable) As List(Of OpcionUbicacion)
        Dim lista As New List(Of OpcionUbicacion)()
        For Each fila As DataRow In tabla.Rows
            lista.Add(New OpcionUbicacion() With {
                .Id = Convert.ToInt32(fila("id")),
                .Nombre = fila("nombre").ToString()
            })
        Next
        Return lista
    End Function

End Class
