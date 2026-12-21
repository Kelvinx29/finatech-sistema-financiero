Imports System.Data
Imports System.Globalization
Imports System.Text.RegularExpressions
Imports System.Web.UI.WebControls

Partial Class ClientesPagina
    Inherits PaginaProtegida

    Protected Sub Page_Load(sender As Object, e As EventArgs)
        ExigirRol("ADMINISTRADOR", "OFICIAL_CREDITO", "CONSULTA")
        If Not IsPostBack Then
            Try
                CargarProvincias()
                CargarGrilla()
                Dim soloLectura As Boolean = Not TieneRol("ADMINISTRADOR", "OFICIAL_CREDITO")
                btnGuardar.Visible = Not soloLectura
                pnlRegistro.Visible = Not soloLectura
            Catch ex As Exception
                alertaCliente.Attributes("class") = "alerta alerta-dorado visible"
                alertaCliente.InnerHtml = "No fue posible consultar la base de datos. Detalle: " & Server.HtmlEncode(ex.Message)
            End Try
        End If
    End Sub

    Private Sub CargarProvincias()
        ddlProvincia.DataSource = UbicacionDAO.ListarProvincias()
        ddlProvincia.DataTextField = "Nombre"
        ddlProvincia.DataValueField = "Id"
        ddlProvincia.DataBind()
        AgregarInicial(ddlProvincia, "-- Seleccione provincia --")
    End Sub

    Private Sub CargarDistritos(provinciaId As Integer)
        ddlDistrito.Items.Clear()
        If provinciaId > 0 Then
            ddlDistrito.DataSource = UbicacionDAO.ListarDistritos(provinciaId)
            ddlDistrito.DataTextField = "Nombre"
            ddlDistrito.DataValueField = "Id"
            ddlDistrito.DataBind()
        End If
        AgregarInicial(ddlDistrito, "-- Seleccione distrito --")
        ddlCorregimiento.Items.Clear()
        AgregarInicial(ddlCorregimiento, "-- Seleccione corregimiento --")
    End Sub

    Private Sub CargarCorregimientos(distritoId As Integer)
        ddlCorregimiento.Items.Clear()
        If distritoId > 0 Then
            ddlCorregimiento.DataSource = UbicacionDAO.ListarCorregimientos(distritoId)
            ddlCorregimiento.DataTextField = "Nombre"
            ddlCorregimiento.DataValueField = "Id"
            ddlCorregimiento.DataBind()
        End If
        AgregarInicial(ddlCorregimiento, "-- Seleccione corregimiento --")
    End Sub

    Private Sub AgregarInicial(lista As System.Web.UI.WebControls.DropDownList, texto As String)
        lista.Items.Insert(0, New System.Web.UI.WebControls.ListItem(texto, ""))
    End Sub

    Private Sub CargarGrilla()
        gvClientes.DataSource = ClienteBLL.Listar()
        gvClientes.DataBind()
    End Sub

    Protected Sub ddlProvincia_SelectedIndexChanged(sender As Object, e As EventArgs)
        Try
            CargarDistritos(Entero(ddlProvincia.SelectedValue))
        Catch ex As Exception
            alertaCliente.Attributes("class") = "alerta alerta-dorado visible"
            alertaCliente.InnerHtml = "No se pudieron cargar los distritos. Detalle: " & Server.HtmlEncode(ex.Message)
        End Try
    End Sub

    Protected Sub ddlDistrito_SelectedIndexChanged(sender As Object, e As EventArgs)
        Try
            CargarCorregimientos(Entero(ddlDistrito.SelectedValue))
        Catch ex As Exception
            alertaCliente.Attributes("class") = "alerta alerta-dorado visible"
            alertaCliente.InnerHtml = "No se pudieron cargar los corregimientos. Detalle: " & Server.HtmlEncode(ex.Message)
        End Try
    End Sub

    Protected Sub btnGuardar_Click(sender As Object, e As EventArgs)
        If Not TieneRol("ADMINISTRADOR", "OFICIAL_CREDITO") Then
            MostrarErrorCliente("Su rol no permite crear ni modificar clientes.")
            Return
        End If

        Dim cedula As String = txtCedula.Text.Trim()
        If cedula = "" Then
            MostrarErrorCliente("La cedula es obligatoria.")
            Return
        End If
        If Not Regex.IsMatch(cedula, "^\d{1,2}-\d{1,4}-\d{1,5}$") Then
            MostrarErrorCliente("La cedula debe tener el formato 00-0000-00000 (solo numeros y guiones).")
            Return
        End If

        Dim telefono As String = txtTelefono.Text.Trim()
        If telefono <> "" AndAlso Not Regex.IsMatch(telefono, "^\d{4}-\d{4}$") Then
            MostrarErrorCliente("El telefono debe tener el formato 0000-0000.")
            Return
        End If

        ' La fecha de nacimiento es obligatoria y no puede ser posterior al 31/12/2007
        ' (edad minima para poder solicitar un prestamo).
        Dim fechaNacimiento As Date?
        Dim textoFecha As String = txtFechaNacimiento.Text.Trim()
        If textoFecha = "" Then
            MostrarErrorCliente("La fecha de nacimiento es obligatoria.")
            Return
        End If

        Dim fechaTemp As Date
        If Not Date.TryParseExact(textoFecha, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, fechaTemp) AndAlso
           Not DateTime.TryParse(textoFecha, fechaTemp) Then
            MostrarErrorCliente("La fecha de nacimiento no es valida. Use el formato dd/mm/aaaa.")
            Return
        End If

        If fechaTemp.Date > ClienteBLL.FechaNacimientoMaxima Then
            MostrarErrorCliente("La fecha de nacimiento debe ser del " & ClienteBLL.FechaNacimientoMaxima.ToString("dd/MM/yyyy") &
                                " o anterior (edad minima para pedir un prestamo).")
            Return
        End If
        If fechaTemp.Date < New Date(1900, 1, 1) Then
            MostrarErrorCliente("La fecha de nacimiento no puede ser anterior al 01/01/1900.")
            Return
        End If
        fechaNacimiento = fechaTemp.Date

        Dim ingresos As Decimal?
        Dim textoIngresos As String = txtIngresos.Text.Trim()
        Dim ingresoTemp As Decimal
        If textoIngresos <> "" Then
            If Not Decimal.TryParse(textoIngresos, NumberStyles.Any, CultureInfo.InvariantCulture, ingresoTemp) AndAlso
               Not Decimal.TryParse(textoIngresos, NumberStyles.Any, CultureInfo.CurrentCulture, ingresoTemp) Then
                MostrarErrorCliente("Los ingresos mensuales no son un numero valido.")
                Return
            End If
            If ingresoTemp < 0D OrElse ingresoTemp > 999999999.99D Then
                MostrarErrorCliente("Los ingresos deben estar entre 0.00 y 999,999,999.99.")
                Return
            End If
            ingresos = ingresoTemp
        End If

        Dim cliente As New Cliente() With {
            .Id = Entero(hfClienteId.Value),
            .TipoPersona = ddlTipoPersona.SelectedValue,
            .Cedula = txtCedula.Text.Trim(),
            .Nombre = txtNombre.Text.Trim(),
            .SegundoNombre = txtSegundoNombre.Text.Trim(),
            .Apellidos = txtApellidos.Text.Trim(),
            .SegundoApellido = txtSegundoApellido.Text.Trim(),
            .Sexo = ddlSexo.SelectedValue,
            .EstadoCivil = ddlEstadoCivil.SelectedValue,
            .Email = txtEmail.Text.Trim(),
            .Telefono = txtTelefono.Text.Trim(),
            .FechaNacimiento = fechaNacimiento,
            .ProvinciaId = Entero(ddlProvincia.SelectedValue),
            .DistritoId = Entero(ddlDistrito.SelectedValue),
            .CorregimientoId = Entero(ddlCorregimiento.SelectedValue),
            .Direccion = txtDireccion.Text.Trim(),
            .InformacionLaboral = txtInformacionLaboral.Text.Trim(),
            .Ingresos = ingresos,
            .Referencias = txtReferencias.Text.Trim(),
            .Estado = "ACTIVO"
        }

        Dim mensaje As String = ""
        Dim exito As Boolean
        If cliente.Id > 0 Then
            ' Edicion de un cliente existente.
            exito = ClienteBLL.Modificar(cliente, UsuarioActual, mensaje)
        Else
            exito = ClienteBLL.Registrar(cliente, mensaje, UsuarioActual)
        End If

        If exito Then
            alertaCliente.Attributes("class") = "alerta alerta-exito visible"
            alertaCliente.InnerHtml = mensaje
            LimpiarFormulario()
            CargarGrilla()
        Else
            alertaCliente.Attributes("class") = "alerta alerta-dorado visible"
            alertaCliente.InnerHtml = mensaje
        End If
    End Sub

    Protected Sub btnLimpiar_Click(sender As Object, e As EventArgs)
        LimpiarFormulario()
        alertaCliente.Attributes("class") = "alerta"
        alertaCliente.InnerHtml = ""
    End Sub

    ' Acciones por fila de la grilla: editar y activar o desactivar.
    Protected Sub gvClientes_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If Not TieneRol("ADMINISTRADOR", "OFICIAL_CREDITO") Then
            alertaCliente.Attributes("class") = "alerta alerta-dorado visible"
            alertaCliente.InnerHtml = "Su rol no permite modificar clientes."
            Return
        End If
        If e.CommandArgument Is Nothing Then
            Return
        End If
        Dim clienteId As Integer
        If Not Integer.TryParse(e.CommandArgument.ToString(), clienteId) Then
            Return
        End If

        Dim mensaje As String = ""
        Try
            If e.CommandName = "Editar" Then
                CargarClienteEnFormulario(clienteId)
                Return
            End If

            If e.CommandName = "Estado" Then
                Dim tabla As System.Data.DataTable = ClienteBLL.ObtenerPorId(clienteId)
                If tabla.Rows.Count = 0 Then
                    alertaCliente.Attributes("class") = "alerta alerta-dorado visible"
                    alertaCliente.InnerHtml = "El cliente indicado no existe."
                    Return
                End If
                Dim estadoActual As String = tabla.Rows(0)("estado").ToString()
                Dim estadoNuevo As String = If(estadoActual = "ACTIVO", "INACTIVO", "ACTIVO")
                Dim exito As Boolean = ClienteBLL.CambiarEstado(clienteId, estadoNuevo, UsuarioActual, mensaje)
                alertaCliente.Attributes("class") = "alerta " & If(exito, "alerta-exito", "alerta-dorado") & " visible"
                alertaCliente.InnerHtml = mensaje
                CargarGrilla()
            End If
        Catch ex As Exception
            alertaCliente.Attributes("class") = "alerta alerta-dorado visible"
            alertaCliente.InnerHtml = "No se pudo completar la accion. Detalle: " & Server.HtmlEncode(ex.Message)
        End Try
    End Sub

    ' Etiquetas y visibilidad de los enlaces de accion por fila.
    Protected Sub gvClientes_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType <> DataControlRowType.DataRow Then
            Return
        End If
        Dim puedeEditar As Boolean = TieneRol("ADMINISTRADOR", "OFICIAL_CREDITO")
        Dim lnkEditar As LinkButton = TryCast(e.Row.FindControl("lnkEditar"), LinkButton)
        Dim lnkEstado As LinkButton = TryCast(e.Row.FindControl("lnkEstado"), LinkButton)
        If lnkEditar IsNot Nothing Then
            lnkEditar.Visible = puedeEditar
        End If
        If lnkEstado IsNot Nothing Then
            lnkEstado.Visible = puedeEditar
            Dim fila As DataRowView = TryCast(e.Row.DataItem, DataRowView)
            If fila IsNot Nothing Then
                lnkEstado.Text = If(fila("estado").ToString() = "ACTIVO", "Desactivar", "Activar")
            End If
        End If
    End Sub

    ' Carga los datos del cliente en el formulario para su edicion.
    Private Sub CargarClienteEnFormulario(clienteId As Integer)
        Dim tabla As System.Data.DataTable = ClienteBLL.ObtenerPorId(clienteId)
        If tabla.Rows.Count = 0 Then
            alertaCliente.Attributes("class") = "alerta alerta-dorado visible"
            alertaCliente.InnerHtml = "El cliente indicado no existe."
            Return
        End If
        Dim fila As DataRow = tabla.Rows(0)

        hfClienteId.Value = fila("id").ToString()
        tituloFormulario.InnerText = "Editar cliente " & fila("cedula").ToString()
        ddlTipoPersona.SelectedValue = fila("tipo_persona").ToString()
        txtCedula.Text = fila("cedula").ToString()
        txtNombre.Text = fila("nombre").ToString()
        txtSegundoNombre.Text = If(fila("segundo_nombre") Is DBNull.Value, "", fila("segundo_nombre").ToString())
        txtApellidos.Text = fila("apellidos").ToString()
        txtSegundoApellido.Text = If(fila("segundo_apellido") Is DBNull.Value, "", fila("segundo_apellido").ToString())
        ddlSexo.SelectedValue = fila("sexo").ToString()
        ddlEstadoCivil.SelectedValue = fila("estado_civil").ToString()
        txtEmail.Text = If(fila("email") Is DBNull.Value, "", fila("email").ToString())
        txtTelefono.Text = If(fila("telefono") Is DBNull.Value, "", fila("telefono").ToString())
        txtFechaNacimiento.Text = If(fila("fecha_nacimiento") Is DBNull.Value, "", Convert.ToDateTime(fila("fecha_nacimiento")).ToString("yyyy-MM-dd"))
        txtDireccion.Text = If(fila("direccion") Is DBNull.Value, "", fila("direccion").ToString())
        txtInformacionLaboral.Text = If(fila("informacion_laboral") Is DBNull.Value, "", fila("informacion_laboral").ToString())
        txtIngresos.Text = If(fila("ingresos") Is DBNull.Value, "", Convert.ToDecimal(fila("ingresos")).ToString("0.##"))
        txtReferencias.Text = If(fila("referencias") Is DBNull.Value, "", fila("referencias").ToString())

        ' Cascada de ubicacion: provincia, distrito y corregimiento.
        ddlProvincia.SelectedValue = fila("provincia_id").ToString()
        CargarDistritos(Entero(fila("provincia_id").ToString()))
        ddlDistrito.SelectedValue = fila("distrito_id").ToString()
        CargarCorregimientos(Entero(fila("distrito_id").ToString()))
        ddlCorregimiento.SelectedValue = fila("corregimiento_id").ToString()

        alertaCliente.Attributes("class") = "alerta alerta-exito visible"
        alertaCliente.InnerHtml = "Cliente cargado en el formulario para editar."
        pnlRegistro.Visible = True
        btnGuardar.Focus()
    End Sub

    Protected Sub LimpiarFormulario()
        hfClienteId.Value = "0"
        tituloFormulario.InnerText = "Registro de cliente"
        ddlTipoPersona.SelectedValue = "NATURAL"
        txtCedula.Text = ""
        txtNombre.Text = ""
        txtSegundoNombre.Text = ""
        txtApellidos.Text = ""
        txtSegundoApellido.Text = ""
        ddlSexo.SelectedValue = "NO_INDICA"
        ddlEstadoCivil.SelectedValue = "NO_INDICA"
        txtEmail.Text = ""
        txtTelefono.Text = ""
        txtFechaNacimiento.Text = ""
        txtDireccion.Text = ""
        txtIngresos.Text = ""
        txtInformacionLaboral.Text = ""
        txtReferencias.Text = ""
        ddlProvincia.SelectedIndex = 0
        CargarDistritos(0)
    End Sub

    Private Function Entero(valor As String) As Integer
        Dim resultado As Integer
        If Integer.TryParse(valor, resultado) Then
            Return resultado
        End If
        Return 0
    End Function

    ' Muestra un error de validacion de origen servidor en el alerta de la pagina.
    Private Sub MostrarErrorCliente(mensaje As String)
        alertaCliente.Attributes("class") = "alerta alerta-dorado visible"
        alertaCliente.InnerHtml = Server.HtmlEncode(mensaje)
    End Sub

    ' Muestra los cuatro componentes del nombre en una sola columna.
    Protected Function NombreCompletoCliente(nombre As Object, segundoNombre As Object, apellidos As Object, segundoApellido As Object) As String
        Dim partes As String() = {
            If(nombre Is Nothing OrElse nombre Is DBNull.Value, "", nombre.ToString()),
            If(segundoNombre Is Nothing OrElse segundoNombre Is DBNull.Value, "", segundoNombre.ToString()),
            If(apellidos Is Nothing OrElse apellidos Is DBNull.Value, "", apellidos.ToString()),
            If(segundoApellido Is Nothing OrElse segundoApellido Is DBNull.Value, "", segundoApellido.ToString())
        }
        Dim resultado As String = String.Join(" ", partes).Trim()
        While resultado.Contains("  ")
            resultado = resultado.Replace("  ", " ")
        End While
        Return resultado
    End Function

End Class
