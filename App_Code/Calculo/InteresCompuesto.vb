' ========================================================================
' FINATECH - Sistema de Gestion Financiera
' Archivo: InteresCompuesto.vb
' Metodo de interes compuesto: el interes se calcula periodo a periodo sobre el saldo insoluto (capital + intereses acumulados).
' ========================================================================

Imports System.Collections.Generic

<MetodoCalculoAttribute("InteresCompuesto", "Interes compuesto (solo simulacion, no contractual)", 5, MotivoNoAptoContrato:="El interes compuesto no puede usarse en contratos de credito porque la Ley 42/2001 prohibe el interes sobre interes.")>
Public Class InteresCompuesto
    Inherits MetodoCalculoPrestamo

    Public Sub New(monto As Decimal, tasaAnual As Decimal, plazo As Integer, periodicidad As String, fechaInicio As Date)
        MyBase.New(monto, tasaAnual, plazo, periodicidad, fechaInicio)
    End Sub

    Private ReadOnly Property TasaEfectivaPeriodo As Double
        Get
            Return Math.Pow(1.0 + CDbl(TasaAnual) / 100.0, 1.0 / PeriodosPorAnio) - 1.0
        End Get
    End Property

    Public Overrides Function CalcularCuotaReferencia() As Decimal
        Dim i As Double = TasaEfectivaPeriodo
        Dim n As Double = CDbl(CantidadCuotas)
        Return Redondear(CDbl(Monto) * i / (1.0 - Math.Pow(1.0 + i, -n)))
    End Function

    Public Overrides Function GenerarAmortizacion() As List(Of CuotaPrestamo)
        Dim cuotas As New List(Of CuotaPrestamo)()
        Dim i As Double = TasaEfectivaPeriodo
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
