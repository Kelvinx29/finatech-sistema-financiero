Imports System.Collections.Generic
Imports System.Data

' Logica de negocio de los productos financieros (seccion 3: administrar
' productos financieros; seccion 11: configuracion del rol administrador).
Public Class ProductoBLL

    ' Valida los datos de un producto financiero.
    Public Shared Function Validar(producto As ProductoFinanciero) As List(Of String)
        Dim errores As New List(Of String)()

        producto.Nombre = If(producto.Nombre, "").Trim()
        producto.Descripcion = If(producto.Descripcion, "").Trim()
        producto.MetodoCalculo = If(producto.MetodoCalculo, "").Trim()
        If producto.MetodoCalculo = "" Then
            producto.MetodoCalculo = MetodoCalculoPrestamo.MetodoPorDefecto()
        End If

        If producto.Nombre.Length < 3 OrElse producto.Nombre.Length > 80 Then
            errores.Add("El nombre del producto debe tener entre 3 y 80 caracteres.")
        ElseIf Not ValidacionBLL.SoloLetrasValidas(producto.Nombre) Then
            errores.Add("El nombre del producto solo puede contener letras, espacios, guiones o apostrofes.")
        ElseIf ProductoDAO.ExisteNombre(producto.Nombre, producto.Id) Then
            errores.Add("Ya existe un producto con ese nombre.")
        End If

        If Not String.IsNullOrEmpty(producto.Descripcion) AndAlso producto.Descripcion.Length > 250 Then
            errores.Add("La descripcion no puede superar 250 caracteres.")
        End If

        If producto.MontoMinimo < 0D OrElse producto.MontoMinimo > 999999999.99D Then
            errores.Add("El monto minimo no es valido.")
        End If
        If producto.MontoMaximo <= 0D OrElse producto.MontoMaximo > 999999999.99D Then
            errores.Add("El monto maximo debe ser mayor que cero.")
        End If
        If producto.MontoMaximo < producto.MontoMinimo Then
            errores.Add("El monto maximo no puede ser menor que el minimo.")
        End If

        If producto.TasaBase <= 0D OrElse producto.TasaBase > 100D Then
            errores.Add("La tasa base debe estar entre 0.01 y 100.")
        End If

        If producto.ComisionFija < 0D OrElse producto.ComisionFija > 999999999.99D Then
            errores.Add("La comision fija historica no es valida.")
        End If
        If producto.ComisionPorcentaje < 0D OrElse producto.ComisionPorcentaje > 100D Then
            errores.Add("El porcentaje de comision debe estar entre 0 y 100.")
        End If
        If producto.GastosFijos < 0D OrElse producto.GastosFijos > 999999999.99D Then
            errores.Add("Los gastos fijos no son validos.")
        End If
        Dim comisionMaxima As Decimal = Math.Round(producto.MontoMaximo * producto.ComisionPorcentaje / 100D, 2, MidpointRounding.AwayFromZero)
        If producto.MontoMaximo > 0D AndAlso (comisionMaxima + producto.GastosFijos) >= producto.MontoMaximo Then
            errores.Add("La comision porcentual y los gastos fijos deben ser menores que el monto maximo del producto.")
        End If

        If Not MetodoCalculoPrestamo.EsMetodoValido(producto.MetodoCalculo) Then
            errores.Add("El metodo de calculo del producto no es valido.")
        ElseIf Not MetodoCalculoPrestamo.EsAptoParaContrato(producto.MetodoCalculo, producto.PlazoMaximo) Then
            errores.Add(MetodoCalculoPrestamo.MotivoNoAptoParaContrato(producto.MetodoCalculo, producto.PlazoMaximo))
        End If

        If producto.PlazoMinimo < 1 Then
            errores.Add("El plazo minimo debe ser al menos 1 mes.")
        End If
        If producto.PlazoMaximo > MetodoCalculoPrestamo.MaximoMesesPlazo Then
            errores.Add("El plazo maximo no puede superar " & MetodoCalculoPrestamo.MaximoMesesPlazo & " meses.")
        End If
        If producto.PlazoMaximo < producto.PlazoMinimo Then
            errores.Add("El plazo maximo no puede ser menor que el minimo.")
        End If

        If producto.Estado <> "ACTIVO" AndAlso producto.Estado <> "INACTIVO" Then
            producto.Estado = "ACTIVO"
        End If

        Return errores
    End Function

    ' Crea un producto financiero nuevo.
    Public Shared Function Crear(producto As ProductoFinanciero, usuario As Usuario, ByRef mensaje As String) As Boolean
        Try
            Dim errores As List(Of String) = Validar(producto)
            If errores.Count > 0 Then
                mensaje = String.Join(" ", errores)
                Return False
            End If
            producto.Id = ProductoDAO.Insertar(producto)
            mensaje = "Producto financiero creado exitosamente."
            AuditoriaDAO.Registrar(usuario.Id, "PRODUCTOS", producto.Id, "CREAR", producto.Nombre)
            Return True
        Catch ex As Exception
            mensaje = "No se pudo crear el producto: " & ex.Message
            Return False
        End Try
    End Function

    ' Actualiza un producto financiero existente.
    Public Shared Function Modificar(producto As ProductoFinanciero, usuario As Usuario, ByRef mensaje As String) As Boolean
        Try
            If producto.Id <= 0 Then
                mensaje = "Debe seleccionar un producto para modificar."
                Return False
            End If
            Dim errores As List(Of String) = Validar(producto)
            If errores.Count > 0 Then
                mensaje = String.Join(" ", errores)
                Return False
            End If
            ProductoDAO.Actualizar(producto)
            mensaje = "Producto financiero actualizado exitosamente."
            AuditoriaDAO.Registrar(usuario.Id, "PRODUCTOS", producto.Id, "MODIFICAR", producto.Nombre)
            Return True
        Catch ex As Exception
            mensaje = "No se pudo modificar el producto: " & ex.Message
            Return False
        End Try
    End Function

    ' Activa o desactiva un producto financiero.
    Public Shared Function CambiarEstado(id As Integer, estado As String, usuario As Usuario, ByRef mensaje As String) As Boolean
        Try
            ProductoDAO.CambiarEstado(id, estado)
            mensaje = "Producto " & If(estado = "ACTIVO", "activado", "desactivado") & " correctamente."
            AuditoriaDAO.Registrar(usuario.Id, "PRODUCTOS", id, "ESTADO", estado)
            Return True
        Catch ex As Exception
            mensaje = "No se pudo cambiar el estado del producto: " & ex.Message
            Return False
        End Try
    End Function

    Public Shared Function Listar() As DataTable
        Return ProductoDAO.Listar()
    End Function

    Public Shared Function ListarActivos() As DataTable
        Return ProductoDAO.ListarActivos()
    End Function

    Public Shared Function ObtenerPorId(id As Integer) As DataTable
        Return ProductoDAO.ObtenerPorId(id)
    End Function

End Class
