' ========================================================================
' FINATECH - Sistema de Gestion Financiera
' Archivo: InteresSimple.vb
' Metodo de interes simple: el interes se calcula una sola vez sobre el capital inicial y se divide entre el plazo.
' ========================================================================

Imports System.Collections.Generic

<MetodoCalculoAttribute("InteresSimple", "Interes simple (solo hasta 26 meses)", 4, PlazoMaximoContrato:=26, MotivoNoAptoContrato:="El interes simple solo puede usarse en contratos con plazo de hasta 26 meses.")>
Public Class InteresSimple
    Inherits MetodoCalculoPrestamo

    Public Sub New(monto As Decimal, tasaAnual As Decimal, plazo As Integer, periodicidad As String, fechaInicio As Date)
        MyBase.New(monto, tasaAnual, plazo, periodicidad, fechaInicio)
    End Sub

    Public Overrides Function CalcularCuotaReferencia() As Decimal
        Dim capital As Decimal = Redondear(CDbl(Monto) / CDbl(CantidadCuotas))
        Return capital + Redondear(CDbl(Monto) * CDbl(TasaPeriodo))
    End Function

    Public Overrides Function GenerarAmortizacion() As List(Of CuotaPrestamo)
        Dim cuotas As New List(Of CuotaPrestamo)()
        Dim n As Integer = CantidadCuotas
        Dim capitalFijo As Decimal = Redondear(CDbl(Monto) / CDbl(n))
        Dim interesPeriodo As Decimal = Redondear(CDbl(Monto) * CDbl(TasaPeriodo))
        Dim saldo As Decimal = Monto

        For k As Integer = 1 To n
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
                .Cuota = capital + interesPeriodo,
                .Interes = interesPeriodo,
                .Capital = capital,
                .Saldo = saldo
            })
        Next

        Return cuotas
    End Function

End Class
