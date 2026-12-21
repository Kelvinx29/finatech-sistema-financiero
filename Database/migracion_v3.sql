-- ========================================================================
-- FINATECH - Migracion v3: TIE, costo total, saldo de capital y cargos fijos
-- Ejecutar manualmente en phpMyAdmin sobre la base empresa_financiera.
-- Es idempotente: puede ejecutarse mas de una vez sin duplicar columnas.
-- IMPORTANTE: haga respaldo de la base antes de ejecutarlo.
-- ========================================================================

USE empresa_financiera;

-- PBKDF2 produce un hash mas largo que el SHA-256 anterior (64 caracteres).
-- Los hashes heredados siguen funcionando y se migran al iniciar sesion.
ALTER TABLE usuarios
    MODIFY COLUMN clave_hash VARCHAR(255) NOT NULL;

DROP PROCEDURE IF EXISTS finatech_agregar_columna;

DELIMITER $$

CREATE PROCEDURE finatech_agregar_columna(
    IN p_tabla VARCHAR(64),
    IN p_columna VARCHAR(64),
    IN p_definicion VARCHAR(300)
)
BEGIN
    IF NOT EXISTS (
        SELECT 1
        FROM information_schema.COLUMNS
        WHERE TABLE_SCHEMA = DATABASE()
          AND TABLE_NAME = p_tabla
          AND COLUMN_NAME = p_columna
    ) THEN
        SET @sql = CONCAT('ALTER TABLE `', p_tabla, '` ADD COLUMN `', p_columna, '` ', p_definicion);
        PREPARE stmt FROM @sql;
        EXECUTE stmt;
        DEALLOCATE PREPARE stmt;
    END IF;
END$$

DELIMITER ;

-- Cargos fijos y metodo de calculo por producto.
CALL finatech_agregar_columna('productos_financieros', 'comision_fija',
    'DECIMAL(12,2) NOT NULL DEFAULT 0.00');
CALL finatech_agregar_columna('productos_financieros', 'gastos_fijos',
    'DECIMAL(12,2) NOT NULL DEFAULT 0.00');
CALL finatech_agregar_columna('productos_financieros', 'metodo_calculo',
    'VARCHAR(40) NOT NULL DEFAULT ''MetodoFrances''');

-- TIE y costo total calculados al aprobar/formalizar.
CALL finatech_agregar_columna('solicitudes_prestamo', 'tasa_efectiva',
    'DECIMAL(8,4) NULL');
CALL finatech_agregar_columna('solicitudes_prestamo', 'costo_total',
    'DECIMAL(12,2) NULL');

-- Datos financieros del prestamo y saldo de capital real.
CALL finatech_agregar_columna('prestamos', 'monto_neto',
    'DECIMAL(12,2) NOT NULL DEFAULT 0.00');
CALL finatech_agregar_columna('prestamos', 'tasa_efectiva',
    'DECIMAL(8,4) NULL');
CALL finatech_agregar_columna('prestamos', 'costo_total',
    'DECIMAL(12,2) NOT NULL DEFAULT 0.00');
CALL finatech_agregar_columna('prestamos', 'saldo_capital',
    'DECIMAL(12,2) NOT NULL DEFAULT 0.00');

-- Las cuotas refinanciadas se conservan como historial, no como deuda.
ALTER TABLE cuotas
    MODIFY COLUMN estado ENUM('PENDIENTE', 'PAGADA', 'VENCIDA', 'REFINANCIADA')
    NOT NULL DEFAULT 'PENDIENTE';

-- Productos existentes sin metodo definido usan el metodo frances.
UPDATE productos_financieros
SET metodo_calculo = 'MetodoFrances'
WHERE metodo_calculo IS NULL OR metodo_calculo = '';

-- Neto desembolsado de prestamos ya desembolsados.
UPDATE prestamos
SET monto_neto = GREATEST(monto - comision - gastos_asociados, 0.00)
WHERE fecha_desembolso IS NOT NULL
  AND monto_neto = 0.00;

-- Costo total historico: intereses + cargos, sin contar el capital.
UPDATE prestamos
SET costo_total = GREATEST(total_pagar + comision + gastos_asociados - monto_aprobado, 0.00)
WHERE fecha_desembolso IS NOT NULL
  AND total_pagar > 0.00
  AND costo_total = 0.00;

-- Saldo de capital = suma del capital de las cuotas aun no pagadas.
UPDATE prestamos pr
LEFT JOIN (
    SELECT prestamo_id, SUM(capital) AS capital_pendiente
    FROM cuotas
    WHERE estado IN ('PENDIENTE', 'VENCIDA')
    GROUP BY prestamo_id
) c ON c.prestamo_id = pr.id
SET pr.saldo_capital = CASE
    WHEN pr.estado IN ('PAGADO', 'CANCELADO', 'REFINANCIADO') THEN 0.00
    ELSE COALESCE(c.capital_pendiente, 0.00)
END;

DROP PROCEDURE IF EXISTS finatech_agregar_columna;

-- Verificacion rapida posterior a la migracion.
SELECT
    p.numero_prestamo,
    p.estado,
    p.monto_aprobado,
    p.monto_neto,
    p.tasa_efectiva,
    p.costo_total,
    p.total_pagar,
    p.saldo_pendiente,
    p.saldo_capital,
    (SELECT COUNT(*) FROM cuotas c WHERE c.prestamo_id = p.id) AS cuotas_registradas,
    (SELECT COALESCE(SUM(c.monto_cuota), 0.00) FROM cuotas c WHERE c.prestamo_id = p.id) AS suma_cuotas
FROM prestamos p
ORDER BY p.id;
