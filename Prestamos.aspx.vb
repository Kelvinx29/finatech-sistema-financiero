Imports System.Data
Imports System.Globalization
Imports System.Web.UI.WebControls

' Pantalla de consulta de prestamos: historial por cliente, detalle del
' prestamo, registro de desembolsos, tabla de amortizacion y refinanciamientos.
Partial Class PrestamosPagina
    Inherits PaginaProtegida

    Protected Sub Page_Load(sender As Object, e As EventArgs)
        ExigirRol("ADMINISTRADOR", "OFICIAL_CREDITO", "CAJERO", "CONSULTA")
        If Not IsPostBack Then
            CargarGrilla()
        End If
    End Sub

    Private Sub CargarGrilla()
        gvPrestamos.DataSource = PrestamoBLL.Listar(ddlEstadoFiltro.SelectedValue, txtCedula.Text)
        gvPrestamos.DataBind()
    End Sub

    Protected Sub Filtro_Changed(sender As Object, e As EventArgs)
        pnlDetalle.Visible = False
        pnlDesembolso.Visible = False
        panelCuotas.Visible = False
        CargarGrilla()
    End Sub

    Protected Sub btnBuscar_Click(sender As Object, e As EventArgs)
        pnlDetalle.Visible = False
        pnlDesembolso.Visible = False
        panelCuotas.Visible = False
        CargarGrilla()
    End Sub

    ' Acciones por fila: detalle, desembolso, cuotas y refinanciamiento.
    Protected Sub gvPrestamos_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandArgument Is Nothing Then
            Return
        End If
        Dim prestamoId As Integer
        If Not Integer.TryParse(e.CommandArgument.ToString(), prestamoId) Then
            Return
        End If

        Dim mensaje As String = ""
        Try
            Select Case e.CommandName
                Case "Detalle"
                    MostrarDetalle(prestamoId)
                    Return
                Case "Desembolsar"
                    If Not TieneRol("ADMINISTRADOR", "OFICIAL_CREDITO") Then
                        MostrarAlerta("Su rol no permite registrar desembolsos.", "dorado")
                        Return
                    End If
                    MostrarDesembolso(prestamoId)
                    Return
                Case "Cuotas"
                    MostrarCuotas(prestamoId)
                    Return
                Case "Refinanciar"
                    If Not TieneRol("ADMINISTRADOR", "OFICIAL_CREDITO") Then
                        MostrarAlerta("Su rol no permite registrar refinanciamientos.", "dorado")
                        Return
                    End If
                    Dim exito As Boolean = PrestamoBLL.Refinanciar(prestamoId, UsuarioActual, mensaje)
                    MostrarAlerta(mensaje, If(exito, "exito", "dorado"))
                    CargarGrilla()
                Case "Cancelar"
                    If Not TieneRol("ADMINISTRADOR", "OFICIAL_CREDITO") Then
                        MostrarAlerta("Su rol no permite cancelar prestamos.", "dorado")
                        Return
                    End If
                    Dim exito As Boolean = PrestamoBLL.CancelarAnticipadamente(
                        prestamoId, "EFECTIVO", UsuarioActual, mensaje)
                    MostrarAlerta(mensaje, If(exito, "exito", "dorado"))
                    CargarGrilla()
            End Select
        Catch ex As Exception
            MostrarAlerta("No se pudo completar la accion. Detalle: " & Server.HtmlEncode(ex.Message), "dorado")
        End Try
    End Sub

    ' Muestra la tabla de amortizacion registrada del prestamo seleccionado.
    Private Sub MostrarCuotas(prestamoId As Integer)
        gvCuotas.DataSource = PrestamoBLL.ListarCuotas(prestamoId)
        gvCuotas.DataBind()
        panelCuotas.Visible = True
        tituloCuotas.InnerText = "Tabla de amortizacion del prestamo #" & prestamoId
    End Sub

    ' Muestra el detalle completo del prestamo seleccionado.
    Private Sub MostrarDetalle(prestamoId As Integer)
        Dim tabla As DataTable = PrestamoBLL.ObtenerDetalle(prestamoId)
        If tabla.Rows.Count = 0 Then
            MostrarAlerta("El prestamo indicado no existe.", "dorado")
            Return
        End If

        Dim fila As DataRow = tabla.Rows(0)
        lblDetNumero.Text = Texto(fila("numero_prestamo"))
        lblDetEstado.Text = Texto(fila("estado"))
        lblDetCliente.Text = Texto(fila("cliente_nombre"))
        lblDetCedula.Text = Texto(fila("cedula"))
        lblDetProducto.Text = Texto(fila("producto_financiero"))
        lblDetMetodo.Text = Texto(fila("metodo_calculo"))
        lblDetMontoSolicitado.Text = MontoTexto(fila("monto_solicitado"))
        lblDetMontoAprobado.Text = MontoTexto(fila("monto_aprobado"))
        lblDetTasa.Text = PorcentajeTexto(fila("tasa_interes"))
        lblDetTipoTasa.Text = Texto(fila("tipo_tasa"))
        lblDetPlazo.Text = Texto(fila("plazo")) & " meses (" & Texto(fila("cantidad_cuotas")) & " cuotas)"
        lblDetPeriodicidad.Text = Texto(fila("periodicidad"))
        lblDetComision.Text = MontoTexto(fila("comision"))
        lblDetGastos.Text = MontoTexto(fila("gastos_asociados"))
        lblDetNeto.Text = MontoTexto(NetoDesembolso(fila))
        lblDetTotalPagar.Text = MontoTexto(fila("total_pagar"))
        lblDetTIE.Text = PorcentajeTexto(fila("tasa_efectiva"))
        lblDetCosto.Text = MontoTexto(fila("costo_total"))
        lblDetFechaSolicitud.Text = FechaTexto(fila("fecha_solicitud"))
        lblDetFechaAprobacion.Text = FechaTexto(fila("fecha_aprobacion"))
        lblDetFechaDesembolso.Text = FechaTexto(fila("fecha_desembolso"))
        lblDetSaldo.Text = MontoTexto(fila("saldo_pendiente"))
        lblDetSaldoCapital.Text = MontoTexto(fila("saldo_capital"))

        tituloDetalle.InnerText = "Detalle del prestamo " & Texto(fila("numero_prestamo"))
        pnlDesembolso.Visible = False
        panelCuotas.Visible = False
        pnlDetalle.Visible = True
        MostrarAlerta("", "")
    End Sub

    ' Prepara el panel para registrar el desembolso de un prestamo aprobado.
    Private Sub MostrarDesembolso(prestamoId As Integer)
        Dim tabla As DataTable = PrestamoBLL.ObtenerDetalle(prestamoId)
        If tabla.Rows.Count = 0 Then
            MostrarAlerta("El prestamo indicado no existe.", "dorado")
            Return
        End If

        Dim fila As DataRow = tabla.Rows(0)
        Dim estado As String = Texto(fila("estado"))
        If estado <> "APROBADO" Then
            MostrarAlerta("Solo se pueden desembolsar prestamos en estado APROBADO. Estado actual: " & estado & ".", "dorado")
            Return
        End If

        Dim montoAprobado As Decimal = DecimalDe(fila("monto_aprobado"))
        Dim comision As Decimal = DecimalDe(fila("comision"))
        Dim gastos As Decimal = DecimalDe(fila("gastos_asociados"))
        Dim neto As Decimal = NetoDesembolso(fila)
        Dim fechaAprobacion As Object = fila("fecha_aprobacion")

        hfPrestamoDesembolsar.Value = prestamoId.ToString()
        lblDesembolsoResumen.InnerText = "Prestamo " & Texto(fila("numero_prestamo")) &
            " | Cliente: " & Texto(fila("cliente_nombre")) &
            " | Monto aprobado: B/. " & montoAprobado.ToString("N2") &
            " | Plazo: " & Texto(fila("plazo")) & " meses (" & Texto(fila("cantidad_cuotas")) & " cuotas)" &
            " | Metodo: " & Texto(fila("metodo_calculo"))
        lblDesembolsoMonto.Text = montoAprobado.ToString("N2")
        lblDesembolsoCargos.Text = (comision + gastos).ToString("N2")
        lblDesembolsoNeto.Text = neto.ToString("N2")
        txtFechaDesembolso.Text = Date.Today.ToString("yyyy-MM-dd")

        ' La fecha no puede ser futura ni anterior a la fecha de aprobacion.
        txtFechaDesembolso.Attributes("max") = Date.Today.ToString("yyyy-MM-dd")
        If fechaAprobacion IsNot DBNull.Value AndAlso fechaAprobacion IsNot Nothing Then
            txtFechaDesembolso.Attributes("min") = Convert.ToDateTime(fechaAprobacion).ToString("yyyy-MM-dd")
        End If

        pnlDetalle.Visible = False
        panelCuotas.Visible = False
        pnlDesembolso.Visible = True
        MostrarAlerta("", "")
    End Sub

    Protected Sub btnConfirmarDesembolso_Click(sender As Object, e As EventArgs)
        If Not TieneRol("ADMINISTRADOR", "OFICIAL_CREDITO") Then
            MostrarAlerta("Su rol no permite registrar desembolsos.", "dorado")
            Return
        End If
        Try
            Dim prestamoId As Integer
            If Not Integer.TryParse(hfPrestamoDesembolsar.Value, prestamoId) OrElse prestamoId <= 0 Then
                MostrarAlerta("Debe seleccionar un prestamo valido para desembolsar.", "dorado")
                Return
            End If

            Dim fecha As Date
            If Not Date.TryParseExact(txtFechaDesembolso.Text.Trim(), "yyyy-MM-dd",
                                      CultureInfo.InvariantCulture, DateTimeStyles.None, fecha) Then
                MostrarAlerta("Debe indicar una fecha de desembolso valida.", "dorado")
                Return
            End If

            Dim mensaje As String = ""
            If PrestamoBLL.Desembolsar(prestamoId, fecha, UsuarioActual, mensaje) Then
                pnlDesembolso.Visible = False
                CargarGrilla()
                ' MostrarDetalle limpia el alerta, por eso el mensaje de exito
                ' se muestra al final para que el usuario vea el neto entregado.
                MostrarDetalle(prestamoId)
                MostrarAlerta(mensaje, "exito")
            Else
                MostrarAlerta(mensaje, "dorado")
            End If
        Catch ex As Exception
            MostrarAlerta("No se pudo registrar el desembolso. Detalle: " & Server.HtmlEncode(ex.Message), "dorado")
        End Try
    End Sub

    Protected Sub btnCancelarDesembolso_Click(sender As Object, e As EventArgs)
        pnlDesembolso.Visible = False
        MostrarAlerta("", "")
    End Sub

    Protected Sub btnCerrarDetalle_Click(sender As Object, e As EventArgs)
        pnlDetalle.Visible = False
        MostrarAlerta("", "")
    End Sub

    ' Oculta acciones que no aplican al estado del prestamo o al rol del usuario.
    Protected Sub gvPrestamos_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType <> DataControlRowType.DataRow Then
            Return
        End If
        Dim fila As DataRowView = TryCast(e.Row.DataItem, DataRowView)
        If fila Is Nothing Then
            Return
        End If

        Dim estado As String = fila("estado").ToString()
        Dim puedeModificar As Boolean = TieneRol("ADMINISTRADOR", "OFICIAL_CREDITO")

        Dim lnkDesembolsar As LinkButton = TryCast(e.Row.FindControl("lnkDesembolsar"), LinkButton)
        If lnkDesembolsar IsNot Nothing Then
            lnkDesembolsar.Visible = puedeModificar AndAlso estado = "APROBADO"
        End If

        Dim lnkCuotas As LinkButton = TryCast(e.Row.FindControl("lnkCuotas"), LinkButton)
        If lnkCuotas IsNot Nothing Then
            lnkCuotas.Visible = estado <> "APROBADO"
        End If

        Dim lnkRefinanciar As LinkButton = TryCast(e.Row.FindControl("lnkRefinanciar"), LinkButton)
        If lnkRefinanciar IsNot Nothing Then
            lnkRefinanciar.Visible = puedeModificar AndAlso (estado = "VIGENTE" OrElse estado = "EN_MORA")
        End If

        Dim lnkCancelar As LinkButton = TryCast(e.Row.FindControl("lnkCancelar"), LinkButton)
        If lnkCancelar IsNot Nothing Then
            lnkCancelar.Visible = puedeModificar AndAlso
                (estado = "DESEMBOLSADO" OrElse estado = "VIGENTE" OrElse estado = "EN_MORA")
        End If
    End Sub

    Private Function NetoDesembolso(fila As DataRow) As Decimal
        If fila("monto_neto") IsNot DBNull.Value AndAlso fila("monto_neto") IsNot Nothing Then
            Return DecimalDe(fila("monto_neto"))
        End If
        Return Math.Round(DecimalDe(fila("monto_aprobado")) - DecimalDe(fila("comision")) -
                          DecimalDe(fila("gastos_asociados")), 2, MidpointRounding.AwayFromZero)
    End Function

    Private Function DecimalDe(valor As Object) As Decimal
        If valor Is Nothing OrElse valor Is DBNull.Value Then
            Return 0D
        End If
        Return Convert.ToDecimal(valor)
    End Function

    Private Function MontoTexto(valor As Object) As String
        If valor Is Nothing OrElse valor Is DBNull.Value Then
            Return "-"
        End If
        Return "B/. " & Convert.ToDecimal(valor).ToString("N2")
    End Function

    Private Function PorcentajeTexto(valor As Object) As String
        If valor Is Nothing OrElse valor Is DBNull.Value Then
            Return "-"
        End If
        Return Convert.ToDecimal(valor).ToString("N2") & " %"
    End Function

    Private Function FechaTexto(valor As Object) As String
        If valor Is Nothing OrElse valor Is DBNull.Value Then
            Return "Pendiente"
        End If
        Return Convert.ToDateTime(valor).ToString("dd/MM/yyyy")
    End Function

    Private Function Texto(valor As Object) As String
        If valor Is Nothing OrElse valor Is DBNull.Value Then
            Return ""
        End If
        Return valor.ToString()
    End Function

    Private Sub MostrarAlerta(texto As String, tipo As String)
        If texto = "" Then
            alertaPrestamo.Attributes("class") = "alerta"
            alertaPrestamo.InnerHtml = ""
        Else
            alertaPrestamo.Attributes("class") = "alerta alerta-" & tipo & " visible"
            alertaPrestamo.InnerHtml = texto
        End If
    End Sub

End Class
