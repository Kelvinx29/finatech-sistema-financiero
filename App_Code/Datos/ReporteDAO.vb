Imports System.Data
Imports MySql.Data.MySqlClient

Public Class ReporteDAO

    Public Shared Function PrestamosPorEstado(estado As String) As DataTable
        Dim sql As String =
            "SELECT pr.numero_prestamo, CONCAT_WS(' ', cl.nombre, cl.segundo_nombre, cl.apellidos, cl.segundo_apellido) AS cliente, " &
            "pf.nombre AS producto, pr.metodo_calculo, pr.monto_solicitado, pr.monto_aprobado, pr.tipo_tasa, " &
            "pr.fecha_solicitud, pr.fecha_aprobacion, pr.fecha_desembolso, pr.comision, pr.gastos_asociados, " &
            "pr.monto, pr.saldo_pendiente, pr.estado " &
            "FROM prestamos pr " &
            "INNER JOIN clientes cl ON cl.id = pr.cliente_id " &
            "INNER JOIN productos_financieros pf ON pf.id = pr.producto_financiero_id "

        Dim comando As New MySqlCommand()
        If Not String.IsNullOrWhiteSpace(estado) Then
            sql &= "WHERE pr.estado = @estado "
            comando.Parameters.AddWithValue("@estado", estado.Trim().ToUpperInvariant())
        End If

        sql &= "ORDER BY pr.fecha_creacion DESC"
        comando.CommandText = sql
        Return ConexionBD.TraerTabla(comando)
    End Function

    Public Shared Function PagosPorPeriodo(fechaInicio As Date, fechaFin As Date) As DataTable
        Dim sql As String =
            "SELECT p.fecha_pago, pr.numero_prestamo, CONCAT_WS(' ', cl.nombre, cl.segundo_nombre, cl.apellidos, cl.segundo_apellido) AS cliente, " &
            "p.numero_cuota, p.monto, p.capital, p.interes, p.mora, p.otros_cargos, p.saldo_posterior, u.nombre_completo AS usuario " &
            "FROM pagos p " &
            "INNER JOIN prestamos pr ON pr.id = p.prestamo_id " &
            "INNER JOIN clientes cl ON cl.id = pr.cliente_id " &
            "INNER JOIN usuarios u ON u.id = p.usuario_id " &
            "WHERE p.fecha_pago >= @inicio AND p.fecha_pago < @fin " &
            "ORDER BY p.fecha_pago DESC"
        Dim comando As New MySqlCommand(sql)
        comando.Parameters.AddWithValue("@inicio", fechaInicio.Date)
        comando.Parameters.AddWithValue("@fin", fechaFin.Date.AddDays(1))
        Return ConexionBD.TraerTabla(comando)
    End Function

    Public Shared Function EstadoCuentaCliente(cedula As String) As DataTable
        Dim sql As String =
            "SELECT cl.cedula, CONCAT_WS(' ', cl.nombre, cl.segundo_nombre, cl.apellidos, cl.segundo_apellido) AS cliente, pr.numero_prestamo, " &
            "pf.nombre AS producto, pr.fecha_solicitud, pr.fecha_aprobacion, pr.fecha_desembolso, " &
            "pr.monto_solicitado, pr.monto_aprobado, pr.tipo_tasa, pr.comision, pr.gastos_asociados, " &
            "pr.fecha_inicio, pr.total_pagar, pr.saldo_pendiente, pr.estado " &
            "FROM clientes cl " &
            "INNER JOIN prestamos pr ON pr.cliente_id = cl.id " &
            "INNER JOIN productos_financieros pf ON pf.id = pr.producto_financiero_id " &
            "WHERE cl.cedula = @cedula " &
            "ORDER BY pr.fecha_inicio DESC"
        Dim comando As New MySqlCommand(sql)
        comando.Parameters.AddWithValue("@cedula", cedula.Trim().ToUpperInvariant())
        Return ConexionBD.TraerTabla(comando)
    End Function

    Public Shared Function ComparativoPorMetodo() As DataTable
        Dim sql As String =
            "SELECT metodo_calculo, COUNT(*) AS cantidad, COALESCE(SUM(monto), 0) AS monto_total, " &
            "COALESCE(SUM(saldo_pendiente), 0) AS saldo_total " &
            "FROM prestamos GROUP BY metodo_calculo ORDER BY metodo_calculo"
        Return ConexionBD.TraerTabla(New MySqlCommand(sql))
    End Function

    ' Resumen de cartera: agrupa los prestamos por producto y estado con
    ' cantidad, monto de origen y saldo pendiente (reporte 9 del enunciado).
    Public Shared Function ResumenCartera() As DataTable
        Dim sql As String =
            "SELECT pf.nombre AS producto, pr.estado, COUNT(*) AS cantidad, " &
            "COALESCE(SUM(pr.monto), 0) AS monto_origen, " &
            "COALESCE(SUM(pr.total_pagar), 0) AS total_pagar, " &
            "COALESCE(SUM(pr.saldo_pendiente), 0) AS saldo_pendiente " &
            "FROM prestamos pr " &
            "INNER JOIN productos_financieros pf ON pf.id = pr.producto_financiero_id " &
            "GROUP BY pf.nombre, pr.estado " &
            "ORDER BY pf.nombre, pr.estado"
        Return ConexionBD.TraerTabla(New MySqlCommand(sql))
    End Function

    ' Cuotas vencidas: cuotas no pagadas cuya fecha ya paso, con los datos
    ' del prestamo y el cliente (identificacion de cuotas vencidas, requisito 3).
    Public Shared Function CuotasVencidas() As DataTable
        Dim sql As String =
            "SELECT c.numero_cuota, c.fecha_vencimiento, pr.numero_prestamo, " &
            "CONCAT_WS(' ', cl.nombre, cl.segundo_nombre, cl.apellidos, cl.segundo_apellido) AS cliente, " &
            "c.monto_cuota, c.interes, c.capital, c.saldo_programado, c.estado " &
            "FROM cuotas c " &
            "INNER JOIN prestamos pr ON pr.id = c.prestamo_id " &
            "INNER JOIN clientes cl ON cl.id = pr.cliente_id " &
            "WHERE c.estado <> 'PAGADA' AND c.fecha_vencimiento < CURDATE() " &
            "ORDER BY c.fecha_vencimiento"
        Return ConexionBD.TraerTabla(New MySqlCommand(sql))
    End Function

    ' Historial de prestamos de un cliente por cedula.
    Public Shared Function HistorialCliente(cedula As String) As DataTable
        Dim sql As String =
            "SELECT pr.numero_prestamo, pf.nombre AS producto, pr.fecha_solicitud, pr.fecha_aprobacion, pr.fecha_desembolso, " &
            "pr.monto_solicitado, pr.monto_aprobado, pr.tipo_tasa, pr.monto, " &
            "pr.total_pagar, pr.saldo_pendiente, pr.metodo_calculo, pr.estado " &
            "FROM prestamos pr " &
            "INNER JOIN clientes cl ON cl.id = pr.cliente_id " &
            "INNER JOIN productos_financieros pf ON pf.id = pr.producto_financiero_id " &
            "WHERE cl.cedula = @cedula ORDER BY pr.fecha_inicio DESC"
        Dim comando As New MySqlCommand(sql)
        comando.Parameters.AddWithValue("@cedula", cedula.Trim().ToUpperInvariant())
        Return ConexionBD.TraerTabla(comando)
    End Function

    ' Listado general de clientes con sus datos de contacto y ubicacion
    ' (reporte 1 del enunciado).
    Public Shared Function ListadoClientes() As DataTable
        Dim sql As String =
            "SELECT c.cedula, CONCAT_WS(' ', c.nombre, c.segundo_nombre, c.apellidos, c.segundo_apellido) AS cliente, " &
            "c.tipo_persona, c.sexo, c.estado_civil, c.telefono, c.email, " &
            "p.nombre AS provincia, d.nombre AS distrito, co.nombre AS corregimiento, " &
            "c.direccion, c.informacion_laboral, c.ingresos, c.estado, c.fecha_registro " &
            "FROM clientes c " &
            "INNER JOIN provincias p ON p.id = c.provincia_id " &
            "INNER JOIN distritos d ON d.id = c.distrito_id " &
            "INNER JOIN corregimientos co ON co.id = c.corregimiento_id " &
            "ORDER BY c.apellidos, c.segundo_apellido, c.nombre, c.segundo_nombre"
        Return ConexionBD.TraerTabla(New MySqlCommand(sql))
    End Function

    ' Tabla de amortizacion individual de un prestamo por su numero
    ' (reporte 8 del enunciado).
    Public Shared Function AmortizacionPorNumero(numeroPrestamo As String) As DataTable
        Dim sql As String =
            "SELECT pr.numero_prestamo, " &
            "CONCAT_WS(' ', cl.nombre, cl.segundo_nombre, cl.apellidos, cl.segundo_apellido) AS cliente, " &
            "pr.monto_aprobado, pr.tasa_interes, pr.tipo_tasa, pr.metodo_calculo, pr.plazo, pr.periodicidad, " &
            "c.numero_cuota, c.fecha_vencimiento, c.monto_cuota, c.interes, c.capital, c.saldo_programado, c.estado " &
            "FROM cuotas c " &
            "INNER JOIN prestamos pr ON pr.id = c.prestamo_id " &
            "INNER JOIN clientes cl ON cl.id = pr.cliente_id " &
            "WHERE pr.numero_prestamo = @numero " &
            "ORDER BY c.numero_cuota"
        Dim comando As New MySqlCommand(sql)
        comando.Parameters.AddWithValue("@numero", numeroPrestamo.Trim().ToUpperInvariant())
        Return ConexionBD.TraerTabla(comando)
    End Function

End Class
