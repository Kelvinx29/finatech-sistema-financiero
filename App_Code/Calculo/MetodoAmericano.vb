' ========================================================================
' FINATECH - Sistema de Gestion Financiera
' Archivo: MetodoAmericano.vb
' Metodo americano: solo se pagan intereses en las cuotas intermedias y el capital se amortiza en la ultima cuota.
' ========================================================================

Imports System.Collections.Generic

<MetodoCalculoAttribute("MetodoAmericano", "Americano (interes periodico)", 3, AptoContratoSiempre:=True)>
Public Class MetodoAmericano
    Inherits MetodoCalculoPrestamo

    Public Sub New(monto As Decimal, tasaAnual As Decimal, plazo As Integer, periodicidad As String, fechaInicio As Date)
        MyBase.New(monto, tasaAnual, plazo, periodicidad, fechaInicio)
    End Sub

    Public Overrides Function CalcularCuotaReferencia() As Decimal
        Return Redondear(CDbl(Monto) * CDbl(TasaPeriodo))
    End Function

    Public Overrides Function GenerarAmortizacion() As List(Of CuotaPrestamo)
        Dim cuotas As New List(Of CuotaPrestamo)()
        Dim i As Double = CDbl(TasaPeriodo)
        Dim n As Integer = CantidadCuotas
        Dim interesPeriodo As Decimal = Redondear(CDbl(Monto) * i)
        Dim saldo As Decimal = Monto

        For k As Integer = 1 To n
            Dim capital As Decimal
            Dim cuotaValor As Decimal

            If k = n Then
                capital = saldo
                cuotaValor = capital + interesPeriodo
                saldo = 0D
            Else
                capital = 0D
                cuotaValor = interesPeriodo
            End If

            cuotas.Add(New CuotaPrestamo() With {
                .Numero = k,
                .FechaVencimiento = FechaDeCuota(k),
                .Cuota = cuotaValor,
                .Interes = interesPeriodo,
                .Capital = capital,
                .Saldo = saldo
            })
        Next

        Return cuotas
    End Function

End Class
