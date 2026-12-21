' ========================================================================
' FINATECH - Sistema de Gestion Financiera
' Archivo: MetodoAleman.vb
' Metodo aleman (capital constante): el capital de cada cuota es fijo y el interes se calcula sobre el saldo insoluto, por lo que la cuota decrece.
' ========================================================================

Imports System.Collections.Generic

<MetodoCalculoAttribute("MetodoAleman", "Aleman (capital fijo)", 2, AptoContratoSiempre:=True)>
Public Class MetodoAleman
    Inherits MetodoCalculoPrestamo

    Public Sub New(monto As Decimal, tasaAnual As Decimal, plazo As Integer, periodicidad As String, fechaInicio As Date)
        MyBase.New(monto, tasaAnual, plazo, periodicidad, fechaInicio)
    End Sub

    Public Overrides Function CalcularCuotaReferencia() As Decimal
        Dim i As Double = CDbl(TasaPeriodo)
        Dim capital As Decimal = Redondear(CDbl(Monto) / CDbl(CantidadCuotas))
        Return capital + Redondear(CDbl(Monto) * i)
    End Function

    Public Overrides Function GenerarAmortizacion() As List(Of CuotaPrestamo)
        Dim cuotas As New List(Of CuotaPrestamo)()
        Dim i As Double = CDbl(TasaPeriodo)
        Dim n As Integer = CantidadCuotas
        Dim capitalFijo As Decimal = Redondear(CDbl(Monto) / CDbl(n))
        Dim saldo As Decimal = Monto

        For k As Integer = 1 To n
            Dim interes As Decimal = Redondear(CDbl(saldo) * i)
            Dim capital As Decimal

            If k = n Then
                capital = saldo
            Else
                capital = capitalFijo
            End If

            saldo = saldo - capital
            If saldo < 0D Then
                saldo = 0D
            End If

            cuotas.Add(New CuotaPrestamo() With {
                .Numero = k,
                .FechaVencimiento = FechaDeCuota(k),
                .Cuota = capital + interes,
                .Interes = interes,
                .Capital = capital,
                .Saldo = saldo
            })
        Next

        Return cuotas
    End Function

End Class
