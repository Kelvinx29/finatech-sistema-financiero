Imports System
Imports System.Collections.Generic

' Logica de negocio del ciclo de solicitudes de prestamo:
' registro, evaluacion, aprobacion, rechazo y formalizacion (seccion 7).
Public Class SolicitudBLL

    Private Shared ReadOnly PeriodicidadesValidas As String() = {"MENSUAL", "BIMESTRAL", "TRIMESTRAL", "SEMESTRAL", "ANUAL"}
    Private Shared ReadOnly TiposTasaValidos As String() = {"FIJA", "VARIABLE"}

    ' Valida los datos de una solicitud nueva antes de guardarla.
    Public Shared Function Validar(solicitud As Solicitud) As List(Of String)
        Dim errores As New List(Of String)()

        If solicitud.ClienteId <= 0 Then
            errores.Add("Debe seleccionar el cliente.")
        Else
            errores.AddRange(ValidarEdadCliente(solicitud.ClienteId))
        End If
        If solicitud.ProductoFinancieroId <= 0 Then
            errores.Add("Debe seleccionar el producto financiero.")
        End If

        Dim errorPrestamo As String = PrestamoBLL.ValidarSimulacion(solicitud.MontoSolicitado, solicitud.TasaInteres,
                                                                    solicitud.Plazo, solicitud.Periodicidad)
        If errorPrestamo <> "" Then
            errores.Add(errorPrestamo)
        End If

        If Array.IndexOf(PeriodicidadesValidas, Normalizar(solicitud.Periodicidad)) < 0 Then
            errores.Add("La periodicidad seleccionada no es valida.")
        End If

        If Array.IndexOf(TiposTasaValidos, Normalizar(solicitud.TipoTasa)) < 0 Then
            errores.Add("El tipo de tasa seleccionado no es valido.")
        End If

        If Not MetodoCalculoPrestamo.EsMetodoValido(solicitud.MetodoCalculo) Then
            errores.Add("El metodo de calculo seleccionado no es valido.")
        End If

        If Not String.IsNullOrWhiteSpace(solicitud.Observacion) AndAlso solicitud.Observacion.Trim().Length > 250 Then
            errores.Add("La observacion no puede superar 250 caracteres.")
        End If

        Return errores
    End Function

    ' Registra una solicitud nueva en estado SOLICITUD.
    Public Shared Function Registrar(solicitud As Solicitud, ByRef mensaje As String) As Boolean
        Try
            Dim errores As List(Of String) = Validar(solicitud)
            If errores.Count > 0 Then
                mensaje = String.Join(" ", errores)
                Return False
            End If

            solicitud.Periodicidad = Normalizar(solicitud.Periodicidad)
            solicitud.TipoTasa = Normalizar(solicitud.TipoTasa)
            If solicitud.TipoTasa = "" Then
                solicitud.TipoTasa = "FIJA"
            End If
            solicitud.MetodoCalculo = (solicitud.MetodoCalculo & "").Trim()
            solicitud.Observacion = If(solicitud.Observacion, "").Trim()

            ' Verifica monto, plazo, tasa y cargos fijos del producto.
            Dim errorProducto As String = ValidarContraProducto(solicitud)
            If errorProducto <> "" Then
                mensaje = errorProducto
                Return False
            End If

            solicitud.Id = SolicitudDAO.Insertar(solicitud)
            mensaje = "Solicitud registrada con exito."
            AuditoriaDAO.Registrar(solicitud.UsuarioId, "SOLICITUDES", solicitud.Id, "REGISTRAR",
                                   "Solicitud por B/. " & solicitud.MontoSolicitado.ToString("N2"))
            Return True
        Catch ex As Exception
            mensaje = "No se pudo registrar la solicitud: " & ex.Message
            Return False
        End Try
    End Function

    ' Evalua, aprueba o rechaza una solicitud segun el estado destino.
    Public Shared Function Decidir(id As Integer, estadoDestino As String, usuario As Usuario, observacion As String, ByRef mensaje As String) As Boolean
        Dim resultado As ResultadoOperacion = SolicitudDAO.CambiarEstado(id, estadoDestino, usuario.Id, observacion)
        mensaje = resultado.Mensaje
        If resultado.Exito Then
            AuditoriaDAO.Registrar(usuario.Id, "SOLICITUDES", id, estadoDestino, observacion)
        End If
        Return resultado.Exito
    End Function

    ' Aprueba una solicitud en evaluacion. La comision se calcula del porcentaje del producto; los gastos se reciben desde la pagina y se justifican si cambian.
    Public Shared Function Aprobar(id As Integer, montoAprobado As Decimal,
                                   gastosAsociados As Decimal,
                                   observacion As String,
                                   usuario As Usuario, ByRef mensaje As String) As Boolean
        If id <= 0 Then
            mensaje = "Debe seleccionar una solicitud valida."
            Return False
        End If
        If montoAprobado <= 0D OrElse montoAprobado > 999999999.99D Then
            mensaje = "El monto aprobado debe estar entre 0.01 y 999,999,999.99."
            Return False
        End If
        If Not String.IsNullOrWhiteSpace(observacion) AndAlso observacion.Trim().Length > 250 Then
            mensaje = "La observacion no puede superar 250 caracteres."
            Return False
        End If

        Dim tabla As System.Data.DataTable = SolicitudDAO.ObtenerPorId(id)
        If tabla.Rows.Count = 0 Then
            mensaje = "La solicitud indicada no existe."
            Return False
        End If

        Dim fila As System.Data.DataRow = tabla.Rows(0)
        Dim montoSolicitado As Decimal = Convert.ToDecimal(fila("monto_solicitado"))
        Dim montoMinimo As Decimal = Convert.ToDecimal(fila("monto_minimo"))
        Dim montoMaximo As Decimal = Convert.ToDecimal(fila("monto_maximo"))
        Dim porcentaje As Decimal = Convert.ToDecimal(If(fila("comision_porcentaje") Is DBNull.Value, 0D, fila("comision_porcentaje")))
        Dim comision As Decimal = Math.Round(montoAprobado * porcentaje / 100D, 2, MidpointRounding.AwayFromZero)
        Dim gastosSugeridos As Decimal = Convert.ToDecimal(fila("gastos_fijos"))
        Dim metodoSolicitud As String = fila("metodo_calculo").ToString()

        If fila("producto_estado").ToString() <> "ACTIVO" Then
            mensaje = "El producto financiero ya no esta activo. No se puede aprobar la solicitud."
            Return False
        End If
        If montoAprobado > montoSolicitado Then
            mensaje = "El monto aprobado no puede superar el monto solicitado (B/. " & montoSolicitado.ToString("N2") & ")."
            Return False
        End If
        If montoAprobado < montoMinimo OrElse montoAprobado > montoMaximo Then
            mensaje = "El monto aprobado debe estar entre B/. " & montoMinimo.ToString("N2") &
                " y B/. " & montoMaximo.ToString("N2") & " para el producto."
            Return False
        End If
        If Not MetodoCalculoPrestamo.EsMetodoValido(metodoSolicitud) Then
            mensaje = "El metodo de calculo de la solicitud no es valido."
            Return False
        End If
        If porcentaje < 0D OrElse porcentaje > 100D Then
            mensaje = "El porcentaje de comision del producto no es valido."
            Return False
        End If
        If gastosAsociados < 0D OrElse gastosAsociados > 999999999.99D Then
            mensaje = "Los gastos asociados no son validos."
            Return False
        End If
        If Math.Abs(gastosAsociados - gastosSugeridos) > 0.01D AndAlso String.IsNullOrWhiteSpace(observacion) Then
            mensaje = "Debe indicar la justificacion de los gastos asociados cuando se modifican."
            Return False
        End If
        If comision + gastosAsociados >= montoAprobado Then
            mensaje = "La comision y los gastos asociados deben ser menores que el monto aprobado."
            Return False
        End If

        Dim neto As Decimal = Math.Max(0D, Math.Round(montoAprobado - comision - gastosAsociados, 2, MidpointRounding.AwayFromZero))
        Dim resultado As ResultadoOperacion = SolicitudDAO.Aprobar(
            id, montoAprobado, gastosAsociados, If(observacion, "").Trim(), usuario.Id)
        mensaje = resultado.Mensaje
        If resultado.Exito Then
            AuditoriaDAO.Registrar(usuario.Id, "SOLICITUDES", id, "APROBAR",
                                   "Monto aprobado B/. " & montoAprobado.ToString("N2") &
                                   "; comision " & porcentaje.ToString("N2") & "% B/. " & comision.ToString("N2") &
                                   "; gastos B/. " & gastosAsociados.ToString("N2") &
                                   "; neto B/. " & neto.ToString("N2"))
        End If
        Return resultado.Exito
    End Function

    ' Formaliza una solicitud aprobada y crea el prestamo con sus cuotas.
    Public Shared Function Formalizar(id As Integer, usuario As Usuario, ByRef mensaje As String) As Boolean
        Dim resultado As ResultadoOperacion = SolicitudDAO.Formalizar(id, usuario.Id)
        mensaje = resultado.Mensaje
        If resultado.Exito Then
            AuditoriaDAO.Registrar(usuario.Id, "PRESTAMOS", resultado.IdRegistro, "FORMALIZAR", mensaje)
        End If
        Return resultado.Exito
    End Function

    ' Consulta las solicitudes con filtro opcional de estado.
    Public Shared Function Listar(estado As String) As System.Data.DataTable
        Return SolicitudDAO.Listar(estado)
    End Function

    ' Consulta una solicitud por identificador.
    Public Shared Function ObtenerPorId(id As Integer) As System.Data.DataTable
        Return SolicitudDAO.ObtenerPorId(id)
    End Function

    ' Verifica que el cliente cumpla la edad minima para solicitar un prestamo:
    ' debe tener fecha de nacimiento registrada y ser del 31/12/2007 o anterior.
    Private Shared Function ValidarEdadCliente(clienteId As Integer) As List(Of String)
        Dim errores As New List(Of String)()
        Dim tabla As System.Data.DataTable = ClienteDAO.ObtenerPorId(clienteId)
        If tabla.Rows.Count = 0 Then
            errores.Add("El cliente seleccionado no existe.")
            Return errores
        End If

        Dim valorFecha As Object = tabla.Rows(0)("fecha_nacimiento")
        If valorFecha Is DBNull.Value OrElse valorFecha Is Nothing Then
            errores.Add("El cliente no tiene fecha de nacimiento registrada. Complete ese dato en la ficha del cliente: es obligatorio para solicitar un prestamo (edad minima).")
        Else
            Dim fechaNacimiento As Date = Convert.ToDateTime(valorFecha)
            If fechaNacimiento.Date > ClienteBLL.FechaNacimientoMaxima Then
                errores.Add("El cliente no cumple la edad minima para solicitar un prestamo: la fecha de nacimiento debe ser del " &
                            ClienteBLL.FechaNacimientoMaxima.ToString("dd/MM/yyyy") & " o anterior.")
            End If
        End If
        Return errores
    End Function

    ' Compara monto, plazo, tasa y cargos fijos contra el producto. El metodo de calculo se elige libremente en la solicitud.
    Private Shared Function ValidarContraProducto(solicitud As Solicitud) As String
        Dim tabla As System.Data.DataTable = ProductoDAO.ObtenerPorId(solicitud.ProductoFinancieroId)
        If tabla.Rows.Count = 0 Then
            Return "El producto financiero seleccionado no existe."
        End If
        Dim producto As System.Data.DataRow = tabla.Rows(0)
        If producto("estado").ToString() <> "ACTIVO" Then
            Return "El producto financiero seleccionado no esta activo."
        End If

        Dim montoMinimo As Decimal = Convert.ToDecimal(producto("monto_minimo"))
        Dim montoMaximo As Decimal = Convert.ToDecimal(producto("monto_maximo"))
        Dim plazoMinimo As Integer = Convert.ToInt32(producto("plazo_minimo"))
        Dim plazoMaximo As Integer = Convert.ToInt32(producto("plazo_maximo"))
        Dim tasaBase As Decimal = Convert.ToDecimal(producto("tasa_base"))
        Dim porcentaje As Decimal = Convert.ToDecimal(If(producto("comision_porcentaje") Is DBNull.Value, 0D, producto("comision_porcentaje")))
        Dim comision As Decimal = Math.Round(solicitud.MontoSolicitado * porcentaje / 100D, 2, MidpointRounding.AwayFromZero)
        Dim gastos As Decimal = Convert.ToDecimal(producto("gastos_fijos"))

        If solicitud.MontoSolicitado < montoMinimo OrElse solicitud.MontoSolicitado > montoMaximo Then
            Return "El monto debe estar entre B/. " & montoMinimo.ToString("N2") & " y B/. " & montoMaximo.ToString("N2") & " para el producto seleccionado."
        End If
        If solicitud.Plazo < plazoMinimo OrElse solicitud.Plazo > plazoMaximo Then
            Return "El plazo debe estar entre " & plazoMinimo & " y " & plazoMaximo & " meses para el producto seleccionado."
        End If
        If Math.Abs(solicitud.TasaInteres - tasaBase) > 0.01D Then
            Return "La tasa de la solicitud debe coincidir con la tasa base del producto (" & tasaBase.ToString("N2") & "%)."
        End If
        If porcentaje < 0D OrElse porcentaje > 100D OrElse gastos < 0D OrElse (comision + gastos) >= solicitud.MontoSolicitado Then
            Return "La comision porcentual y los gastos fijos del producto no son validos para el monto solicitado."
        End If

        solicitud.Comision = comision
        solicitud.GastosAsociados = gastos
        Return ""
    End Function

    Private Shared Function Normalizar(valor As String) As String
        If String.IsNullOrWhiteSpace(valor) Then
            Return ""
        End If
        Return valor.Trim().ToUpperInvariant()
    End Function

End Class
