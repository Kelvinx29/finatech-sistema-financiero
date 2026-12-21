USE empresa_financiera;

DROP PROCEDURE IF EXISTS finatech_agregar_columna_v4;

DELIMITER $$

CREATE PROCEDURE finatech_agregar_columna_v4(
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

CALL finatech_agregar_columna_v4('productos_financieros', 'comision_porcentaje', 'DECIMAL(6,2) NOT NULL DEFAULT 0.00');

UPDATE productos_financieros
SET comision_porcentaje = 1.50
WHERE nombre = 'Prestamo comercial'
  AND comision_porcentaje = 0.00;

DROP PROCEDURE IF EXISTS finatech_agregar_columna_v4;
