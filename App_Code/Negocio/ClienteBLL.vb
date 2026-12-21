Imports System.Collections.Generic
Imports System.Text.RegularExpressions

Public Class ClienteBLL
    Private Const MaxNombre As Integer = 30
    Private Const MaxEmail As Integer = 120
    Private Const MaxDireccion As Integer = 200
    Private Const MaxInformacionLaboral As Integer = 200
    Private Const MaxReferencias As Integer = 300

    ' Fecha maxima de nacimiento aceptada: 31/12/2007.
    ' Edad minima exigida para poder solicitar un prestamo.
    Public Shared ReadOnly FechaNacimientoMaxima As Date = New Date(2007, 12, 31)
    Private Shared ReadOnly FechaNacimientoMinima As Date = New Date(1900, 1, 1)

    Private Shared ReadOnly TiposPersonaValidos As String() = {"NATURAL", "JURIDICA"}
    Private Shared ReadOnly SexosValidos As String() = {"M", "F", "NO_INDICA"}
    Private Shared ReadOnly EstadosCivilesValidos As String() = {"SOLTERO", "CASADO", "UNIDO", "DIVORCIADO", "VIUDO", "NO_INDICA"}

    ' Cedula panamena estricta: digitos y guiones con el formato 00-0000-00000.
    Private Shared ReadOnly PatronCedulaFormato As New Regex(
        "^\d{1,2}-\d{1,4}-\d{1,5}$",
        RegexOptions.Compiled)

    Private Shared ReadOnly PatronEmail As New Regex(
        "^[^@\s]+@[^@\s]+\.[^@\s]{2,}$",
        RegexOptions.Compiled)

    ' Telefono panameno estricto: 8 digitos separados en dos grupos de 4.
    Private Shared ReadOnly PatronTelefono As New Regex(
        "^\d{4}-\d{4}$",
        RegexOptions.Compiled)

    Public Shared Function CedulaValida(cedula As String) As Boolean
        If String.IsNullOrWhiteSpace(cedula) Then
            Return False
        End If
        Return PatronCedulaFormato.IsMatch(cedula.Trim())
    End Function

    Public Shared Function Validar(cliente As Cliente) As List(Of String)
        Dim errores As New List(Of String)()
        cliente.TipoPersona = NormalizarOpcion(cliente.TipoPersona, "NATURAL")
        cliente.Sexo = NormalizarOpcion(cliente.Sexo, "NO_INDICA")
        cliente.EstadoCivil = NormalizarOpcion(cliente.EstadoCivil, "NO_INDICA")

        If Array.IndexOf(TiposPersonaValidos, cliente.TipoPersona) < 0 Then
            errores.Add("El tipo de persona seleccionado no es valido.")
        End If

        If Array.IndexOf(SexosValidos, cliente.Sexo) < 0 Then
            errores.Add("El sexo seleccionado no es valido.")
        End If

        If Array.IndexOf(EstadosCivilesValidos, cliente.EstadoCivil) < 0 Then
            errores.Add("El estado civil seleccionado no es valido.")
        End If

        ValidarNombreCampo(cliente.Nombre, "El primer nombre", True, errores)
        ValidarNombreCampo(cliente.SegundoNombre, "El segundo nombre", False, errores)
        ValidarNombreCampo(cliente.Apellidos, "El primer apellido", True, errores)
        ValidarNombreCampo(cliente.SegundoApellido, "El segundo apellido", False, errores)

        If Not CedulaValida(cliente.Cedula) Then
            errores.Add("La cedula debe tener el formato 00-0000-00000 (solo numeros y guiones).")
        ElseIf ClienteDAO.ExisteCedula(cliente.Cedula.Trim(), cliente.Id) Then
            errores.Add("Ya existe un cliente registrado con esa cedula.")
        End If

        If Not String.IsNullOrWhiteSpace(cliente.Email) Then
            If cliente.Email.Trim().Length > MaxEmail Then
                errores.Add("El correo electronico no puede superar " & MaxEmail & " caracteres.")
            ElseIf Not PatronEmail.IsMatch(cliente.Email.Trim()) Then
                errores.Add("El correo electronico no es valido.")
            End If
        End If

        If Not String.IsNullOrWhiteSpace(cliente.Telefono) Then
            If Not PatronTelefono.IsMatch(cliente.Telefono.Trim()) Then
                errores.Add("El telefono debe tener el formato 0000-0000.")
            End If
        End If

        If Not cliente.FechaNacimiento.HasValue Then
            errores.Add("La fecha de nacimiento es obligatoria.")
        Else
            Dim fechaNacimiento As Date = cliente.FechaNacimiento.Value.Date
            If fechaNacimiento > FechaNacimientoMaxima Then
                errores.Add("La fecha de nacimiento debe ser del " & FechaNacimientoMaxima.ToString("dd/MM/yyyy") &
                            " o anterior (edad minima para pedir un prestamo).")
            ElseIf fechaNacimiento < FechaNacimientoMinima Then
                errores.Add("La fecha de nacimiento no puede ser anterior al " & FechaNacimientoMinima.ToString("dd/MM/yyyy") & ".")
            End If
        End If

        If Not String.IsNullOrWhiteSpace(cliente.Direccion) AndAlso cliente.Direccion.Trim().Length > MaxDireccion Then
            errores.Add("La direccion no puede superar " & MaxDireccion & " caracteres.")
        End If

        If Not String.IsNullOrWhiteSpace(cliente.InformacionLaboral) AndAlso cliente.InformacionLaboral.Trim().Length > MaxInformacionLaboral Then
            errores.Add("La informacion laboral no puede superar " & MaxInformacionLaboral & " caracteres.")
        End If

        If Not String.IsNullOrWhiteSpace(cliente.Referencias) AndAlso cliente.Referencias.Trim().Length > MaxReferencias Then
            errores.Add("Las referencias no pueden superar " & MaxReferencias & " caracteres.")
        End If

        If cliente.Ingresos.HasValue AndAlso (cliente.Ingresos.Value < 0D OrElse cliente.Ingresos.Value > 999999999.99D) Then
            errores.Add("Los ingresos deben estar entre 0.00 y 999,999,999.99.")
        End If

        If cliente.ProvinciaId <= 0 OrElse cliente.DistritoId <= 0 OrElse cliente.CorregimientoId <= 0 Then
            errores.Add("Debe seleccionar provincia, distrito y corregimiento.")
        Else
            If Not UbicacionDAO.DistritoPerteneceAProvincia(cliente.DistritoId, cliente.ProvinciaId) Then
                errores.Add("El distrito seleccionado no pertenece a la provincia.")
            End If
            If Not UbicacionDAO.CorregimientoPerteneceADistrito(cliente.CorregimientoId, cliente.DistritoId) Then
                errores.Add("El corregimiento seleccionado no pertenece al distrito.")
            End If
        End If

        Return errores
    End Function

    ' Registra un cliente nuevo en estado ACTIVO y registra la auditoria.
    Public Shared Function Registrar(cliente As Cliente, ByRef mensaje As String, Optional usuario As Usuario = Nothing) As Boolean
        Try
            Dim errores As List(Of String) = Validar(cliente)
            If errores.Count > 0 Then
                mensaje = String.Join(" ", errores)
                Return False
            End If

            NormalizarCampos(cliente)
            cliente.Estado = "ACTIVO"

            cliente.Id = ClienteDAO.Insertar(cliente)
            mensaje = "Cliente registrado exitosamente."
            If usuario IsNot Nothing Then
                AuditoriaDAO.Registrar(usuario.Id, "CLIENTES", cliente.Id, "REGISTRAR", cliente.Cedula)
            End If
            Return True
        Catch ex As Exception
            mensaje = "No se pudo registrar el cliente: " & ex.Message
            Return False
        End Try
    End Function

    ' Modifica los datos de un cliente existente (requisito 3).
    Public Shared Function Modificar(cliente As Cliente, usuario As Usuario, ByRef mensaje As String) As Boolean
        Try
            If cliente.Id <= 0 Then
                mensaje = "Debe seleccionar un cliente para modificar."
                Return False
            End If
            Dim errores As List(Of String) = Validar(cliente)
            If errores.Count > 0 Then
                mensaje = String.Join(" ", errores)
                Return False
            End If

            NormalizarCampos(cliente)
            ClienteDAO.Actualizar(cliente)
            mensaje = "Cliente actualizado exitosamente."
            If usuario IsNot Nothing Then
                AuditoriaDAO.Registrar(usuario.Id, "CLIENTES", cliente.Id, "MODIFICAR", cliente.Cedula)
            End If
            Return True
        Catch ex As Exception
            mensaje = "No se pudo modificar el cliente: " & ex.Message
            Return False
        End Try
    End Function

    ' Activa o desactiva un cliente (requisito: desactivar clientes).
    Public Shared Function CambiarEstado(id As Integer, estado As String, usuario As Usuario, ByRef mensaje As String) As Boolean
        Try
            ClienteDAO.CambiarEstado(id, estado)
            mensaje = "Cliente " & If(estado = "ACTIVO", "activado", "desactivado") & " correctamente."
            If usuario IsNot Nothing Then
                AuditoriaDAO.Registrar(usuario.Id, "CLIENTES", id, "ESTADO", estado)
            End If
            Return True
        Catch ex As Exception
            mensaje = "No se pudo cambiar el estado del cliente: " & ex.Message
            Return False
        End Try
    End Function

    ' Consulta un cliente por identificador para editar.
    Public Shared Function ObtenerPorId(id As Integer) As System.Data.DataTable
        Return ClienteDAO.ObtenerPorId(id)
    End Function

    Private Shared Sub NormalizarCampos(cliente As Cliente)
        cliente.Cedula = cliente.Cedula.Trim().ToUpperInvariant()
        cliente.Nombre = cliente.Nombre.Trim()
        cliente.SegundoNombre = If(cliente.SegundoNombre, "").Trim()
        cliente.Apellidos = cliente.Apellidos.Trim()
        cliente.SegundoApellido = If(cliente.SegundoApellido, "").Trim()
        cliente.Email = If(cliente.Email, "").Trim()
        cliente.Telefono = If(cliente.Telefono, "").Trim()
        cliente.Direccion = If(cliente.Direccion, "").Trim()
        cliente.InformacionLaboral = If(cliente.InformacionLaboral, "").Trim()
        cliente.Referencias = If(cliente.Referencias, "").Trim()
    End Sub

    Public Shared Function Listar() As System.Data.DataTable
        Return ClienteDAO.Listar()
    End Function

    ' Clientes activos para listados de seleccion (solicitudes, reportes).
    Public Shared Function ListarActivos() As System.Data.DataTable
        Return ClienteDAO.ListarActivos()
    End Function

    Private Shared Function NormalizarOpcion(valor As String, predeterminado As String) As String
        If String.IsNullOrWhiteSpace(valor) Then
            Return predeterminado
        End If
        Return valor.Trim().ToUpperInvariant()
    End Function

    ' Valida un campo de nombre o apellido aplicando la misma regla de
    ' caracteres y longitud que el resto de los nombres del sistema.
    Private Shared Sub ValidarNombreCampo(valor As String, etiqueta As String, obligatorio As Boolean, errores As List(Of String))
        Dim texto As String = If(valor, "").Trim()
        If texto = "" Then
            If obligatorio Then
                errores.Add(etiqueta & " es obligatorio (entre 2 y " & MaxNombre & " caracteres).")
            End If
            Return
        End If

        If texto.Length < 2 OrElse texto.Length > MaxNombre Then
            errores.Add(etiqueta & " debe tener entre 2 y " & MaxNombre & " caracteres.")
        ElseIf Not ValidacionBLL.SoloLetrasValidas(texto) Then
            errores.Add(etiqueta & " solo puede contener letras, espacios, guiones o apostrofes.")
        End If
    End Sub

End Class
