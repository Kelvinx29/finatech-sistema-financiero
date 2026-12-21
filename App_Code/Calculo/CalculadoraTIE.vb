' ========================================================================
' FINATECH - Sistema de Gestion Financiera
' Archivo: CalculadoraTIE.vb
' Calcula la Tasa de Interes Efectiva (TIE) por TIR y el costo total del
' credito usando el desembolso neto (monto aprobado - comision - gastos).
' ========================================================================

Imports System.Collections.Generic

Public Class ResumenCostosFinancieros
    Public Property NetoDesembolsado As Decimal
    Public Property TotalPagar As Decimal
    Public Property CostoTotal As Decimal
    Public Property TasaEfectiva As Decimal
End Class

Public Class CalculadoraTIE

    ' Calcula TIE, costo total y total a pagar para una operacion.
    ' La TIE se expresa como porcentaje efectivo anual.
    Public Shared Function Calcular(montoAprobado As Decimal,
                                    comision As Decimal,
                                    gastosAsociados As Decimal,
                                    tasaAnual As Decimal,
                                    plazo As Integer,
                                    periodicidad As String,
                                    metodoCalculo As String,
                                    fechaInicio As Date) As ResumenCostosFinancieros
        Dim resumen As New ResumenCostosFinancieros()
        resumen.NetoDesembolsado = Math.Round(montoAprobado - comision - gastosAsociados, 2, MidpointRounding.AwayFromZero)

        If montoAprobado <= 0D OrElse plazo < 1 Then
            Return resumen
        End If
        If resumen.NetoDesembolsado <= 0D Then
            Return resumen
        End If

        Dim calculo As MetodoCalculoPrestamo = MetodoCalculoPrestamo.Crear(
            metodoCalculo, montoAprobado, tasaAnual, plazo, periodicidad, fechaInicio)
        Dim cuotas As List(Of CuotaPrestamo) = calculo.GenerarAmortizacion()
        If cuotas Is Nothing OrElse cuotas.Count = 0 Then
            Return resumen
        End If

        Dim totalPagar As Decimal = 0D
        For Each cuota As CuotaPrestamo In cuotas
            totalPagar += cuota.Cuota
        Next

        Dim costo As Decimal = totalPagar + comision + gastosAsociados - montoAprobado
        If costo < 0D Then
            costo = 0D
        End If

        resumen.TotalPagar = Math.Round(totalPagar, 2, MidpointRounding.AwayFromZero)
        resumen.CostoTotal = Math.Round(costo, 2, MidpointRounding.AwayFromZero)
        resumen.TasaEfectiva = CalcularTasaEfectiva(resumen.NetoDesembolsado, cuotas, calculo.PeriodosPorAnio)
        Return resumen
    End Function

    ' TIR periodica por biseccion sobre el flujo: -neto en t=0 y cada cuota
    ' en su periodo. Luego se anualiza segun la periodicidad.
    Private Shared Function CalcularTasaEfectiva(neto As Decimal,
                                                 cuotas As List(Of CuotaPrestamo),
                                                 periodosPorAnio As Integer) As Decimal
        Dim baja As Double = -0.9999
        Dim alta As Double = 10.0
        Dim fBaja As Double = Vpn(neto, cuotas, baja)
        Dim fAlta As Double = Vpn(neto, cuotas, alta)

        If fBaja = 0D Then
            Return 0D
        End If
        If fBaja * fAlta > 0D Then
            Return 0D
        End If

        Dim media As Double = 0D
        For intento As Integer = 1 To 200
            media = (baja + alta) / 2.0
            Dim fMedia As Double = Vpn(neto, cuotas, media)
            If Math.Abs(fMedia) < 0.00000001 Then
                Exit For
            End If
            If fBaja * fMedia <= 0D Then
                alta = media
                fAlta = fMedia
            Else
                baja = media
                fBaja = fMedia
            End If
        Next

        If media <= -1D Then
            Return 0D
        End If

        Dim efectivaAnual As Double = Math.Pow(1.0 + media, periodosPorAnio) - 1.0
        If efectivaAnual < 0D Then
            efectivaAnual = 0D
        End If
        Return CDec(Math.Round(efectivaAnual * 100.0, 4, MidpointRounding.AwayFromZero))
    End Function

    Private Shared Function Vpn(neto As Decimal,
                                cuotas As List(Of CuotaPrestamo),
                                tasaPeriodica As Double) As Double
        Dim valor As Double = -CDbl(neto)
        For Each cuota As CuotaPrestamo In cuotas
            valor += CDbl(cuota.Cuota) / Math.Pow(1.0 + tasaPeriodica, cuota.Numero)
        Next
        Return valor
    End Function

End Class
