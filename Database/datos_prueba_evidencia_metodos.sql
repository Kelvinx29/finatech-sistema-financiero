INSERT IGNORE INTO clientes (id, tipo_persona, cedula, nombre, segundo_nombre, apellidos, segundo_apellido, sexo, estado_civil, email, telefono, fecha_nacimiento, provincia_id, distrito_id, corregimiento_id, direccion, informacion_laboral, ingresos, referencias, estado, fecha_registro) VALUES
    (9101, 'NATURAL', 'EVM-9101', 'Evidencia', NULL, 'Frances', NULL, 'M', 'SOLTERO', 'evidencia9101@local.test', '6000-9101', '1990-01-01', 8, 51, 439, 'Direccion de prueba 9101', 'Datos de evidencia', 1000.00, 'Dataset fijo de evidencia de calculo', 'ACTIVO', '2026-01-10 09:00:00'),
    (9102, 'NATURAL', 'EVM-9102', 'Evidencia', NULL, 'Aleman', NULL, 'F', 'SOLTERO', 'evidencia9102@local.test', '6000-9102', '1990-01-02', 8, 51, 439, 'Direccion de prueba 9102', 'Datos de evidencia', 1000.00, 'Dataset fijo de evidencia de calculo', 'ACTIVO', '2026-01-10 09:01:00'),
    (9103, 'NATURAL', 'EVM-9103', 'Evidencia', NULL, 'Americano', NULL, 'M', 'SOLTERO', 'evidencia9103@local.test', '6000-9103', '1990-01-03', 8, 51, 439, 'Direccion de prueba 9103', 'Datos de evidencia', 1000.00, 'Dataset fijo de evidencia de calculo', 'ACTIVO', '2026-01-10 09:02:00'),
    (9104, 'NATURAL', 'EVM-9104', 'Evidencia', NULL, 'Simple', NULL, 'F', 'SOLTERO', 'evidencia9104@local.test', '6000-9104', '1990-01-04', 8, 51, 439, 'Direccion de prueba 9104', 'Datos de evidencia', 1000.00, 'Dataset fijo de evidencia de calculo', 'ACTIVO', '2026-01-10 09:03:00'),
    (9105, 'NATURAL', 'EVM-9105', 'Evidencia', NULL, 'Compuesto', NULL, 'M', 'SOLTERO', 'evidencia9105@local.test', '6000-9105', '1990-01-05', 8, 51, 439, 'Direccion de prueba 9105', 'Datos de evidencia', 1000.00, 'Dataset fijo de evidencia de calculo', 'ACTIVO', '2026-01-10 09:04:00');

INSERT IGNORE INTO productos_financieros (id, nombre, descripcion, monto_minimo, monto_maximo, tasa_base, plazo_minimo, plazo_maximo, comision_fija, comision_porcentaje, gastos_fijos, metodo_calculo, estado) VALUES
    (9101, 'Evidencia Frances', 'Producto de prueba para MetodoFrances.', 10000.00, 10000.00, 12.00, 12, 12, 0.00, 0.00, 0.00, 'MetodoFrances', 'ACTIVO'),
    (9102, 'Evidencia Aleman', 'Producto de prueba para MetodoAleman.', 10000.00, 10000.00, 12.00, 12, 12, 0.00, 0.00, 0.00, 'MetodoAleman', 'ACTIVO'),
    (9103, 'Evidencia Americano', 'Producto de prueba para MetodoAmericano.', 10000.00, 10000.00, 12.00, 12, 12, 0.00, 0.00, 0.00, 'MetodoAmericano', 'ACTIVO'),
    (9104, 'Evidencia Simple', 'Producto de prueba para InteresSimple.', 10000.00, 10000.00, 12.00, 12, 12, 0.00, 0.00, 0.00, 'InteresSimple', 'ACTIVO'),
    (9105, 'Evidencia Compuesto', 'Producto de prueba para InteresCompuesto.', 10000.00, 10000.00, 12.00, 12, 12, 0.00, 0.00, 0.00, 'InteresCompuesto', 'ACTIVO');

