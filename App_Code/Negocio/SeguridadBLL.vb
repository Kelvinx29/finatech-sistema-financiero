' ========================================================================
' FINATECH - Sistema de Gestion Financiera
' Archivo: SeguridadBLL.vb
' Utilidades de seguridad: hash PBKDF2 con sal para claves nuevas,
' verificacion de hashes PBKDF2 y compatibilidad con hashes SHA-256 previos.
' ========================================================================

Imports System.Security.Cryptography
Imports System.Text

Public Class SeguridadBLL

    Private Const IteracionesPbkdf2 As Integer = 120000
    Private Const LongitudSal As Integer = 16
    Private Const LongitudHash As Integer = 32
    Private Const PrefijoPbkdf2 As String = "PBKDF2$"

    ' Genera un hash PBKDF2-SHA256 con sal aleatoria. Formato:
    ' PBKDF2$iteraciones$sal_base64$hash_base64
    Public Shared Function HashClave(clave As String) As String
        Dim sal(LongitudSal - 1) As Byte
        Using generador As RandomNumberGenerator = RandomNumberGenerator.Create()
            generador.GetBytes(sal)
        End Using

        Dim hash As Byte() = DerivarClave(clave, sal, IteracionesPbkdf2)
        Return PrefijoPbkdf2 & IteracionesPbkdf2.ToString() & "$" &
            Convert.ToBase64String(sal) & "$" & Convert.ToBase64String(hash)
    End Function

    ' Verifica una clave contra un hash PBKDF2 o contra un SHA-256 heredado.
    Public Shared Function VerificarClave(clave As String, hashGuardado As String) As Boolean
        If String.IsNullOrEmpty(hashGuardado) Then
            Return False
        End If

        If hashGuardado.StartsWith(PrefijoPbkdf2, StringComparison.OrdinalIgnoreCase) Then
            Return VerificarPbkdf2(clave, hashGuardado)
        End If

        Return ComparacionTiempoConstante(HashSHA256(clave), hashGuardado.Trim())
    End Function

    ' Los hashes de 64 caracteres hexadecimales corresponden al esquema anterior.
    Public Shared Function EsHashHeredado(hashGuardado As String) As Boolean
        Return Not String.IsNullOrEmpty(hashGuardado) AndAlso
            Not hashGuardado.StartsWith(PrefijoPbkdf2, StringComparison.OrdinalIgnoreCase)
    End Function

    ' Se conserva para verificar la semilla y migrar claves antiguas al iniciar sesion.
    Public Shared Function HashSHA256(texto As String) As String
        Using algoritmo As SHA256 = SHA256.Create()
            Dim bytes As Byte() = algoritmo.ComputeHash(Encoding.UTF8.GetBytes(texto))
            Dim cadena As New StringBuilder(bytes.Length * 2)
            For Each b As Byte In bytes
                cadena.Append(b.ToString("x2"))
            Next
            Return cadena.ToString()
        End Using
    End Function

    Private Shared Function VerificarPbkdf2(clave As String, hashGuardado As String) As Boolean
        Try
            Dim partes As String() = hashGuardado.Split("$"c)
            If partes.Length <> 4 Then
                Return False
            End If

            Dim iteraciones As Integer
            If Not Integer.TryParse(partes(1), iteraciones) OrElse iteraciones < 1 Then
                Return False
            End If

            Dim sal As Byte() = Convert.FromBase64String(partes(2))
            Dim hashEsperado As Byte() = Convert.FromBase64String(partes(3))
            If sal.Length = 0 OrElse hashEsperado.Length = 0 Then
                Return False
            End If

            Dim hashCalculado As Byte() = DerivarClave(clave, sal, iteraciones, hashEsperado.Length)
            Return ComparacionTiempoConstante(hashCalculado, hashEsperado)
        Catch
            Return False
        End Try
    End Function

    Private Shared Function DerivarClave(clave As String, sal As Byte(), iteraciones As Integer,
                                         Optional longitud As Integer = LongitudHash) As Byte()
        Using derivador As New Rfc2898DeriveBytes(clave, sal, iteraciones, HashAlgorithmName.SHA256)
            Return derivador.GetBytes(longitud)
        End Using
    End Function

    Private Shared Function ComparacionTiempoConstante(textoA As String, textoB As String) As Boolean
        If textoA Is Nothing OrElse textoB Is Nothing Then
            Return False
        End If
        Return ComparacionTiempoConstante(Encoding.UTF8.GetBytes(textoA), Encoding.UTF8.GetBytes(textoB))
    End Function

    Private Shared Function ComparacionTiempoConstante(a As Byte(), b As Byte()) As Boolean
        If a Is Nothing OrElse b Is Nothing OrElse a.Length <> b.Length Then
            Return False
        End If

        Dim diferencia As Integer = 0
        For i As Integer = 0 To a.Length - 1
            diferencia = diferencia Or (a(i) Xor b(i))
        Next
        Return diferencia = 0
    End Function

End Class
