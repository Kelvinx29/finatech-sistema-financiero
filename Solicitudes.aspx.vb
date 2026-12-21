Imports System.Data
Imports System.Globalization
Imports System.Web.UI.WebControls

' Pantalla del ciclo de solicitudes de prestamo (seccion 7 del enunciado):
' crear, evaluar, aprobar, rechazar y formalizar.
Partial Class SolicitudesPagina
    Inherits PaginaProtegida

    Protected Sub Page_Load(sender As Object, e As EventArgs)
        ExigirRol("ADMINISTRADOR", "OFICIAL_CREDITO")
        If Not IsPostBack Then
            Try
                CargarClientes()
                CargarProductos()
                CargarMetodos()
                CargarGrilla()
                Dim soloLectura As Boolean = Not TieneRol("ADMINISTRADOR", "OFICIAL_CREDITO")
                pnlRegistro.Visible = Not soloLectura
            Catch ex As Exception
                MostrarAlerta("No fue posible cargar las solicitudes. Detalle: " & Server.HtmlEncode(ex.Message), "dorado")
            End Try
        End If
    End Sub

    Private Sub CargarClientes()
        ddlCliente.DataSource = ClienteBLL.ListarActivos()
        ddlCliente.DataTextField = "nombre_completo"
        ddlCliente.DataValueField = "id"
        ddlCliente.DataBind()
        ddlCliente.Items.Insert(0, New ListItem("-- Seleccione cliente --", ""))
    End Sub

    Private Sub CargarProductos()
        ddlProducto.DataSource = ProductoBLL.ListarActivos()
        ddlProducto.DataTextField = "nombre"
        ddlProducto.DataValueField = "id"
        ddlProducto.DataBind()
        ddlProducto.Items.Insert(0, New ListItem("-- Seleccione producto --", ""))
    End Sub

    Private Sub CargarMetodos()
        ddlMetodo.DataSource = MetodoCalculoPrestamo.ListarOpcionesMetodo()
        ddlMetodo.DataTextField = "Etiqueta"
        ddlMetodo.DataValueField = "Clave"
        ddlMetodo.DataBind()
    End Sub

    Private Sub CargarGrilla()
        gvSolicitudes.DataSource = SolicitudBLL.Listar(ddlEstadoFiltro.SelectedValue)
        gvSolicitudes.DataBind()
    End Sub

    ' Al elegir el producto se sugieren su tasa base, su metodo de calculo y su rango de plazo permitido.
    Protected Sub ddlProducto_SelectedIndexChanged(sender As Object, e As EventArgs)
        Try
            hfPlazoMinimo.Value = ""
            hfPlazoMaximo.Value = ""
            Dim productoId As Integer
            If Integer.TryParse(ddlProducto.SelectedValue, productoId) AndAlso productoId > 0 Then
                Dim tabla As DataTable = ProductoBLL.ObtenerPorId(productoId)
                If tabla.Rows.Count > 0 Then
                    Dim fila As DataRow = tabla.Rows(0)
                    Dim plazoMinimo As String = fila("plazo_minimo").ToString()
                    Dim plazoMaximo As String = fila("plazo_maximo").ToString()
                    txtTasa.Text = Convert.ToDecimal(fila("tasa_base")).ToString("0.##")
                    hfPlazoMinimo.Value = plazoMinimo
                    hfPlazoMaximo.Value = plazoMaximo
                    txtPlazo.Attributes("min") = plazoMinimo
                    txtPlazo.Attributes("max") = plazoMaximo
                    Dim metodo As String = fila("metodo_calculo").ToString()
                    If ddlMetodo.Items.FindByValue(metodo) IsNot Nothing Then
                        ddlMetodo.SelectedValue = metodo
                    End If
                End If
            End If
        Catch ex As Exception
            MostrarAlerta("No se pudo cargar los datos del producto. Detalle: " & Server.HtmlEncode(ex.Message), "dorado")
        End Try
    End Sub

    Protected Sub btnCrear_Click(sender As Object, e As EventArgs)
        Try
            Dim solicitud As New Solicitud() With {
                .ClienteId = Entero(ddlCliente.SelectedValue),
                .ProductoFinancieroId = Entero(ddlProducto.SelectedValue),
                .UsuarioId = UsuarioActual.Id,
                .MontoSolicitado = DecimalDe(txtMonto.Text),
                .Plazo = Entero(txtPlazo.Text),
                .TasaInteres = DecimalDe(txtTasa.Text),
                .TipoTasa = ddlTipoTasa.SelectedValue,
                .Periodicidad = ddlPeriodicidad.SelectedValue,
                .MetodoCalculo = ddlMetodo.SelectedValue,
                .Observacion = txtObservacion.Text.Trim()
            }

            Dim mensaje As String = ""
            If SolicitudBLL.Registrar(solicitud, mensaje) Then
                MostrarAlerta(mensaje, "exito")
                txtMonto.Text = ""
                txtPlazo.Text = ""
                txtObservacion.Text = ""
                CargarGrilla()
            Else
                MostrarAlerta(mensaje, "dorado")
            End If
        Catch ex As Exception
            MostrarAlerta("No se pudo registrar la solicitud. Detalle: " & Server.HtmlEncode(ex.Message), "dorado")
        End Try
    End Sub

    Protected Sub btnLimpiar_Click(sender As Object, e As EventArgs)
        txtMonto.Text = ""
        txtPlazo.Text = ""
        txtTasa.Text = ""
        txtObservacion.Text = ""
        ddlCliente.SelectedIndex = 0
        ddlProducto.SelectedIndex = 0
        hfPlazoMinimo.Value = ""
        hfPlazoMaximo.Value = ""
        txtPlazo.Attributes.Remove("min")
        txtPlazo.Attributes.Remove("max")
        ddlTipoTasa.SelectedValue = "FIJA"
        ddlPeriodicidad.SelectedValue = "MENSUAL"
        pnlAprobacion.Visible = False
        MostrarAlerta("", "")
    End Sub

    Protected Sub ddlEstadoFiltro_SelectedIndexChanged(sender As Object, e As EventArgs)
        pnlAprobacion.Visible = False
        CargarGrilla()
    End Sub

    ' Acciones por fila: evaluar, aprobar, rechazar y formalizar.
    Protected Sub gvSolicitudes_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandArgument Is Nothing Then
            Return
        End If
        Dim solicitudId As Integer
        If Not Integer.TryParse(e.CommandArgument.ToString(), solicitudId) Then
            Return
        End If

        Dim mensaje As String = ""
        Dim exito As Boolean = False
        Try
            Select Case e.CommandName
                Case "Evaluar"
                    exito = SolicitudBLL.Decidir(solicitudId, "EN_EVALUACION", UsuarioActual, txtObservacion.Text.Trim(), mensaje)
                Case "Aprobar"
                    MostrarPanelAprobacion(solicitudId)
                    Return
                Case "Rechazar"
                    exito = SolicitudBLL.Decidir(solicitudId, "RECHAZADO", UsuarioActual, txtObservacion.Text.Trim(), mensaje)
                Case "Formalizar"
                    exito = SolicitudBLL.Formalizar(solicitudId, UsuarioActual, mensaje)
            End Select

            MostrarAlerta(mensaje, If(exito, "exito", "dorado"))
            CargarGrilla()
        Catch ex As Exception
            MostrarAlerta("No se pudo completar la accion. Detalle: " & Server.HtmlEncode(ex.Message), "dorado")
        End Try
    End Sub

    ' Carga el panel de aprobacion con los datos de la solicitud elegida.
    Private Sub MostrarPanelAprobacion(solicitudId As Integer)
        Try
            Dim tabla As DataTable = SolicitudBLL.ObtenerPorId(solicitudId)
            If tabla.Rows.Count = 0 Then
                MostrarAlerta("La solicitud indicada no existe.", "dorado")
                Return
            End If

            Dim fila As DataRow = tabla.Rows(0)
            Dim estado As String = fila("estado").ToString()
            If estado <> "EN_EVALUACION" Then
                MostrarAlerta("Solo se pueden aprobar solicitudes en estado EN_EVALUACION.", "dorado")
                Return
            End If

            Dim montoSolicitado As Decimal = Convert.ToDecimal(fila("monto_solicitado"))
            Dim montoAprobado As Decimal = montoSolicitado
            If fila("monto_aprobado") IsNot DBNull.Value Then
                montoAprobado = Convert.ToDecimal(fila("monto_aprobado"))
            End If

            Dim porcentaje As Decimal = Convert.ToDecimal(If(fila("comision_porcentaje") Is DBNull.Value, 0D, fila("comision_porcentaje")))
            Dim comision As Decimal = Math.Round(montoAprobado * porcentaje / 100D, 2, MidpointRounding.AwayFromZero)
            Dim gastos As Decimal = Convert.ToDecimal(fila("gastos_fijos"))
            Dim neto As Decimal = Math.Max(0D, Math.Round(montoAprobado - comision - gastos, 2, MidpointRounding.AwayFromZero))

            hfSolicitudAprobar.Value = solicitudId.ToString()
            hfMontoSolicitadoAprobacion.Value = montoSolicitado.ToString(CultureInfo.InvariantCulture)
            hfComisionPorcentaje.Value = porcentaje.ToString(CultureInfo.InvariantCulture)
            hfGastosSugeridos.Value = gastos.ToString(CultureInfo.InvariantCulture)
            txtMontoAprobado.Text = montoAprobado.ToString("0.00")
            txtComisionAprobacion.Text = comision.ToString("0.00")
            txtGastosAprobacion.Text = gastos.ToString("0.00")
            txtObservacionAprobacion.Text = ""
            lblComisionPorcentajeTexto.Text = "Calculada al " & porcentaje.ToString("N2") & "% del monto aprobado."
            lblNetoAprobacion.Text = neto.ToString("N2")

            lblResumenAprobacion.InnerText = "Solicitud #" & solicitudId &
                " | Cliente: " & fila("cliente").ToString() &
                " | Producto: " & fila("producto").ToString() &
                " | Monto solicitado: B/. " & montoSolicitado.ToString("N2") &
                " | Plazo: " & fila("plazo").ToString() & " meses" &
                " (" & CuotasDe(fila("plazo"), fila("periodicidad")) & " cuotas)" &
                " | Tasa: " & Convert.ToDecimal(fila("tasa_interes")).ToString("N2") & "% " &
                fila("tipo_tasa").ToString()

            pnlAprobacion.Visible = True
            MostrarAlerta("", "")
        Catch ex As Exception
            MostrarAlerta("No se pudo abrir el panel de aprobacion. Detalle: " & Server.HtmlEncode(ex.Message), "dorado")
        End Try
    End Sub

    Protected Sub btnConfirmarAprobacion_Click(sender As Object, e As EventArgs)
        Try
            Dim solicitudId As Integer = Entero(hfSolicitudAprobar.Value)
            If solicitudId <= 0 Then
                MostrarAlerta("Debe seleccionar una solicitud valida para aprobar.", "dorado")
                Return
            End If

            Dim montoAprobado As Decimal = DecimalDe(txtMontoAprobado.Text)
            Dim gastos As Decimal = DecimalDe(txtGastosAprobacion.Text)
            Dim observacion As String = txtObservacionAprobacion.Text.Trim()

            Dim mensaje As String = ""
            If SolicitudBLL.Aprobar(solicitudId, montoAprobado, gastos, observacion, UsuarioActual, mensaje) Then
                pnlAprobacion.Visible = False
                MostrarAlerta(mensaje, "exito")
                CargarGrilla()
            Else
                MostrarAlerta(mensaje, "dorado")
            End If
        Catch ex As Exception
            MostrarAlerta("No se pudo aprobar la solicitud. Detalle: " & Server.HtmlEncode(ex.Message), "dorado")
        End Try
    End Sub

    Protected Sub btnCancelarAprobacion_Click(sender As Object, e As EventArgs)
        pnlAprobacion.Visible = False
        MostrarAlerta("", "")
    End Sub

    ' Muestra u oculta los enlaces de accion segun el estado de la solicitud.
    Protected Sub gvSolicitudes_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType <> DataControlRowType.DataRow Then
            Return
        End If
        Dim fila As DataRowView = TryCast(e.Row.DataItem, DataRowView)
        If fila Is Nothing Then
            Return
        End If
        Dim estado As String = fila("estado").ToString()

        Dim lnkEvaluar As LinkButton = TryCast(e.Row.FindControl("lnkEvaluar"), LinkButton)
        Dim lnkAprobar As LinkButton = TryCast(e.Row.FindControl("lnkAprobar"), LinkButton)
        Dim lnkRechazar As LinkButton = TryCast(e.Row.FindControl("lnkRechazar"), LinkButton)
        Dim lnkFormalizar As LinkButton = TryCast(e.Row.FindControl("lnkFormalizar"), LinkButton)

        If lnkEvaluar IsNot Nothing Then lnkEvaluar.Visible = estado = "SOLICITUD"
        If lnkAprobar IsNot Nothing Then lnkAprobar.Visible = estado = "EN_EVALUACION"
        If lnkRechazar IsNot Nothing Then lnkRechazar.Visible = estado = "EN_EVALUACION" OrElse estado = "APROBADO"
        If lnkFormalizar IsNot Nothing Then lnkFormalizar.Visible = estado = "APROBADO"
    End Sub

    Private Sub MostrarAlerta(texto As String, tipo As String)
        If texto = "" Then
            alertaSolicitud.Attributes("class") = "alerta"
            alertaSolicitud.InnerHtml = ""
        Else
            alertaSolicitud.Attributes("class") = "alerta alerta-" & tipo & " visible"
            alertaSolicitud.InnerHtml = texto
        End If
    End Sub

    ' Cantidad de cuotas que resultan del plazo en meses y la periodicidad.
    Private Function CuotasDe(plazo As Object, periodicidad As Object) As Integer
        Dim mesesPlazo As Integer = Convert.ToInt32(If(plazo Is Nothing OrElse plazo Is DBNull.Value, 0, plazo))
        Dim mesesPeriodo As Integer = MetodoCalculoPrestamo.MesesPorPeriodicidad(If(periodicidad Is Nothing, "", periodicidad.ToString()))
        If mesesPeriodo < 1 Then
            mesesPeriodo = 1
        End If
        Return mesesPlazo \ mesesPeriodo
    End Function

    Private Function Entero(valor As String) As Integer
        Dim resultado As Integer
        If Integer.TryParse(valor, resultado) Then
            Return resultado
        End If
        Return 0
    End Function

    Private Function DecimalDe(texto As String) As Decimal
        Dim resultado As Decimal
        If String.IsNullOrWhiteSpace(texto) Then
            Return 0D
        End If
        If Decimal.TryParse(texto.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, resultado) Then
            Return resultado
        End If
        If Decimal.TryParse(texto.Trim(), NumberStyles.Any, CultureInfo.CurrentCulture, resultado) Then
            Return resultado
        End If
        Return 0D
    End Function

End Class