INSERT IGNORE INTO solicitudes_prestamo (id, cliente_id, producto_financiero_id, usuario_id, monto_solicitado, monto_aprobado, plazo, tasa_interes, tipo_tasa, comision, gastos_asociados, periodicidad, metodo_calculo, tasa_efectiva, costo_total, estado, fecha_solicitud, fecha_decision, observacion) VALUES
    (9101, 9101, 9101, 2, 10000.00, 10000.00, 12, 12.00, 'FIJA', 0.00, 0.00, 'MENSUAL', 'MetodoFrances', 12.6826, 661.86, 'APROBADO', '2026-01-10 10:00:00', '2026-01-12 15:00:00', 'Dataset fijo de evidencia: P=10000, t=12%, plazo=12, mensual, comision=0, gastos=0.'),
    (9102, 9102, 9102, 2, 10000.00, 10000.00, 12, 12.00, 'FIJA', 0.00, 0.00, 'MENSUAL', 'MetodoAleman', 12.6825, 650.00, 'APROBADO', '2026-01-10 10:01:00', '2026-01-12 15:01:00', 'Dataset fijo de evidencia: P=10000, t=12%, plazo=12, mensual, comision=0, gastos=0.'),
    (9103, 9103, 9103, 2, 10000.00, 10000.00, 12, 12.00, 'FIJA', 0.00, 0.00, 'MENSUAL', 'MetodoAmericano', 12.6825, 1200.00, 'APROBADO', '2026-01-10 10:02:00', '2026-01-12 15:02:00', 'Dataset fijo de evidencia: P=10000, t=12%, plazo=12, mensual, comision=0, gastos=0.'),
    (9104, 9104, 9104, 2, 10000.00, 10000.00, 12, 12.00, 'FIJA', 0.00, 0.00, 'MENSUAL', 'InteresSimple', 23.6983, 1200.00, 'APROBADO', '2026-01-10 10:03:00', '2026-01-12 15:03:00', 'Dataset fijo de evidencia: P=10000, t=12%, plazo=12, mensual, comision=0, gastos=0.'),
    (9105, 9105, 9105, 2, 10000.00, 10000.00, 12, 12.00, 'FIJA', 0.00, 0.00, 'MENSUAL', 'InteresCompuesto', 11.9998, 627.44, 'APROBADO', '2026-01-10 10:04:00', '2026-01-12 15:04:00', 'Dataset fijo de evidencia: P=10000, t=12%, plazo=12, mensual, comision=0, gastos=0. Solo simulacion.');

