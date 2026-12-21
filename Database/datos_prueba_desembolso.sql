-- ============================================================================
-- FINATECH - Datos de prueba para el desembolso
-- Proposito: dejar un prestamo en estado APROBADO con comision y gastos para
-- probar el flujo de desembolso desde Prestamos.aspx sin alterar los datos
-- existentes. Es seguro ejecutarlo mas de una vez.
--
-- Uso: mysql -u app_financiera -p empresa_financiera < Database/datos_prueba_desembolso.sql
-- ============================================================================

USE empresa_financiera;

SET NAMES utf8mb4 COLLATE utf8mb4_unicode_ci;

SET @observacion = 'Solicitud de demostracion aprobada; pendiente de desembolso.' COLLATE utf8mb4_unicode_ci;

-- 1. Solicitud aprobada (cliente Maria Lopez, producto Prestamo comercial).
INSERT INTO solicitudes_prestamo
    (cliente_id, producto_financiero_id, usuario_id, monto_solicitado, monto_aprobado, plazo,
     tasa_interes, tipo_tasa, comision, gastos_asociados, periodicidad, metodo_calculo,
     tasa_efectiva, costo_total, estado, fecha_solicitud, fecha_decision, observacion)
SELECT 1, 2, 2, 15000.00, 14500.00, 24,
       10.50, 'FIJA', 150.00, 75.00, 'MENSUAL', 'MetodoFrances',
       12.7626, 1863.86, 'APROBADO', '2026-11-10 09:00:00', '2026-11-12 10:30:00', @observacion
FROM DUAL
WHERE NOT EXISTS (
    SELECT 1 FROM solicitudes_prestamo WHERE observacion = @observacion
);

SET @solicitud_id = (SELECT id FROM solicitudes_prestamo WHERE observacion = @observacion LIMIT 1);
SET @prestamo_existe = (SELECT COUNT(*) FROM prestamos WHERE solicitud_id = @solicitud_id);
SET @numero = CONCAT('PRST-', LPAD((SELECT COALESCE(MAX(id), 0) + 1 FROM prestamos), 6, '0'));

-- 2. Prestamo formalizado en estado APROBADO, sin cuotas ni fecha de desembolso.
INSERT INTO prestamos
    (numero_prestamo, cliente_id, producto_financiero_id, solicitud_id, usuario_id,
     fecha_solicitud, fecha_aprobacion, fecha_desembolso, monto_solicitado, monto_aprobado, monto,
     tasa_interes, tipo_tasa, plazo, periodicidad, metodo_calculo, fecha_inicio, fecha_primer_pago,
     cantidad_cuotas, comision, gastos_asociados, monto_neto, tasa_efectiva, costo_total,
     total_pagar, saldo_pendiente, saldo_capital, estado)
SELECT @numero, 1, 2, @solicitud_id, 2,
       '2026-11-10', '2026-11-12', NULL, 15000.00, 14500.00, 14500.00,
       10.50, 'FIJA', 24, 'MENSUAL', 'MetodoFrances', '2026-11-12', '2026-11-12',
       24, 150.00, 75.00, 14275.00, 12.7626, 1863.86, 0.00, 0.00, 0.00, 'APROBADO'
FROM DUAL
WHERE @solicitud_id IS NOT NULL AND @prestamo_existe = 0;

SELECT numero_prestamo, monto_solicitado, monto_aprobado, comision, gastos_asociados, estado
FROM prestamos
WHERE solicitud_id = @solicitud_id;
