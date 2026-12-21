Imports System.Data
Imports System.Globalization

Partial Class PagosPagina
    Inherits PaginaProtegida

    ' Estado de la vista en el request actual. No se lee pnlRegistroPago.Visible
    ' porque mientras pnlPrestamo esta oculto esa propiedad devuelve False.
    Private _registroPagoVisible As Boolean = False

    Protected Sub Page_Load(sender As Object, e As EventArgs)
        ExigirRol("ADMINISTRADOR", "CAJERO", "CONSULTA")
        If Not IsPostBack Then
            Dim rolCaja As Boolean = TieneRol("ADMINISTRADOR", "CAJERO")
            btnRegistrar.Visible = rolCaja
            btnVistaPreviaAnticipo.Visible = rolCaja
            btnRegistrarAnticipo.Visible = rolCaja
            btnCancelarAnticipada.Visible = rolCaja
            CargarPrestamosDesembolsados()
            Return
        End If

        ' Los paneles y los div runat="server" no conservan Visible ni su texto
        ' entre postbacks, y el selector de cuota hace AutoPostBack. Por eso la
        ' vista del prestamo se reconstruye en cada postback a partir del numero
        ' guardado en ViewState, conservando la cuota seleccionada.
        If ViewState("PrestamoNumero") IsNot Nothing Then
            CargarPrestamo(ViewState("PrestamoNumero").ToString(), ddlCuota.SelectedValue)
        End If
    End Sub

    Protected Sub btnBuscar_Click(sender As Object, e As EventArgs)
        Dim numero As String = txtNumeroPrestamo.Text.Trim()

        If numero = "" Then
            pnlPrestamo.Visible = False
            ddlPrestamoDesembolsado.SelectedIndex = 0
            MostrarAlerta("Debe ingresar el numero de prestamo.", "dorado")
            Return
        End If

        txtOtrosCargos.Text = "0.00"
        txtObservacion.Text = ""
        txtMontoAnticipo.Text = "0.00"
        txtObservacionAnticipo.Text = ""
        LimpiarResumenesAnticipo()
        MostrarAlerta("", "")

        If Not CargarPrestamo(numero, "") Then
            Return
        End If

        SincronizarSelectorPrestamo(numero)

        If _registroPagoVisible Then
            ddlCuota.Focus()
        End If
    End Sub

    Protected Sub ddlPrestamoDesembolsado_SelectedIndexChanged(sender As Object, e As EventArgs)
        Dim numero As String = ddlPrestamoDesembolsado.SelectedValue

        If numero = "" Then
            pnlPrestamo.Visible = False
            txtNumeroPrestamo.Text = ""
            MostrarAlerta("", "")
            Return
        End If

        txtNumeroPrestamo.Text = numero
        txtOtrosCargos.Text = "0.00"
        txtObservacion.Text = ""
        txtMontoAnticipo.Text = "0.00"
        txtObservacionAnticipo.Text = ""
        LimpiarResumenesAnticipo()
        MostrarAlerta("", "")

        If Not CargarPrestamo(numero, "") Then
            Return
        End If

        If _registroPagoVisible Then
            ddlCuota.Focus()
        End If
    End Sub

    Protected Sub ddlCuota_SelectedIndexChanged(sender As Object, e As EventArgs)
        MostrarAlerta("", "")
        If Not _registroPagoVisible Then
            Return
        End If
        MostrarDetalleCuota()
    End Sub

    Protected Sub btnRegistrar_Click(sender As Object, e As EventArgs)
        ' Control de acceso en servidor: solo roles autorizados registran pagos.
        If Not TieneRol("ADMINISTRADOR", "CAJERO") Then
            MostrarAlerta("Su rol no tiene permiso para registrar pagos.", "dorado")
            Return
        End If

        If ViewState("PrestamoId") Is Nothing Then
            MostrarAlerta("Primero debe buscar el prestamo que desea pagar.", "dorado")
            Return
        End If

        Dim prestamoId As Integer = Convert.ToInt32(ViewState("PrestamoId"))

        Dim cuotaId As Integer
        If Not Integer.TryParse(ddlCuota.SelectedValue, cuotaId) OrElse cuotaId <= 0 Then
            MostrarAlerta("Debe seleccionar la cuota que desea pagar. Si la cuota ya fue cobrada, vuelva a buscar el prestamo.", "dorado")
            Return
        End If

        Dim otrosCargos As Decimal = 0D
        Dim textoOtros As String = txtOtrosCargos.Text.Trim()
        If textoOtros <> "" AndAlso
           Not Decimal.TryParse(textoOtros, NumberStyles.Number, CultureInfo.InvariantCulture, otrosCargos) Then
            MostrarAlerta("Los otros cargos deben ser un monto valido (por ejemplo: 0.00).", "dorado")
            Return
        End If

        If otrosCargos < 0D Then
            MostrarAlerta("Los otros cargos no pueden ser negativos.", "dorado")
            Return
        End If

        If otrosCargos > 999999999.99D Then
            MostrarAlerta("Los otros cargos no pueden superar B/. 999,999,999.99.", "dorado")
            Return
        End If

        Dim resultado As ResultadoOperacion = PagoBLL.Registrar(
            prestamoId, cuotaId, ddlMetodoPago.SelectedValue, UsuarioActual.Id, otrosCargos, txtObservacion.Text)

        If resultado.Exito Then
            txtOtrosCargos.Text = "0.00"
            txtObservacion.Text = ""
            ' Primero se refresca el prestamo y despues se muestra el alerta,
            ' porque la busqueda limpia el alerta al renderizar.
            btnBuscar_Click(Nothing, Nothing)
            MostrarAlerta(resultado.Mensaje, "exito")
        Else
            MostrarAlerta(resultado.Mensaje, "dorado")
        End If
    End Sub

    Protected Sub btnVistaPreviaAnticipo_Click(sender As Object, e As EventArgs)
        If Not TieneRol("ADMINISTRADOR", "CAJERO") Then
            MostrarAlerta("Su rol no tiene permiso para registrar anticipos.", "dorado")
            Return
        End If
        If ViewState("PrestamoId") Is Nothing Then
            MostrarAlerta("Primero debe buscar el prestamo que desea anticipar.", "dorado")
            Return
        End If

        Dim monto As Decimal
        If Not ParseMontoAnticipo(monto) Then
            MostrarAlerta("Ingrese un monto de anticipo valido (por ejemplo: 500.00).", "dorado")
            Return
        End If

        Try
            Dim tabla As DataTable = PagoBLL.ObtenerResumenAnticipo(
                Convert.ToInt32(ViewState("PrestamoId")), monto, ddlModoAnticipo.SelectedValue)
            If tabla Is Nothing OrElse tabla.Rows.Count = 0 Then
                lblResumenAnticipo.InnerHtml = ""
                MostrarAlerta("No fue posible generar la vista previa del anticipo.", "dorado")
                Return
            End If
            MostrarResumenAnticipo(tabla.Rows(0))
            MostrarAlerta("Vista previa del anticipo actualizada.", "exito")
        Catch ex As Exception
            lblResumenAnticipo.InnerHtml = ""
            MostrarAlerta("No fue posible generar la vista previa. Detalle: " & Server.HtmlEncode(ex.Message), "dorado")
        End Try
    End Sub

    Protected Sub btnRegistrarAnticipo_Click(sender As Object, e As EventArgs)
        If Not TieneRol("ADMINISTRADOR", "CAJERO") Then
            MostrarAlerta("Su rol no tiene permiso para registrar anticipos.", "dorado")
            Return
        End If
        If ViewState("PrestamoId") Is Nothing Then
            MostrarAlerta("Primero debe buscar el prestamo que desea anticipar.", "dorado")
            Return
        End If

        Dim monto As Decimal
        If Not ParseMontoAnticipo(monto) Then
            MostrarAlerta("Ingrese un monto de anticipo valido (por ejemplo: 500.00).", "dorado")
            Return
        End If

        Dim resultado As ResultadoOperacion = PagoBLL.RegistrarPagoAnticipado(
            Convert.ToInt32(ViewState("PrestamoId")), monto, ddlModoAnticipo.SelectedValue,
            ddlMetodoPagoAnticipo.SelectedValue, UsuarioActual.Id, txtObservacionAnticipo.Text)

        If resultado.Exito Then
            btnBuscar_Click(Nothing, Nothing)
            MostrarAlerta(resultado.Mensaje, "exito")
        Else
            MostrarAlerta(resultado.Mensaje, "dorado")
        End If
    End Sub

    Protected Sub btnCancelarAnticipada_Click(sender As Object, e As EventArgs)
        If Not TieneRol("ADMINISTRADOR", "CAJERO") Then
            MostrarAlerta("Su rol no tiene permiso para cancelar prestamos.", "dorado")
            Return
        End If
        If ViewState("PrestamoId") Is Nothing Then
            MostrarAlerta("Primero debe buscar el prestamo que desea cancelar.", "dorado")
            Return
        End If

        Dim resultado As ResultadoOperacion = PagoBLL.CancelarAnticipadamente(
            Convert.ToInt32(ViewState("PrestamoId")), ddlMetodoPagoAnticipo.SelectedValue,
            UsuarioActual.Id, txtObservacionAnticipo.Text)

        If resultado.Exito Then
            btnBuscar_Click(Nothing, Nothing)
            MostrarAlerta(resultado.Mensaje, "exito")
        Else
            MostrarAlerta(resultado.Mensaje, "dorado")
        End If
    End Sub

    Private Sub CargarPrestamosDesembolsados()
        ddlPrestamoDesembolsado.Items.Clear()

        Try
            Dim tabla As DataTable = PagoBLL.ListarPrestamosDesembolsados()
            If tabla IsNot Nothing Then
                For Each fila As DataRow In tabla.Rows
                    Dim numero As String = fila("numero_prestamo").ToString()
                    Dim etiqueta As String = numero & " - " & Texto(fila("cliente_nombre")) &
                        " - " & Texto(fila("estado")) &
                        " - Saldo: " & PrestamoBLL.FormatoMoneda(DecimalDe(fila("saldo_pendiente")))
                    ddlPrestamoDesembolsado.Items.Add(New ListItem(etiqueta, numero))
                Next
            End If
        Catch ex As Exception
            MostrarAlerta("No fue posible cargar los prestamos desembolsados. Detalle: " & Server.HtmlEncode(ex.Message), "dorado")
        End Try

        ddlPrestamoDesembolsado.Items.Insert(0, New ListItem("-- Seleccione un prestamo --", ""))
    End Sub

    Private Sub SincronizarSelectorPrestamo(numero As String)
        Dim item As ListItem = ddlPrestamoDesembolsado.Items.FindByValue(numero.ToUpperInvariant())
        If item IsNot Nothing Then
            ddlPrestamoDesembolsado.SelectedValue = item.Value
        Else
            ddlPrestamoDesembolsado.SelectedIndex = 0
        End If
    End Sub

    ' Carga (o recarga) en pantalla el prestamo indicado. Devuelve False si no
    ' pudo mostrarlo. Cuando cuotaSeleccionada esta vacia se elige la primera
    ' cuota cobrable; si la cuota indicada ya no existe no se selecciona otra
    ' para no cobrar una cuota distinta a la que el cajero tenia en pantalla.
    Private Function CargarPrestamo(numero As String, cuotaSeleccionada As String) As Boolean
        Dim tabla As DataTable = Nothing
        Try
            tabla = PagoBLL.BuscarPrestamo(numero)
        Catch ex As Exception
            pnlPrestamo.Visible = False
            MostrarAlerta("No fue posible consultar la base de datos. Detalle: " & Server.HtmlEncode(ex.Message), "dorado")
            Return False
        End Try

        If tabla Is Nothing OrElse tabla.Rows.Count = 0 Then
            pnlPrestamo.Visible = False
            MostrarAlerta("No existe ningun prestamo registrado con el numero <strong>" & Server.HtmlEncode(numero) & "</strong>.", "dorado")
            Return False
        End If

        Dim prestamoId As Integer = Convert.ToInt32(tabla.Rows(0)("id"))

        ' Antes de mostrar el prestamo se actualizan las cuotas vencidas y el
        ' estado EN_MORA/VIGENTE para que la pantalla refleje la situacion real.
        Try
            PagoBLL.ActualizarEstadosVencidos(prestamoId)
            tabla = PagoBLL.BuscarPrestamo(numero)
        Catch ex As Exception
            pnlPrestamo.Visible = False
            MostrarAlerta("No fue posible actualizar el estado del prestamo. Detalle: " & Server.HtmlEncode(ex.Message), "dorado")
            Return False
        End Try

        If tabla Is Nothing OrElse tabla.Rows.Count = 0 Then
            pnlPrestamo.Visible = False
            MostrarAlerta("El prestamo dejo de estar disponible. Vuelva a intentarlo.", "dorado")
            Return False
        End If

        Dim fila As DataRow = tabla.Rows(0)

        ViewState("PrestamoId") = prestamoId
        ViewState("PrestamoNumero") = fila("numero_prestamo").ToString()

        Dim estado As String = fila("estado").ToString()

        lblNumero.InnerText = fila("numero_prestamo").ToString()
        lblCliente.InnerText = fila("cliente_nombre").ToString()
        lblCedula.InnerText = fila("cedula").ToString()
        lblEstado.InnerText = estado
        lblEstado.Attributes("class") = "insignia insignia-" & estado.ToLowerInvariant().Replace(" ", "_")

        lblMontoSolicitado.InnerText = PrestamoBLL.FormatoMoneda(DecimalDe(fila("monto_solicitado")))
        lblMontoAprobado.InnerText = PrestamoBLL.FormatoMoneda(DecimalDe(fila("monto_aprobado")))
        lblTasa.InnerText = DecimalDe(fila("tasa_interes")).ToString("N2") & " %"
        lblTipoTasa.InnerText = Texto(fila("tipo_tasa"))
        lblMontoDesembolsado.InnerText = PrestamoBLL.FormatoMoneda(DecimalDe(fila("monto")))
        lblComision.InnerText = PrestamoBLL.FormatoMoneda(DecimalDe(fila("comision")))
        lblGastos.InnerText = PrestamoBLL.FormatoMoneda(DecimalDe(fila("gastos_asociados")))
        lblTotal.InnerText = PrestamoBLL.FormatoMoneda(DecimalDe(fila("total_pagar")))
        lblSaldo.InnerText = PrestamoBLL.FormatoMoneda(DecimalDe(fila("saldo_pendiente")))
        If fila("tasa_efectiva") Is DBNull.Value Then
            lblTIE.InnerText = "-"
        Else
            lblTIE.InnerText = DecimalDe(fila("tasa_efectiva")).ToString("N2") & " %"
        End If
        lblCostoTotal.InnerText = PrestamoBLL.FormatoMoneda(DecimalDe(fila("costo_total")))
        lblSaldoCapital.InnerText = PrestamoBLL.FormatoMoneda(DecimalDe(fila("saldo_capital")))
        lblFechaSolicitud.InnerText = FechaTexto(fila("fecha_solicitud"))
        lblFechaAprobacion.InnerText = FechaTexto(fila("fecha_aprobacion"))
        lblFechaDesembolso.InnerText = FechaTexto(fila("fecha_desembolso"))

        ' Solo se cobran prestamos desembolsados y activos. Los cancelados o
        ' pagados por completo quedan bloqueados aunque se puedan consultar.
        Dim cobrable As Boolean = (estado = "DESEMBOLSADO" OrElse estado = "VIGENTE" OrElse estado = "EN_MORA")
        Dim rolCaja As Boolean = TieneRol("ADMINISTRADOR", "CAJERO")
        Dim tieneCuotas As Boolean = False

        ddlCuota.Items.Clear()
        If cobrable Then
            Try
                CargarCuotas(prestamoId, cuotaSeleccionada)
            Catch ex As Exception
                pnlPrestamo.Visible = False
                MostrarAlerta("No fue posible cargar las cuotas del prestamo. Detalle: " & Server.HtmlEncode(ex.Message), "dorado")
                Return False
            End Try
            tieneCuotas = (ddlCuota.Items.Count > 0)
        End If

        ' OJO: mientras pnlPrestamo esta oculto, la propiedad Visible de sus
        ' hijos devuelve False aunque se le asigne True. Por eso el estado de la
        ' vista se maneja con esta variable local y no leyendo pnl*.Visible.
        Dim mostrarRegistro As Boolean = cobrable AndAlso tieneCuotas AndAlso rolCaja
        pnlRegistroPago.Visible = mostrarRegistro
        pnlAvisoPago.Visible = Not mostrarRegistro
        If mostrarRegistro Then
            pnlAvisoPago.InnerHtml = ""
        Else
            Dim mensaje As String
            If Not cobrable Then
                If estado = "APROBADO" Then
                    mensaje = "Este prestamo aun no ha sido desembolsado. " &
                        "Registre el desembolso en la pantalla <strong>Prestamos</strong> antes de cobrar cuotas."
                ElseIf estado = "PAGADO" OrElse estado = "CANCELADO" Then
                    mensaje = "El prestamo esta en estado <strong>" & Server.HtmlEncode(estado) &
                        "</strong> con saldo de <strong>" &
                        PrestamoBLL.FormatoMoneda(DecimalDe(fila("saldo_pendiente"))) &
                        "</strong> y no admite mas pagos."
                Else
                    mensaje = "El prestamo se encuentra en estado <strong>" & Server.HtmlEncode(estado) &
                        "</strong> y no admite pagos en este momento."
                End If
            ElseIf Not rolCaja Then
                mensaje = "Su rol no tiene permiso para registrar pagos. Puede consultar el historial del prestamo."
            Else
                mensaje = "El prestamo no tiene cuotas pendientes por cobrar."
            End If

            pnlAvisoPago.InnerHtml = "<div class=""panel""><div class=""panel-cuerpo"">" &
                "<p class=""subtitulo"" style=""margin: 0;"">" & mensaje & "</p></div></div>"
        End If
        _registroPagoVisible = mostrarRegistro

        Dim mostrarAnticipos As Boolean = cobrable AndAlso rolCaja
        pnlAnticipos.Visible = mostrarAnticipos
        If mostrarAnticipos Then
            CargarResumenesAnticipo(prestamoId)
        Else
            LimpiarResumenesAnticipo()
        End If

        pnlPrestamo.Visible = True
        CargarHistorial(prestamoId)

        If mostrarRegistro Then
            If ddlCuota.SelectedIndex < 0 Then
                LimpiarDetalleCuota()
                MostrarAlerta("La cuota que tenia seleccionada ya no esta disponible. Seleccione otra cuota.", "dorado")
            Else
                MostrarDetalleCuota()
            End If
        Else
            LimpiarDetalleCuota()
        End If

        Return True
    End Function

    Private Sub CargarCuotas(prestamoId As Integer, cuotaSeleccionada As String)
        ddlCuota.Items.Clear()

        Dim tabla As DataTable = PagoBLL.ListarCuotasCobrables(prestamoId)
        If tabla Is Nothing Then
            Return
        End If

        For Each fila As DataRow In tabla.Rows
            Dim estado As String = fila("estado").ToString()
            Dim texto As String = String.Format("Cuota {0} - vence {1} - B/. {2:N2}{3}",
                Convert.ToInt32(fila("numero_cuota")),
                Convert.ToDateTime(fila("fecha_vencimiento")).ToString("dd/MM/yyyy"),
                Convert.ToDecimal(fila("monto_cuota")),
                If(estado = "VENCIDA", " (VENCIDA)", ""))
            ddlCuota.Items.Add(New ListItem(texto, Convert.ToInt32(fila("id")).ToString()))
        Next

        If ddlCuota.Items.Count = 0 Then
            Return
        End If

        If String.IsNullOrEmpty(cuotaSeleccionada) Then
            ddlCuota.SelectedIndex = 0
            Return
        End If

        Dim item As ListItem = ddlCuota.Items.FindByValue(cuotaSeleccionada)
        If item IsNot Nothing Then
            ddlCuota.SelectedIndex = ddlCuota.Items.IndexOf(item)
        Else
            ddlCuota.ClearSelection()
        End If
    End Sub

    ' Carga en los campos bloqueados los valores exactos de la cuota elegida
    ' y calcula la mora y el total a cobrar.
    Private Sub MostrarDetalleCuota()
        LimpiarDetalleCuota()

        If ViewState("PrestamoId") Is Nothing Then
            Return
        End If

        Dim prestamoId As Integer = Convert.ToInt32(ViewState("PrestamoId"))
        Dim cuotaId As Integer
        If Not Integer.TryParse(ddlCuota.SelectedValue, cuotaId) OrElse cuotaId <= 0 Then
            Return
        End If

        Dim tabla As DataTable
        Try
            tabla = PagoBLL.ObtenerCuotaCobrable(prestamoId, cuotaId)
        Catch ex As Exception
            MostrarAlerta("No fue posible cargar la cuota seleccionada. Detalle: " & Server.HtmlEncode(ex.Message), "dorado")
            Return
        End Try

        If tabla Is Nothing OrElse tabla.Rows.Count = 0 Then
            MostrarAlerta("La cuota seleccionada ya no esta disponible. Vuelva a buscar el prestamo.", "dorado")
            Return
        End If

        Dim fila As DataRow = tabla.Rows(0)
        Dim monto As Decimal = DecimalDe(fila("monto_cuota"))
        Dim fechaVencimiento As Date = Convert.ToDateTime(fila("fecha_vencimiento"))
        Dim mora As Decimal = PagoBLL.CalcularMora(monto, fechaVencimiento)

        ViewState("CuotaId") = cuotaId
        ViewState("MontoCuota") = monto
        ViewState("Mora") = mora

        txtMontoCuota.Text = monto.ToString("N2")
        txtInteresCuota.Text = DecimalDe(fila("interes")).ToString("N2")
        txtCapitalCuota.Text = DecimalDe(fila("capital")).ToString("N2")
        txtFechaVencimiento.Text = fechaVencimiento.ToString("dd/MM/yyyy")
        txtMora.Text = mora.ToString("N2")

        If txtOtrosCargos.Text.Trim() = "" Then
            txtOtrosCargos.Text = "0.00"
        End If

        RecalcularTotal()
    End Sub

    Private Sub LimpiarDetalleCuota()
        txtMontoCuota.Text = ""
        txtInteresCuota.Text = ""
        txtCapitalCuota.Text = ""
        txtFechaVencimiento.Text = ""
        txtMora.Text = ""
        txtTotalPagar.Text = ""
        ViewState("CuotaId") = Nothing
        ViewState("MontoCuota") = 0D
        ViewState("Mora") = 0D
    End Sub

    Private Sub RecalcularTotal()
        Dim otros As Decimal = 0D
        Dim texto As String = txtOtrosCargos.Text.Trim()
        If texto <> "" Then
            Decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, otros)
        End If

        Dim total As Decimal = DecimalDe(ViewState("MontoCuota")) + DecimalDe(ViewState("Mora")) + otros
        txtTotalPagar.Text = total.ToString("N2")
    End Sub

    Private Sub CargarHistorial(prestamoId As Integer)
        gvPagos.DataSource = PagoBLL.Historial(prestamoId)
        gvPagos.DataBind()
    End Sub

    Private Sub CargarResumenesAnticipo(prestamoId As Integer)
        Dim monto As Decimal
        If Not ParseMontoAnticipo(monto) Then
            monto = 0.01D
        End If

        Try
            Dim anticipo As DataTable = PagoBLL.ObtenerResumenAnticipo(
                prestamoId, monto, ddlModoAnticipo.SelectedValue)
            If anticipo IsNot Nothing AndAlso anticipo.Rows.Count > 0 Then
                lblInteresesPagados.InnerText = PrestamoBLL.FormatoMoneda(DecimalDe(anticipo.Rows(0)("intereses_pagados")))
                MostrarResumenAnticipo(anticipo.Rows(0))
            Else
                lblResumenAnticipo.InnerHtml = ""
            End If

            Dim cancelacion As DataTable = PagoBLL.ObtenerResumenCancelacion(prestamoId)
            If cancelacion IsNot Nothing AndAlso cancelacion.Rows.Count > 0 Then
                Dim fila As DataRow = cancelacion.Rows(0)
                lblProximaCuota.InnerText = Convert.ToInt32(fila("cuotas_pendientes")) & " cuotas pendientes"
                lblTotalCancelacion.InnerText = PrestamoBLL.FormatoMoneda(DecimalDe(fila("total_cancelacion")))
            Else
                lblProximaCuota.InnerText = "-"
                lblTotalCancelacion.InnerText = "B/. 0.00"
            End If
        Catch ex As Exception
            lblResumenAnticipo.InnerHtml = "<span class=""mensaje-error"">No fue posible calcular los resumenes: " &
                Server.HtmlEncode(ex.Message) & "</span>"
        End Try
    End Sub

    Private Sub MostrarResumenAnticipo(fila As DataRow)
        Dim vencidas As Integer = Convert.ToInt32(fila("cuotas_vencidas"))
        Dim html As New System.Text.StringBuilder()

        html.Append("<span>Interes devengado: <strong>")
        html.Append(PrestamoBLL.FormatoMoneda(DecimalDe(fila("interes_devengado"))))
        html.Append("</strong> | Mora vencidas: <strong>")
        html.Append(PrestamoBLL.FormatoMoneda(DecimalDe(fila("mora_vencidas"))))
        html.Append("</strong> | Capital abonado: <strong>")
        html.Append(PrestamoBLL.FormatoMoneda(DecimalDe(fila("capital_abonado"))))
        html.Append("</strong> | Nuevo capital: <strong>")
        html.Append(PrestamoBLL.FormatoMoneda(DecimalDe(fila("nuevo_capital"))))
        html.Append("</strong> | Ahorro estimado: <strong>")
        html.Append(PrestamoBLL.FormatoMoneda(DecimalDe(fila("ahorro_intereses"))))
        html.Append("</strong></span>")

        Dim nuevas As Integer = Convert.ToInt32(fila("nuevas_cuotas"))
        If nuevas > 0 Then
            html.Append("<br /><span>Nueva tabla: ")
            html.Append(nuevas)
            html.Append(" cuota(s) de <strong>")
            html.Append(PrestamoBLL.FormatoMoneda(DecimalDe(fila("nueva_cuota"))))
            html.Append("</strong> | Nuevo total: <strong>")
            html.Append(PrestamoBLL.FormatoMoneda(DecimalDe(fila("nuevo_total_pagar"))))
            html.Append("</strong></span>")
        End If

        If vencidas > 0 Then
            html.Append("<br /><span class=""mensaje-error"">El prestamo tiene ")
            html.Append(vencidas)
            html.Append(" cuota(s) vencida(s). Cobrelas antes de aplicar un anticipo.</span>")
        End If

        lblResumenAnticipo.InnerHtml = html.ToString()
    End Sub

    Private Function ParseMontoAnticipo(ByRef monto As Decimal) As Boolean
        Dim texto As String = txtMontoAnticipo.Text.Trim()
        If texto = "" Then
            Return False
        End If
        If Not Decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, monto) Then
            Return False
        End If
        Return monto >= 0.01D AndAlso monto <= 999999999.99D
    End Function

    Private Sub LimpiarResumenesAnticipo()
        lblProximaCuota.InnerText = "-"
        lblInteresesPagados.InnerText = "B/. 0.00"
        lblTotalCancelacion.InnerText = "B/. 0.00"
        lblResumenAnticipo.InnerHtml = ""
    End Sub

    Private Sub MostrarAlerta(texto As String, tipo As String)
        If texto = "" Then
            alertaPago.Attributes("class") = "alerta"
            alertaPago.InnerHtml = ""
        Else
            alertaPago.Attributes("class") = "alerta alerta-" & tipo & " visible"
            alertaPago.InnerHtml = texto
        End If
    End Sub

    Private Function DecimalDe(valor As Object) As Decimal
        If valor Is Nothing OrElse valor Is DBNull.Value Then
            Return 0D
        End If
        Return Convert.ToDecimal(valor)
    End Function

    Private Function Texto(valor As Object) As String
        If valor Is Nothing OrElse valor Is DBNull.Value Then
            Return ""
        End If
        Return valor.ToString()
    End Function

    Private Function FechaTexto(valor As Object) As String
        If valor Is Nothing OrElse valor Is DBNull.Value Then
            Return "Pendiente"
        End If
        Return Convert.ToDateTime(valor).ToString("dd/MM/yyyy")
    End Function

End Class