INSERT IGNORE INTO prestamos (id, numero_prestamo, cliente_id, producto_financiero_id, solicitud_id, usuario_id, fecha_solicitud, fecha_aprobacion, fecha_desembolso, monto_solicitado, monto_aprobado, monto, tasa_interes, tipo_tasa, plazo, periodicidad, metodo_calculo, fecha_inicio, fecha_primer_pago, cantidad_cuotas, comision, gastos_asociados, monto_neto, tasa_efectiva, costo_total, total_pagar, saldo_pendiente, saldo_capital, estado, fecha_cancelacion, fecha_creacion) VALUES
    (9101, 'EVM-FRANCES-01', 9101, 9101, 9101, 2, '2026-01-10', '2026-01-12', '2026-01-15', 10000.00, 10000.00, 10000.00, 12.00, 'FIJA', 12, 'MENSUAL', 'MetodoFrances', '2026-01-15', '2026-02-15', 12, 0.00, 0.00, 10000.00, 12.6826, 661.86, 10661.86, 10661.86, 10000.00, 'VIGENTE', NULL, '2026-01-15 09:00:00'),
    (9102, 'EVM-ALEMAN-01', 9102, 9102, 9102, 2, '2026-01-10', '2026-01-12', '2026-01-15', 10000.00, 10000.00, 10000.00, 12.00, 'FIJA', 12, 'MENSUAL', 'MetodoAleman', '2026-01-15', '2026-02-15', 12, 0.00, 0.00, 10000.00, 12.6825, 650.00, 10650.00, 10650.00, 10000.00, 'VIGENTE', NULL, '2026-01-15 09:01:00'),
    (9103, 'EVM-AMERICANO-01', 9103, 9103, 9103, 2, '2026-01-10', '2026-01-12', '2026-01-15', 10000.00, 10000.00, 10000.00, 12.00, 'FIJA', 12, 'MENSUAL', 'MetodoAmericano', '2026-01-15', '2026-02-15', 12, 0.00, 0.00, 10000.00, 12.6825, 1200.00, 11200.00, 11200.00, 10000.00, 'VIGENTE', NULL, '2026-01-15 09:02:00'),
    (9104, 'EVM-SIMPLE-01', 9104, 9104, 9104, 2, '2026-01-10', '2026-01-12', '2026-01-15', 10000.00, 10000.00, 10000.00, 12.00, 'FIJA', 12, 'MENSUAL', 'InteresSimple', '2026-01-15', '2026-02-15', 12, 0.00, 0.00, 10000.00, 23.6983, 1200.00, 11200.00, 11200.00, 10000.00, 'VIGENTE', NULL, '2026-01-15 09:03:00'),
    (9105, 'EVM-COMPUESTO-01', 9105, 9105, 9105, 2, '2026-01-10', '2026-01-12', '2026-01-15', 10000.00, 10000.00, 10000.00, 12.00, 'FIJA', 12, 'MENSUAL', 'InteresCompuesto', '2026-01-15', '2026-02-15', 12, 0.00, 0.00, 10000.00, 11.9998, 627.44, 10627.44, 10627.44, 10000.00, 'VIGENTE', NULL, '2026-01-15 09:04:00');

