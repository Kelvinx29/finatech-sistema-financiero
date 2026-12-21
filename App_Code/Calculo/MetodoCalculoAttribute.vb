Imports System.Collections.Generic

<AttributeUsage(AttributeTargets.Class, AllowMultiple:=False, Inherited:=False)>
Public NotInheritable Class MetodoCalculoAttribute
    Inherits Attribute

    Public Property Clave As String
    Public Property Etiqueta As String
    Public Property Orden As Integer
    Public Property AptoContratoSiempre As Boolean
    Public Property PlazoMaximoContrato As Integer
    Public Property MotivoNoAptoContrato As String

    Public Sub New(clave As String, etiqueta As String, orden As Integer)
        Me.Clave = clave
        Me.Etiqueta = etiqueta
        Me.Orden = orden
        Me.AptoContratoSiempre = False
        Me.PlazoMaximoContrato = 0
        Me.MotivoNoAptoContrato = ""
    End Sub
End Class

Public Class MetodoCalculoOpcion
    Public Property Clave As String
    Public Property Etiqueta As String
    Public Property AptoParaContrato As Boolean
    Public Property PlazoMaximoContrato As Integer
End Class
