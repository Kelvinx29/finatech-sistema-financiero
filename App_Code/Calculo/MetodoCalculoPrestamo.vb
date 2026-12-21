' ========================================================================
' FINATECH - Sistema de Gestion Financiera
' Archivo: MetodoCalculoPrestamo.vb
' Clase base abstracta del patron Strategy para metodos de calculo de interes. Define la interfaz comun (Crear, CalcularCuotaReferencia, GenerarAmortizacion) y un registro extensible de implementaciones.
' ========================================================================

Imports System.Collections.Generic
Imports System.Linq
Imports System.Reflection
Imports System.Web.Compilation

Public Class CuotaPrestamo
    Public Property Numero As Integer
    Public Property FechaVencimiento As Date
    Public Property Cuota As Decimal
    Public Property Interes As Decimal
    Public Property Capital As Decimal
    Public Property Saldo As Decimal
End Class

Public MustInherit Class MetodoCalculoPrestamo

    Public Property Monto As Decimal
    Public Property TasaAnual As Decimal
    ' Plazo en meses. La cantidad de cuotas se deriva de la periodicidad:
    ' CantidadCuotas = Plazo / MesesPorPeriodo.
    Public Property Plazo As Integer
    Public Property Periodicidad As String
    Public Property FechaInicio As Date

    Protected Sub New(monto As Decimal, tasaAnual As Decimal, plazo As Integer, periodicidad As String, fechaInicio As Date)
        If monto <= 0 Then
            Throw New ArgumentException("El monto del prestamo debe ser mayor que cero.")
        End If
        If tasaAnual <= 0 Then
            Throw New ArgumentException("La tasa de interes debe ser mayor que cero.")
        End If
        If plazo < 1 Then
            Throw New ArgumentException("El plazo debe ser al menos un mes.")
        End If
        If plazo > MaximoMesesPlazo Then
            Throw New ArgumentException("El plazo no puede superar " & MaximoMesesPlazo & " meses.")
        End If

        Me.Monto = monto
        Me.TasaAnual = tasaAnual
        Me.Plazo = plazo
        Me.Periodicidad = NormalizarPeriodicidad(periodicidad)

        Dim meses As Integer = MesesPorPeriodicidad(Me.Periodicidad)
        If plazo Mod meses <> 0 Then
            Throw New ArgumentException(
                "El plazo de " & plazo & " meses no es compatible con la periodicidad " &
                NombrePeriodicidad(Me.Periodicidad) & ": debe ser multiplo de " & meses &
                " meses (por ejemplo: " & EjemplosMultiplos(meses) & ").")
        End If

        Me.FechaInicio = fechaInicio
    End Sub

    Public MustOverride Function CalcularCuotaReferencia() As Decimal

    Public MustOverride Function GenerarAmortizacion() As List(Of CuotaPrestamo)

    Public Const MaximoMesesPlazo As Integer = 600

    Public ReadOnly Property MesesPorPeriodo As Integer
        Get
            Return MesesPorPeriodicidad(Periodicidad)
        End Get
    End Property

    ' Cantidad de cuotas que se generan para el plazo en meses y la periodicidad.
    Public ReadOnly Property CantidadCuotas As Integer
        Get
            Return Plazo \ MesesPorPeriodo
        End Get
    End Property

    Public ReadOnly Property PeriodosPorAnio As Integer
        Get
            Return 12 \ MesesPorPeriodo
        End Get
    End Property

    Public ReadOnly Property TasaPeriodo As Decimal
        Get
            Return (TasaAnual / 100D) / PeriodosPorAnio
        End Get
    End Property

    Public Function FechaDeCuota(numeroCuota As Integer) As Date
        Return FechaInicio.AddMonths(numeroCuota * MesesPorPeriodo)
    End Function

    Protected Function Redondear(valor As Double) As Decimal
        Return CDec(Math.Round(valor, 2, MidpointRounding.AwayFromZero))
    End Function

    ' Meses que abarca cada periodo de pago segun la periodicidad.
    Public Shared Function MesesPorPeriodicidad(periodicidad As String) As Integer
        If String.IsNullOrWhiteSpace(periodicidad) Then
            Return 1
        End If
        Select Case periodicidad.Trim().ToUpperInvariant()
            Case "BIMESTRAL"
                Return 2
            Case "TRIMESTRAL"
                Return 3
            Case "SEMESTRAL"
                Return 6
            Case "ANUAL"
                Return 12
            Case Else
                Return 1
        End Select
    End Function

    ' Nombre de la periodicidad para los mensajes de validacion.
    Public Shared Function NombrePeriodicidad(periodicidad As String) As String
        Select Case MesesPorPeriodicidad(periodicidad)
            Case 2
                Return "bimestral"
            Case 3
                Return "trimestral"
            Case 6
                Return "semestral"
            Case 12
                Return "anual"
            Case Else
                Return "mensual"
        End Select
    End Function

    ' Ejemplos de plazos validos para una periodicidad (4, 8, 12, 16...).
    Public Shared Function EjemplosMultiplos(meses As Integer) As String
        Dim ejemplos As New List(Of String)()
        For k As Integer = 1 To 4
            ejemplos.Add((k * meses).ToString())
        Next
        Return String.Join(", ", ejemplos)
    End Function

    Private Shared Function NormalizarPeriodicidad(periodicidad As String) As String
        If String.IsNullOrWhiteSpace(periodicidad) Then
            Return "MENSUAL"
        End If
        Dim valor As String = periodicidad.Trim().ToUpperInvariant()
        Select Case valor
            Case "MENSUAL", "BIMESTRAL", "TRIMESTRAL", "SEMESTRAL", "ANUAL"
                Return valor
            Case Else
                Throw New ArgumentException("Periodicidad no soportada: " & periodicidad)
        End Select
    End Function

    Private NotInheritable Class MetodoInfo
        Public Property Clave As String
        Public Property Tipo As Type
        Public Property Etiqueta As String
        Public Property Orden As Integer
        Public Property AptoSiempre As Boolean
        Public Property PlazoMaxContrato As Integer
        Public Property MotivoNoApto As String
    End Class

    Private Shared ReadOnly RegistroBloqueo As New Object()
    Private Shared RegistroInicializado As Boolean
    Private Shared PorClave As Dictionary(Of String, MetodoInfo)
    Private Shared Ordenados As List(Of MetodoInfo)

    Public Shared Function ListarMetodos() As List(Of String)
        EnsureRegistry()
        Return Ordenados.Select(Function(m) m.Clave).ToList()
    End Function

    Public Shared Function ListarOpcionesMetodo() As List(Of MetodoCalculoOpcion)
        EnsureRegistry()
        Return Ordenados.Select(Function(m) New MetodoCalculoOpcion() With {
            .Clave = m.Clave,
            .Etiqueta = m.Etiqueta,
            .AptoParaContrato = EsAptoParaContrato(m.Clave, m.PlazoMaxContrato),
            .PlazoMaximoContrato = m.PlazoMaxContrato
        }).ToList()
    End Function

    Public Shared Function ObtenerEtiqueta(nombreMetodo As String) As String
        Dim info As MetodoInfo = ObtenerInfo(nombreMetodo)
        If info Is Nothing Then
            Return (nombreMetodo & "").Trim()
        End If
        Return info.Etiqueta
    End Function

    Public Shared Function MetodoPorDefecto() As String
        EnsureRegistry()
        Dim preferido As MetodoInfo = Ordenados.FirstOrDefault(Function(m) m.AptoSiempre)
        If preferido IsNot Nothing Then
            Return preferido.Clave
        End If
        If Ordenados.Count > 0 Then
            Return Ordenados(0).Clave
        End If
        Return "MetodoFrances"
    End Function

    Public Shared Function EsMetodoValido(nombreMetodo As String) As Boolean
        Return ObtenerInfo(nombreMetodo) IsNot Nothing
    End Function

    Public Shared Function EsAptoParaContrato(nombreMetodo As String, plazo As Integer) As Boolean
        Dim info As MetodoInfo = ObtenerInfo(nombreMetodo)
        If info Is Nothing Then
            Return False
        End If
        If info.AptoSiempre Then
            Return True
        End If
        If info.PlazoMaxContrato > 0 AndAlso plazo <= info.PlazoMaxContrato Then
            Return True
        End If
        Return False
    End Function

    Public Shared Function MotivoNoAptoParaContrato(nombreMetodo As String, plazo As Integer) As String
        Dim info As MetodoInfo = ObtenerInfo(nombreMetodo)
        If info Is Nothing Then
            Return "Metodo de calculo no reconocido: " & nombreMetodo
        End If
        If EsAptoParaContrato(nombreMetodo, plazo) Then
            Return ""
        End If
        Return info.MotivoNoApto
    End Function

    Public Shared Function Crear(nombreMetodo As String,
                                 monto As Decimal,
                                 tasaAnual As Decimal,
                                 plazo As Integer,
                                 periodicidad As String,
                                 fechaInicio As Date) As MetodoCalculoPrestamo
        Dim argumentos As Object() = New Object() {monto, tasaAnual, plazo, periodicidad, fechaInicio}
        Dim info As MetodoInfo = ObtenerInfo(nombreMetodo)
        If info Is Nothing Then
            Dim tipoDinamico As Type = Nothing
            Try
                tipoDinamico = BuildManager.GetType((nombreMetodo & "").Trim(), False, True)
            Catch
            End Try
            If tipoDinamico IsNot Nothing AndAlso Not tipoDinamico.IsAbstract AndAlso
               GetType(MetodoCalculoPrestamo).IsAssignableFrom(tipoDinamico) Then
                Return CType(Activator.CreateInstance(tipoDinamico, argumentos), MetodoCalculoPrestamo)
            End If
            Throw New ArgumentException("Metodo de calculo no reconocido: " & nombreMetodo)
        End If
        Return CType(Activator.CreateInstance(info.Tipo, argumentos), MetodoCalculoPrestamo)
    End Function

    Private Shared Sub EnsureRegistry()
        If RegistroInicializado Then
            Return
        End If
        SyncLock RegistroBloqueo
            If RegistroInicializado Then
                Return
            End If
            Dim mapa As New Dictionary(Of String, MetodoInfo)(StringComparer.OrdinalIgnoreCase)
            For Each ensamblado As Assembly In ObtenerAssembliesCandidatas()
                For Each tipo As Type In TiposSeguros(ensamblado)
                    If tipo Is Nothing OrElse tipo.IsAbstract OrElse
                       Not GetType(MetodoCalculoPrestamo).IsAssignableFrom(tipo) Then
                        Continue For
                    End If
                    Dim atributo As MetodoCalculoAttribute =
                        TryCast(Attribute.GetCustomAttribute(tipo, GetType(MetodoCalculoAttribute), False), MetodoCalculoAttribute)
                    If atributo Is Nothing OrElse String.IsNullOrWhiteSpace(atributo.Clave) Then
                        Continue For
                    End If
                    If Not mapa.ContainsKey(atributo.Clave.Trim()) Then
                        mapa.Add(atributo.Clave.Trim(), New MetodoInfo() With {
                            .Clave = atributo.Clave.Trim(),
                            .Tipo = tipo,
                            .Etiqueta = If(String.IsNullOrWhiteSpace(atributo.Etiqueta), tipo.Name, atributo.Etiqueta),
                            .Orden = atributo.Orden,
                            .AptoSiempre = atributo.AptoContratoSiempre,
                            .PlazoMaxContrato = atributo.PlazoMaximoContrato,
                            .MotivoNoApto = atributo.MotivoNoAptoContrato
                        })
                    End If
                Next
            Next
            RegistrarRespaldo(mapa)
            PorClave = mapa
            Ordenados = mapa.Values.OrderBy(Function(m) m.Orden).ThenBy(Function(m) m.Clave).ToList()
            RegistroInicializado = True
        End SyncLock
    End Sub

    Private Shared Function ObtenerInfo(nombreMetodo As String) As MetodoInfo
        EnsureRegistry()
       Dim nombre As String = (nombreMetodo & "").Trim()
        If nombre = "" Then
            Return Nothing
        End If
        Dim info As MetodoInfo = Nothing
        If PorClave.TryGetValue(nombre, info) Then
            Return info
        End If
        Return Nothing
    End Function

    Private Shared Function ObtenerAssembliesCandidatas() As IEnumerable(Of Assembly)
        Dim lista As New List(Of Assembly)()
        Try
            lista.AddRange(AppDomain.CurrentDomain.GetAssemblies())
        Catch
        End Try
        Try
            Dim referencias As ICollection = BuildManager.GetReferencedAssemblies()
            If referencias IsNot Nothing Then
                For Each elemento As Object In referencias
                    Dim ensamblado As Assembly = TryCast(elemento, Assembly)
                    If ensamblado IsNot Nothing Then
                        lista.Add(ensamblado)
                    End If
                Next
            End If
        Catch
        End Try
        Try
            Dim tipo As Type = BuildManager.GetType("MetodoFrances", False, True)
            If tipo IsNot Nothing AndAlso tipo.Assembly IsNot Nothing Then
                lista.Add(tipo.Assembly)
            End If
        Catch
        End Try
        Return lista.Distinct()
    End Function

    Private Shared Function TiposSeguros(ensamblado As Assembly) As IEnumerable(Of Type)
        Try
            Return ensamblado.GetTypes()
        Catch ex As ReflectionTypeLoadException
            Return ex.Types.Where(Function(t) t IsNot Nothing)
        Catch
            Return Type.EmptyTypes
        End Try
    End Function

    Private Shared Sub RegistrarRespaldo(mapa As Dictionary(Of String, MetodoInfo))
        RegistrarRespaldoItem(mapa, "MetodoFrances", GetType(MetodoFrances), "Frances (cuota fija)", 1, True, 0, "")
        RegistrarRespaldoItem(mapa, "MetodoAleman", GetType(MetodoAleman), "Aleman (capital fijo)", 2, True, 0, "")
        RegistrarRespaldoItem(mapa, "MetodoAmericano", GetType(MetodoAmericano), "Americano (interes periodico)", 3, True, 0, "")
        RegistrarRespaldoItem(mapa, "InteresSimple", GetType(InteresSimple), "Interes simple (solo hasta 26 meses)", 4, False, 26, "El interes simple solo puede usarse en contratos con plazo de hasta 26 meses.")
        RegistrarRespaldoItem(mapa, "InteresCompuesto", GetType(InteresCompuesto), "Interes compuesto (solo simulacion, no contractual)", 5, False, 0, "El interes compuesto no puede usarse en contratos de credito porque la Ley 42/2001 prohibe el interes sobre interes.")
    End Sub

    Private Shared Sub RegistrarRespaldoItem(mapa As Dictionary(Of String, MetodoInfo),
                                             clave As String,
                                             tipo As Type,
                                             etiqueta As String,
                                             orden As Integer,
                                             aptoSiempre As Boolean,
                                             plazoMaximo As Integer,
                                             motivo As String)
        If Not mapa.ContainsKey(clave) Then
            mapa.Add(clave, New MetodoInfo() With {
                .Clave = clave,
                .Tipo = tipo,
                .Etiqueta = etiqueta,
                .Orden = orden,
                .AptoSiempre = aptoSiempre,
                .PlazoMaxContrato = plazoMaximo,
                .MotivoNoApto = motivo
            })
        End If
    End Sub

End Class
