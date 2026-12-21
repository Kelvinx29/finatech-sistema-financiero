Imports System.Data
Imports System.Globalization
Imports System.Web.UI.WebControls

' Pantalla de administracion de productos financieros.
' Rol exclusivo: administrador (secciones 3 y 11 del enunciado).
Partial Class ProductosPagina
    Inherits PaginaProtegida

    Protected Sub Page_Load(sender As Object, e As EventArgs)
        ExigirRol("ADMINISTRADOR")
        If Not IsPostBack Then
            CargarMetodosProducto()
            CargarGrilla()
        End If
    End Sub

    Private Sub CargarMetodosProducto()
        ddlMetodoProducto.DataSource = MetodoCalculoPrestamo.ListarOpcionesMetodo()
        ddlMetodoProducto.DataTextField = "Etiqueta"
        ddlMetodoProducto.DataValueField = "Clave"
        ddlMetodoProducto.DataBind()
        If ddlMetodoProducto.Items.Count > 0 Then
            ddlMetodoProducto.SelectedValue = MetodoCalculoPrestamo.MetodoPorDefecto()
        End If
    End Sub

    Private Sub CargarGrilla()
        gvProductos.DataSource = ProductoBLL.Listar()
        gvProductos.DataBind()
    End Sub

    Protected Sub btnGuardar_Click(sender As Object, e As EventArgs)
        Try
            Dim producto As New ProductoFinanciero() With {
                .Id = Entero(hfProductoId.Value),
                .Nombre = txtNombre.Text.Trim(),
                .Descripcion = txtDescripcion.Text.Trim(),
                .MontoMinimo = DecimalDe(txtMontoMinimo.Text),
                .MontoMaximo = DecimalDe(txtMontoMaximo.Text),
                .TasaBase = DecimalDe(txtTasaBase.Text),
                .ComisionFija = DecimalDe(txtComisionFija.Text),
                .ComisionPorcentaje = DecimalDe(txtComisionPorcentaje.Text),
                .GastosFijos = DecimalDe(txtGastosFijos.Text),
                .MetodoCalculo = ddlMetodoProducto.SelectedValue,
                .PlazoMinimo = Entero(txtPlazoMinimo.Text),
                .PlazoMaximo = Entero(txtPlazoMaximo.Text),
                .Estado = ddlEstado.SelectedValue
            }

            Dim mensaje As String = ""
            Dim exito As Boolean
            If producto.Id > 0 Then
                exito = ProductoBLL.Modificar(producto, UsuarioActual, mensaje)
            Else
                exito = ProductoBLL.Crear(producto, UsuarioActual, mensaje)
            End If

            MostrarAlerta(mensaje, If(exito, "exito", "dorado"))
            If exito Then
                LimpiarFormulario()
                CargarGrilla()
            End If
        Catch ex As Exception
            MostrarAlerta("No se pudo guardar el producto. Detalle: " & Server.HtmlEncode(ex.Message), "dorado")
        End Try
    End Sub

    Protected Sub btnLimpiar_Click(sender As Object, e As EventArgs)
        LimpiarFormulario()
        MostrarAlerta("", "")
    End Sub

    Protected Sub gvProductos_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandArgument Is Nothing Then
            Return
        End If
        Dim productoId As Integer
        If Not Integer.TryParse(e.CommandArgument.ToString(), productoId) Then
            Return
        End If

        Dim mensaje As String = ""
        Try
            If e.CommandName = "Editar" Then
                CargarProducto(productoId)
                Return
            End If

            If e.CommandName = "Estado" Then
                Dim tabla As DataTable = ProductoBLL.ObtenerPorId(productoId)
                If tabla.Rows.Count = 0 Then
                    MostrarAlerta("El producto indicado no existe.", "dorado")
                    Return
                End If
                Dim estadoActual As String = tabla.Rows(0)("estado").ToString()
                Dim estadoNuevo As String = If(estadoActual = "ACTIVO", "INACTIVO", "ACTIVO")
                Dim exito As Boolean = ProductoBLL.CambiarEstado(productoId, estadoNuevo, UsuarioActual, mensaje)
                MostrarAlerta(mensaje, If(exito, "exito", "dorado"))
                CargarGrilla()
            End If
        Catch ex As Exception
            MostrarAlerta("No se pudo completar la accion. Detalle: " & Server.HtmlEncode(ex.Message), "dorado")
        End Try
    End Sub

    ' Carga los datos del producto en el formulario para editar.
    Private Sub CargarProducto(productoId As Integer)
        Dim tabla As DataTable = ProductoBLL.ObtenerPorId(productoId)
        If tabla.Rows.Count = 0 Then
            MostrarAlerta("El producto indicado no existe.", "dorado")
            Return
        End If
        Dim fila As DataRow = tabla.Rows(0)
        hfProductoId.Value = fila("id").ToString()
        txtNombre.Text = fila("nombre").ToString()
        txtDescripcion.Text = If(fila("descripcion") Is DBNull.Value, "", fila("descripcion").ToString())
        txtMontoMinimo.Text = Convert.ToDecimal(fila("monto_minimo")).ToString("0.##")
        txtMontoMaximo.Text = Convert.ToDecimal(fila("monto_maximo")).ToString("0.##")
        txtTasaBase.Text = Convert.ToDecimal(fila("tasa_base")).ToString("0.##")
        txtComisionFija.Text = Convert.ToDecimal(fila("comision_fija")).ToString("0.00")
        txtComisionPorcentaje.Text = Convert.ToDecimal(If(fila("comision_porcentaje") Is DBNull.Value, 0D, fila("comision_porcentaje"))).ToString("0.00")
        txtGastosFijos.Text = Convert.ToDecimal(fila("gastos_fijos")).ToString("0.00")
        Dim metodoGuardado As String = fila("metodo_calculo").ToString()
        If ddlMetodoProducto.Items.FindByValue(metodoGuardado) IsNot Nothing Then
            ddlMetodoProducto.SelectedValue = metodoGuardado
        Else
            ddlMetodoProducto.SelectedValue = MetodoCalculoPrestamo.MetodoPorDefecto()
        End If
        txtPlazoMinimo.Text = fila("plazo_minimo").ToString()
        txtPlazoMaximo.Text = fila("plazo_maximo").ToString()
        ddlEstado.SelectedValue = fila("estado").ToString()
        MostrarAlerta("Producto cargado en el formulario para editar.", "exito")
    End Sub

    ' Etiqueta del enlace de activar o desactivar segun el estado actual.
    Protected Sub gvProductos_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType <> DataControlRowType.DataRow Then
            Return
        End If
        Dim fila As DataRowView = TryCast(e.Row.DataItem, DataRowView)
        If fila Is Nothing Then
            Return
        End If
        Dim lnkEstado As LinkButton = TryCast(e.Row.FindControl("lnkEstado"), LinkButton)
        If lnkEstado IsNot Nothing Then
            lnkEstado.Text = If(fila("estado").ToString() = "ACTIVO", "Desactivar", "Activar")
        End If
    End Sub

    Private Sub LimpiarFormulario()
        hfProductoId.Value = "0"
        txtNombre.Text = ""
        txtDescripcion.Text = ""
        txtMontoMinimo.Text = ""
        txtMontoMaximo.Text = ""
        txtTasaBase.Text = ""
        txtComisionFija.Text = "0.00"
        txtComisionPorcentaje.Text = "0.00"
        txtGastosFijos.Text = "0.00"
        If ddlMetodoProducto.Items.Count > 0 Then
            ddlMetodoProducto.SelectedValue = MetodoCalculoPrestamo.MetodoPorDefecto()
        End If
        txtPlazoMinimo.Text = ""
        txtPlazoMaximo.Text = ""
        ddlEstado.SelectedValue = "ACTIVO"
    End Sub

    Private Sub MostrarAlerta(texto As String, tipo As String)
        If texto = "" Then
            alertaProducto.Attributes("class") = "alerta"
            alertaProducto.InnerHtml = ""
        Else
            alertaProducto.Attributes("class") = "alerta alerta-" & tipo & " visible"
            alertaProducto.InnerHtml = texto
        End If
    End Sub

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
