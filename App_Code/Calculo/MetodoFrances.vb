' ========================================================================
' FINATECH - Sistema de Gestion Financiera
' Archivo: MetodoFrances.vb
' Metodo frances (cuota constante): la cuota se mantiene fija en todo el plazo y el capital crece mientras el interes decrece.
' ========================================================================

Imports System.Collections.Generic

<MetodoCalculoAttribute("MetodoFrances", "Frances (cuota fija)", 1, AptoContratoSiempre:=True)>
Public Class MetodoFrances
    Inherits MetodoCalculoPrestamo

    Public Sub New(monto As Decimal, tasaAnual As Decimal, plazo As Integer, periodicidad As String, fechaInicio As Date)
        MyBase.New(monto, tasaAnual, plazo, periodicidad, fechaInicio)
    End Sub

    Public Overrides Function CalcularCuotaReferencia() As Decimal
        Dim i As Double = CDbl(TasaPeriodo)
        Dim n As Double = CDbl(CantidadCuotas)
        If i = 0 Then
            Return Redondear(CDbl(Monto) / n)
        End If
        Return Redondear(CDbl(Monto) * i / (1.0 - Math.Pow(1.0 + i, -n)))
    End Function

    Public Overrides Function GenerarAmortizacion() As List(Of CuotaPrestamo)
        Dim cuotas As New List(Of CuotaPrestamo)()
        Dim i As Double = CDbl(TasaPeriodo)
        Dim n As Integer = CantidadCuotas
        Dim cuotaConstante As Decimal = CalcularCuotaReferencia()
        Dim saldo As Decimal = Monto

        For k As Integer = 1 To n
            Dim interes As Decimal = Redondear(CDbl(saldo) * i)
            Dim capital As Decimal
            Dim cuotaValor As Decimal

            If k = n Then
                capital = saldo
                cuotaValor = capital + interes
            Else
                capital = cuotaConstante - interes
                cuotaValor = cuotaConstante
            End If

            saldo = saldo - capital
            If saldo < 0D Then
                saldo = 0D
            End If

            cuotas.Add(New CuotaPrestamo() With {
                .Numero = k,
                .FechaVencimiento = FechaDeCuota(k),
                .Cuota = cuotaValor,
                .Interes = interes,
                .Capital = capital,
                .Saldo = saldo
            })
        Next

        Return cuotas
    End Function

End Class