INSERT IGNORE INTO cuotas (prestamo_id, numero_cuota, fecha_vencimiento, monto_cuota, interes, capital, saldo_programado, estado) VALUES
    (9101, 1, '2026-02-15', 888.49, 100.00, 788.49, 9211.51, 'PENDIENTE'),
    (9101, 2, '2026-03-15', 888.49, 92.12, 796.37, 8415.14, 'PENDIENTE'),
    (9101, 3, '2026-04-15', 888.49, 84.15, 804.34, 7610.80, 'PENDIENTE'),
    (9101, 4, '2026-05-15', 888.49, 76.11, 812.38, 6798.42, 'PENDIENTE'),
    (9101, 5, '2026-06-15', 888.49, 67.98, 820.51, 5977.91, 'PENDIENTE'),
    (9101, 6, '2026-07-15', 888.49, 59.78, 828.71, 5149.20, 'PENDIENTE'),
    (9101, 7, '2026-08-15', 888.49, 51.49, 837.00, 4312.20, 'PENDIENTE'),
    (9101, 8, '2026-09-15', 888.49, 43.12, 845.37, 3466.83, 'PENDIENTE'),
    (9101, 9, '2026-10-15', 888.49, 34.67, 853.82, 2613.01, 'PENDIENTE'),
    (9101, 10, '2026-11-15', 888.49, 26.13, 862.36, 1750.65, 'PENDIENTE'),
    (9101, 11, '2026-12-15', 888.49, 17.51, 870.98, 879.67, 'PENDIENTE'),
    (9101, 12, '2027-01-15', 888.47, 8.80, 879.67, 0.00, 'PENDIENTE'),
    (9102, 1, '2026-02-15', 933.33, 100.00, 833.33, 9166.67, 'PENDIENTE'),
    (9102, 2, '2026-03-15', 925.00, 91.67, 833.33, 8333.34, 'PENDIENTE'),
    (9102, 3, '2026-04-15', 916.66, 83.33, 833.33, 7500.01, 'PENDIENTE'),
    (9102, 4, '2026-05-15', 908.33, 75.00, 833.33, 6666.68, 'PENDIENTE'),
    (9102, 5, '2026-06-15', 900.00, 66.67, 833.33, 5833.35, 'PENDIENTE'),
    (9102, 6, '2026-07-15', 891.66, 58.33, 833.33, 5000.02, 'PENDIENTE'),
    (9102, 7, '2026-08-15', 883.33, 50.00, 833.33, 4166.69, 'PENDIENTE'),
    (9102, 8, '2026-09-15', 875.00, 41.67, 833.33, 3333.36, 'PENDIENTE'),
    (9102, 9, '2026-10-15', 866.66, 33.33, 833.33, 2500.03, 'PENDIENTE'),
    (9102, 10, '2026-11-15', 858.33, 25.00, 833.33, 1666.70, 'PENDIENTE'),
    (9102, 11, '2026-12-15', 850.00, 16.67, 833.33, 833.37, 'PENDIENTE'),
    (9102, 12, '2027-01-15', 841.70, 8.33, 833.37, 0.00, 'PENDIENTE'),
    (9103, 1, '2026-02-15', 100.00, 100.00, 0.00, 10000.00, 'PENDIENTE'),
    (9103, 2, '2026-03-15', 100.00, 100.00, 0.00, 10000.00, 'PENDIENTE'),
    (9103, 3, '2026-04-15', 100.00, 100.00, 0.00, 10000.00, 'PENDIENTE'),
    (9103, 4, '2026-05-15', 100.00, 100.00, 0.00, 10000.00, 'PENDIENTE'),
    (9103, 5, '2026-06-15', 100.00, 100.00, 0.00, 10000.00, 'PENDIENTE'),
    (9103, 6, '2026-07-15', 100.00, 100.00, 0.00, 10000.00, 'PENDIENTE'),
    (9103, 7, '2026-08-15', 100.00, 100.00, 0.00, 10000.00, 'PENDIENTE'),
    (9103, 8, '2026-09-15', 100.00, 100.00, 0.00, 10000.00, 'PENDIENTE'),
    (9103, 9, '2026-10-15', 100.00, 100.00, 0.00, 10000.00, 'PENDIENTE'),
    (9103, 10, '2026-11-15', 100.00, 100.00, 0.00, 10000.00, 'PENDIENTE'),
    (9103, 11, '2026-12-15', 100.00, 100.00, 0.00, 10000.00, 'PENDIENTE'),
    (9103, 12, '2027-01-15', 10100.00, 100.00, 10000.00, 0.00, 'PENDIENTE'),
    (9104, 1, '2026-02-15', 933.33, 100.00, 833.33, 9166.67, 'PENDIENTE'),
    (9104, 2, '2026-03-15', 933.33, 100.00, 833.33, 8333.34, 'PENDIENTE'),
    (9104, 3, '2026-04-15', 933.33, 100.00, 833.33, 7500.01, 'PENDIENTE'),
    (9104, 4, '2026-05-15', 933.33, 100.00, 833.33, 6666.68, 'PENDIENTE'),
    (9104, 5, '2026-06-15', 933.33, 100.00, 833.33, 5833.35, 'PENDIENTE'),
    (9104, 6, '2026-07-15', 933.33, 100.00, 833.33, 5000.02, 'PENDIENTE'),
    (9104, 7, '2026-08-15', 933.33, 100.00, 833.33, 4166.69, 'PENDIENTE'),
    (9104, 8, '2026-09-15', 933.33, 100.00, 833.33, 3333.36, 'PENDIENTE'),
    (9104, 9, '2026-10-15', 933.33, 100.00, 833.33, 2500.03, 'PENDIENTE'),
    (9104, 10, '2026-11-15', 933.33, 100.00, 833.33, 1666.70, 'PENDIENTE'),
    (9104, 11, '2026-12-15', 933.33, 100.00, 833.33, 833.37, 'PENDIENTE'),
    (9104, 12, '2027-01-15', 933.37, 100.00, 833.37, 0.00, 'PENDIENTE'),
    (9105, 1, '2026-02-15', 885.62, 94.89, 790.73, 9209.27, 'PENDIENTE'),
    (9105, 2, '2026-03-15', 885.62, 87.38, 798.24, 8411.03, 'PENDIENTE'),
    (9105, 3, '2026-04-15', 885.62, 79.81, 805.81, 7605.22, 'PENDIENTE'),
    (9105, 4, '2026-05-15', 885.62, 72.16, 813.46, 6791.76, 'PENDIENTE'),
    (9105, 5, '2026-06-15', 885.62, 64.45, 821.17, 5970.59, 'PENDIENTE'),
    (9105, 6, '2026-07-15', 885.62, 56.65, 828.97, 5141.62, 'PENDIENTE'),
    (9105, 7, '2026-08-15', 885.62, 48.79, 836.83, 4304.79, 'PENDIENTE'),
    (9105, 8, '2026-09-15', 885.62, 40.85, 844.77, 3460.02, 'PENDIENTE'),
    (9105, 9, '2026-10-15', 885.62, 32.83, 852.79, 2607.23, 'PENDIENTE'),
    (9105, 10, '2026-11-15', 885.62, 24.74, 860.88, 1746.35, 'PENDIENTE'),
    (9105, 11, '2026-12-15', 885.62, 16.57, 869.05, 877.30, 'PENDIENTE'),
    (9105, 12, '2027-01-15', 885.62, 8.32, 877.30, 0.00, 'PENDIENTE');

