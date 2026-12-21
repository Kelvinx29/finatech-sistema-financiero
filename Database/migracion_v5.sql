USE empresa_financiera;

DROP PROCEDURE IF EXISTS finatech_agregar_columna_v5;

DELIMITER $$

CREATE PROCEDURE finatech_agregar_columna_v5(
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

CREATE PROCEDURE finatech_agregar_valor_enum_v5(
    IN p_tabla VARCHAR(64),
    IN p_columna VARCHAR(64),
    IN p_valor VARCHAR(64),
    IN p_definicion VARCHAR(400)
)
BEGIN
    IF NOT EXISTS (
        SELECT 1
        FROM information_schema.COLUMNS
        WHERE TABLE_SCHEMA = DATABASE()
          AND TABLE_NAME = p_tabla
          AND COLUMN_NAME = p_columna
          AND COLUMN_TYPE LIKE CONCAT('%', p_valor, '%')
    ) THEN
        SET @sql = CONCAT('ALTER TABLE `', p_tabla, '` MODIFY COLUMN `', p_columna, '` ', p_definicion);
        PREPARE stmt FROM @sql;
        EXECUTE stmt;
        DEALLOCATE PREPARE stmt;
    END IF;
END$$

DELIMITER ;

CALL finatech_agregar_columna_v5('prestamos', 'fecha_cancelacion', 'DATE NULL AFTER estado');
CALL finatech_agregar_columna_v5('pagos', 'tipo_pago', 'ENUM(''CUOTA'', ''ANTICIPO'', ''CANCELACION'') NOT NULL DEFAULT ''CUOTA'' AFTER metodo_pago');
CALL finatech_agregar_valor_enum_v5('cuotas', 'estado', 'CANCELADA', 'ENUM(''PENDIENTE'', ''PAGADA'', ''VENCIDA'', ''REFINANCIADA'', ''CANCELADA'') NOT NULL DEFAULT ''PENDIENTE''');

SELECT COUNT(*) AS columnas_fecha_cancelacion
FROM information_schema.COLUMNS
WHERE TABLE_SCHEMA = DATABASE()
  AND TABLE_NAME = 'prestamos'
  AND COLUMN_NAME = 'fecha_cancelacion';

SELECT COUNT(*) AS columnas_tipo_pago
FROM information_schema.COLUMNS
WHERE TABLE_SCHEMA = DATABASE()
  AND TABLE_NAME = 'pagos'
  AND COLUMN_NAME = 'tipo_pago';

SELECT COLUMN_TYPE
FROM information_schema.COLUMNS
WHERE TABLE_SCHEMA = DATABASE()
  AND TABLE_NAME = 'cuotas'
  AND COLUMN_NAME = 'estado';

DROP PROCEDURE IF EXISTS finatech_agregar_valor_enum_v5;
DROP PROCEDURE IF EXISTS finatech_agregar_columna_v5;
