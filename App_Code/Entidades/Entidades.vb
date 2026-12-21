Imports System

Public Class Usuario
    Public Property Id As Integer
    Public Property Usuario As String
    Public Property ClaveHash As String
    Public Property NombreCompleto As String
    Public Property Email As String
    Public Property Rol As String
    Public Property Estado As String

    Public ReadOnly Property EsAdministrador As Boolean
        Get
            Return Rol = "ADMINISTRADOR"
        End Get
    End Property

    Public ReadOnly Property NombreRol As String
        Get
            Select Case Rol
                Case "ADMINISTRADOR"
                    Return "Administrador"
                Case "OFICIAL_CREDITO"
                    Return "Oficial de Credito"
                Case "CAJERO"
                    Return "Cajero"
                Case Else
                    Return "Consulta"
            End Select
        End Get
    End Property
End Class

Public Class Cliente
    Public Property Id As Integer
    Public Property TipoPersona As String
    Public Property Cedula As String
    Public Property Nombre As String
    Public Property SegundoNombre As String
    Public Property Apellidos As String
    Public Property SegundoApellido As String
    Public Property Sexo As String
    Public Property EstadoCivil As String
    Public Property Email As String
    Public Property Telefono As String
    Public Property FechaNacimiento As Date?
    Public Property ProvinciaId As Integer
    Public Property DistritoId As Integer
    Public Property CorregimientoId As Integer
    Public Property Direccion As String
    Public Property InformacionLaboral As String
    Public Property Ingresos As Decimal?
    Public Property Referencias As String
    Public Property Estado As String

    Public ReadOnly Property NombreCompleto As String
        Get
            Dim resultado As String = (Nombre & " " & SegundoNombre & " " & Apellidos & " " & SegundoApellido).Trim()
            While resultado.Contains("  ")
                resultado = resultado.Replace("  ", " ")
            End While
            Return resultado
        End Get
    End Property
End Class

Public Class Prestamo
    Public Property Id As Integer
    Public Property NumeroPrestamo As String
    Public Property ClienteId As Integer
    Public Property ProductoFinancieroId As Integer
    Public Property SolicitudId As Integer?
    Public Property UsuarioId As Integer
    Public Property FechaSolicitud As Date
    Public Property FechaAprobacion As Date?
    Public Property FechaDesembolso As Date?
    Public Property MontoSolicitado As Decimal
    Public Property MontoAprobado As Decimal
    Public Property Monto As Decimal
    Public Property TasaInteres As Decimal
    Public Property TipoTasa As String
    Public Property Plazo As Integer
    Public Property Periodicidad As String
    Public Property MetodoCalculo As String
    Public Property FechaInicio As Date
    Public Property FechaPrimerPago As Date
    Public Property CantidadCuotas As Integer
    Public Property Comision As Decimal
    Public Property GastosAsociados As Decimal
    Public Property TotalPagar As Decimal
    Public Property SaldoPendiente As Decimal
    Public Property SaldoCapital As Decimal
    Public Property MontoNeto As Decimal
    Public Property TasaEfectiva As Decimal?
    Public Property CostoTotal As Decimal
    Public Property Estado As String
End Class

Public Class Pago
    Public Property Id As Integer
    Public Property PrestamoId As Integer
    Public Property UsuarioId As Integer
    Public Property NumeroCuota As Integer?
    Public Property Monto As Decimal
    Public Property MetodoPago As String
    Public Property FechaPago As Date
    Public Property Observacion As String
End Class

' Solicitud de prestamo registrada por el oficial de credito.
Public Class Solicitud
    Public Property Id As Integer
    Public Property ClienteId As Integer
    Public Property ProductoFinancieroId As Integer
    Public Property UsuarioId As Integer
    Public Property MontoSolicitado As Decimal
    Public Property MontoAprobado As Decimal?
    Public Property Plazo As Integer
    Public Property TasaInteres As Decimal
    Public Property TipoTasa As String
    Public Property Comision As Decimal
    Public Property GastosAsociados As Decimal
    Public Property Periodicidad As String
    Public Property MetodoCalculo As String
    Public Property TasaEfectiva As Decimal?
    Public Property CostoTotal As Decimal?
    Public Property Estado As String
    Public Property FechaSolicitud As Date
    Public Property FechaDecision As Date?
    Public Property Observacion As String
End Class

' Producto financiero ofrecido por la empresa (tasa base y rangos).
Public Class ProductoFinanciero
    Public Property Id As Integer
    Public Property Nombre As String
    Public Property Descripcion As String
    Public Property MontoMinimo As Decimal
    Public Property MontoMaximo As Decimal
    Public Property TasaBase As Decimal
    Public Property ComisionFija As Decimal
    Public Property ComisionPorcentaje As Decimal
    Public Property GastosFijos As Decimal
    Public Property MetodoCalculo As String
    Public Property PlazoMinimo As Integer
    Public Property PlazoMaximo As Integer
    Public Property Estado As String
End Class
