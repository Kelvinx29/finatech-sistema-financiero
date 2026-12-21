Imports System.Collections.Generic
Imports System.Data
Imports System.Globalization
Imports System.Linq
Imports System.Text

Partial Class SimuladorPagina
    Inherits PaginaProtegida

    Protected Sub Page_Load(sender As Object, e As EventArgs)
        ExigirRol("ADMINISTRADOR", "OFICIAL_CREDITO", "CONSULTA")
        ' La simulacion no puede iniciar en una fecha futura.
        txtFechaInicio.Attributes("max") = DateTime.Today.ToString("yyyy-MM-dd")
        If Not IsPostBack Then
            CargarMetodos()
            txtFechaInicio.Text = DateTime.Today.ToString("yyyy-MM-dd")
        End If
    End Sub

    Private Sub CargarMetodos()
        ddlMetodo.DataSource = MetodoCalculoPrestamo.ListarOpcionesMetodo()
        ddlMetodo.DataTextField = "Etiqueta"
        ddlMetodo.DataValueField = "Clave"
        ddlMetodo.DataBind()
        If ddlMetodo.Items.Count > 0 Then
            ddlMetodo.SelectedValue = MetodoCalculoPrestamo.MetodoPorDefecto()
        End If
    End Sub

    Protected Sub btnSimular_Click(sender As Object, e As EventArgs)
        Dim monto As Decimal = DecimalDe(txtMonto.Text)
        Dim tasa As Decimal = DecimalDe(txtTasa.Text)
        Dim plazo As Integer = Entero(txtPlazo.Text)

        Dim errorValidacion As String = PrestamoBLL.ValidarSimulacion(monto, tasa, plazo, ddlPeriodicidad.SelectedValue)
        If errorValidacion <> "" Then
            alertaSimulador.Attributes("class") = "alerta alerta-dorado visible"
            alertaSimulador.InnerHtml = errorValidacion
            pnlResultado.Visible = False
            Return
        End If

        Dim fechaInicio As Date = DateTime.Today
        Dim fechaTemp As Date
        If DateTime.TryParse(txtFechaInicio.Text, fechaTemp) Then
            fechaInicio = fechaTemp
        End If

        Try
            Dim metodo As MetodoCalculoPrestamo = MetodoCalculoPrestamo.Crear(
                ddlMetodo.SelectedValue, monto, tasa, plazo, ddlPeriodicidad.SelectedValue, fechaInicio)

            Dim cuotas As List(Of CuotaPrestamo) = metodo.GenerarAmortizacion()
            If cuotas Is Nothing OrElse cuotas.Count = 0 Then
                Throw New InvalidOperationException("El metodo seleccionado no genero cuotas.")
            End If

            Dim totalInteres As Decimal = cuotas.Sum(Function(c) c.Interes)
            Dim totalPagar As Decimal = cuotas.Sum(Function(c) c.Cuota)

            resCuota.InnerText = PrestamoBLL.FormatoMoneda(cuotas(0).Cuota)
            resInteres.InnerText = PrestamoBLL.FormatoMoneda(totalInteres)
            resMonto.InnerText = PrestamoBLL.FormatoMoneda(monto)
            resCuotas.InnerText = cuotas.Count.ToString() & " cuota" & If(cuotas.Count = 1, "", "s") &
                " (cada " & metodo.MesesPorPeriodo & " mes" & If(metodo.MesesPorPeriodo = 1, "", "es") & ")"
            resTotal.InnerText = PrestamoBLL.FormatoMoneda(totalPagar)

            Dim html As New StringBuilder()
            For Each cuota As CuotaPrestamo In cuotas
                html.Append("<tr>")
                html.Append("<td>").Append(cuota.Numero).Append("</td>")
                html.Append("<td>").Append(cuota.FechaVencimiento.ToString("dd/MM/yyyy")).Append("</td>")
                html.Append("<td class=""num"">").Append(cuota.Cuota.ToString("N2")).Append("</td>")
                html.Append("<td class=""num"">").Append(cuota.Interes.ToString("N2")).Append("</td>")
                html.Append("<td class=""num"">").Append(cuota.Capital.ToString("N2")).Append("</td>")
                html.Append("<td class=""num monto-dorado"">").Append(cuota.Saldo.ToString("N2")).Append("</td>")
                html.Append("</tr>")
            Next
            cuerpoAmortizacion.InnerHtml = html.ToString()

            alertaSimulador.Attributes("class") = "alerta"
            alertaSimulador.InnerHtml = ""
            pnlResultado.Visible = True
        Catch ex As Exception
            pnlResultado.Visible = False
            alertaSimulador.Attributes("class") = "alerta alerta-error visible"
            alertaSimulador.InnerHtml = "No se pudo generar la simulacion: " & ex.Message
        End Try
    End Sub

    Protected Sub btnComparar_Click(sender As Object, e As EventArgs)
        Dim monto As Decimal = DecimalDe(txtMonto.Text)
        Dim tasa As Decimal = DecimalDe(txtTasa.Text)
        Dim plazo As Integer = Entero(txtPlazo.Text)

        Dim errorValidacion As String = PrestamoBLL.ValidarSimulacion(monto, tasa, plazo, ddlPeriodicidad.SelectedValue)
        If errorValidacion <> "" Then
            alertaSimulador.Attributes("class") = "alerta alerta-dorado visible"
            alertaSimulador.InnerHtml = errorValidacion
            pnlResultado.Visible = False
            pnlComparativo.Visible = False
            Return
        End If

        Dim fechaInicio As Date = DateTime.Today
        Dim fechaTemp As Date
        If DateTime.TryParse(txtFechaInicio.Text, fechaTemp) Then
            fechaInicio = fechaTemp
        End If

        Try
            ' Calcula los metodos registrados con los mismos datos para compararlos.
            Dim tabla As New DataTable()
            tabla.Columns.Add("metodo", GetType(String))
            tabla.Columns.Add("cuota", GetType(Decimal))
            tabla.Columns.Add("total_interes", GetType(Decimal))
            tabla.Columns.Add("total_pagar", GetType(Decimal))
            tabla.Columns.Add("primera_cuota", GetType(Decimal))
            tabla.Columns.Add("ultima_cuota", GetType(Decimal))

            For Each nombreMetodo As String In MetodoCalculoPrestamo.ListarMetodos()
                Dim metodo As MetodoCalculoPrestamo = MetodoCalculoPrestamo.Crear(
                    nombreMetodo, monto, tasa, plazo, ddlPeriodicidad.SelectedValue, fechaInicio)
                Dim cuotas As List(Of CuotaPrestamo) = metodo.GenerarAmortizacion()
                If cuotas Is Nothing OrElse cuotas.Count = 0 Then
                    Continue For
                End If
                Dim fila As DataRow = tabla.NewRow()
                fila("metodo") = MetodoCalculoPrestamo.ObtenerEtiqueta(nombreMetodo)
                fila("cuota") = metodo.CalcularCuotaReferencia()
                fila("total_interes") = cuotas.Sum(Function(c) c.Interes)
                fila("total_pagar") = cuotas.Sum(Function(c) c.Cuota)
                fila("primera_cuota") = cuotas(0).Cuota
                fila("ultima_cuota") = cuotas(cuotas.Count - 1).Cuota
                tabla.Rows.Add(fila)
            Next

            gvComparativo.DataSource = tabla
            gvComparativo.DataBind()
            pnlComparativo.Visible = True
            pnlResultado.Visible = False
            alertaSimulador.Attributes("class") = "alerta"
            alertaSimulador.InnerHtml = ""
        Catch ex As Exception
            pnlComparativo.Visible = False
            alertaSimulador.Attributes("class") = "alerta alerta-error visible"
            alertaSimulador.InnerHtml = "No se pudo generar el comparativo: " & ex.Message
        End Try
    End Sub

    Protected Sub btnLimpiar_Click(sender As Object, e As EventArgs)
        txtMonto.Text = ""
        txtTasa.Text = ""
        txtPlazo.Text = ""
        ddlPeriodicidad.SelectedValue = "MENSUAL"
        ddlMetodo.SelectedIndex = 0
        txtFechaInicio.Text = DateTime.Today.ToString("yyyy-MM-dd")
        pnlResultado.Visible = False
        pnlComparativo.Visible = False
        alertaSimulador.Attributes("class") = "alerta"
        alertaSimulador.InnerHtml = ""
    End Sub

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

    Private Function Entero(texto As String) As Integer
        Dim resultado As Integer
        If String.IsNullOrWhiteSpace(texto) Then
            Return 0
        End If
        If Integer.TryParse(texto.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, resultado) Then
            Return resultado
        End If
        Return 0
    End Function

End Class
