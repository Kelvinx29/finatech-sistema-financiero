Imports System.Text.RegularExpressions

' Validaciones de formato de caracteres compartidas por las capas de negocio.
' Complementan las validaciones de longitud y rango ya existentes en cada BLL.
Public Class ValidacionBLL

    ' Letras con o sin acentos, enie, espacio, apostrofe o guion interno.
    ' Ejemplos validos: Maria Jose, De la Cruz, O'Connor, Jean-Pierre.
    Private Shared ReadOnly PatronSoloLetras As New Regex(
        "^[a-zA-Z\u00C0-\u024F]+(?:[ '-][a-zA-Z\u00C0-\u024F]+)*$",
        RegexOptions.Compiled)

    ' Usuario de acceso: letras, numeros, punto, guion o guion bajo.
    Private Shared ReadOnly PatronUsuario As New Regex(
        "^[a-zA-Z0-9._-]+$",
        RegexOptions.Compiled)

    ' Correo electronico basico.
    Private Shared ReadOnly PatronEmail As New Regex(
        "^[^@\s]+@[^@\s]+\.[^@\s]{2,}$",
        RegexOptions.Compiled)

    ' Numero de prestamo generado por el sistema: PRST-######.
    Private Shared ReadOnly PatronNumeroPrestamo As New Regex(
        "^PRST-\d{6}$",
        RegexOptions.IgnoreCase Or RegexOptions.Compiled)

    Public Shared Function SoloLetrasValidas(valor As String) As Boolean
        If String.IsNullOrWhiteSpace(valor) Then
            Return False
        End If
        Return PatronSoloLetras.IsMatch(valor.Trim())
    End Function

    Public Shared Function UsuarioValido(valor As String) As Boolean
        If String.IsNullOrWhiteSpace(valor) Then
            Return False
        End If
        Return PatronUsuario.IsMatch(valor.Trim())
    End Function

    Public Shared Function EmailValido(valor As String) As Boolean
        If String.IsNullOrWhiteSpace(valor) Then
            Return True
        End If
        Return PatronEmail.IsMatch(valor.Trim())
    End Function

    Public Shared Function NumeroPrestamoValido(valor As String) As Boolean
        If String.IsNullOrWhiteSpace(valor) Then
            Return False
        End If
        Return PatronNumeroPrestamo.IsMatch(valor.Trim())
    End Function

End Class