SELECT 'clientes' AS tabla, COUNT(*) AS filas FROM clientes WHERE id BETWEEN 9101 AND 9105
UNION ALL
SELECT 'productos_financieros', COUNT(*) FROM productos_financieros WHERE id BETWEEN 9101 AND 9105
UNION ALL
SELECT 'solicitudes_prestamo', COUNT(*) FROM solicitudes_prestamo WHERE id BETWEEN 9101 AND 9105
UNION ALL
SELECT 'prestamos', COUNT(*) FROM prestamos WHERE id BETWEEN 9101 AND 9105
UNION ALL
SELECT 'cuotas', COUNT(*) FROM cuotas WHERE prestamo_id BETWEEN 9101 AND 9105
UNION ALL
SELECT 'pagos', COUNT(*) FROM pagos WHERE prestamo_id BETWEEN 9101 AND 9105;

SELECT p.id,
       p.numero_prestamo,
       p.metodo_calculo,
       p.estado,
       p.fecha_cancelacion,
       p.monto_aprobado,
       p.monto_neto,
       p.tasa_efectiva,
       p.costo_total,
       p.total_pagar,
       p.saldo_pendiente,
       p.saldo_capital,
       COUNT(c.id) AS cantidad_cuotas,
       SUM(c.capital) AS suma_capital,
       SUM(c.interes) AS suma_intereses,
       SUM(c.monto_cuota) AS suma_cuotas,
       MIN(c.saldo_programado) AS saldo_minimo,
       MAX(c.saldo_programado) AS saldo_maximo,
       SUM(CASE WHEN c.estado <> 'PENDIENTE' THEN 1 ELSE 0 END) AS cuotas_no_pendientes
FROM prestamos p
LEFT JOIN cuotas c ON c.prestamo_id = p.id
WHERE p.id BETWEEN 9101 AND 9105
GROUP BY p.id,
         p.numero_prestamo,
         p.metodo_calculo,
         p.estado,
         p.fecha_cancelacion,
         p.monto_aprobado,
         p.monto_neto,
         p.tasa_efectiva,
         p.costo_total,
         p.total_pagar,
         p.saldo_pendiente,
         p.saldo_capital
ORDER BY p.id;
