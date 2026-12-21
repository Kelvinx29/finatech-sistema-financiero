' ========================================================================
' FINATECH - Sistema de Gestion Financiera
' Archivo: ConexionBD.vb
' Capa de acceso unico a MySQL/MariaDB. Centraliza la cadena de conexion (Web.config FinancieraDB) y ofrece TraerTabla, Ejecutar y ValorEscalar.
' ========================================================================

Imports System.Configuration
Imports System.Data
Imports MySql.Data.MySqlClient

Public Class ConexionBD

    Public Shared Function CadenaConexion() As String
        Dim referencia As ConnectionStringSettings = ConfigurationManager.ConnectionStrings("FinancieroDB")
        If referencia Is Nothing OrElse String.IsNullOrWhiteSpace(referencia.ConnectionString) Then
            Throw New InvalidOperationException("No se encontro la cadena de conexion FinancieroDB en Web.config.")
        End If
        Return referencia.ConnectionString
    End Function

    Public Shared Function Abrir() As MySqlConnection
        Dim conexion As New MySqlConnection(CadenaConexion())
        conexion.Open()
        Return conexion
    End Function

    Public Shared Function TraerTabla(comando As MySqlCommand) As DataTable
        Using conexion As MySqlConnection = Abrir()
            comando.Connection = conexion
            Using adaptador As New MySqlDataAdapter(comando)
                Dim tabla As New DataTable()
                adaptador.Fill(tabla)
                Return tabla
            End Using
        End Using
    End Function

    Public Shared Function Ejecutar(comando As MySqlCommand) As Integer
        Using conexion As MySqlConnection = Abrir()
            comando.Connection = conexion
            Return comando.ExecuteNonQuery()
        End Using
    End Function

    Public Shared Function ValorEscalar(comando As MySqlCommand) As Object
        Using conexion As MySqlConnection = Abrir()
            comando.Connection = conexion
            Dim resultado As Object = comando.ExecuteScalar()
            If resultado Is Nothing OrElse resultado Is DBNull.Value Then
                Return Nothing
            End If
            Return resultado
        End Using
    End Function

End Class
