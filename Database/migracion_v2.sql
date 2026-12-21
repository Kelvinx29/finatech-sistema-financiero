-- ============================================================================
-- FINATECH - Migracion v2
-- Proposito: actualizar una base creada con la version anterior sin perder
-- datos. Agrega los cuatro componentes del nombre, amplia la cedula,
-- registra el monto aprobado, el tipo de tasa, la comision y los gastos.
--
-- Uso: mysql -u root -p < Database/migracion_v2.sql
--      o abrir este archivo en MySQL Workbench y ejecutarlo completo.
-- Es seguro ejecutarlo mas de una vez: cada cambio se aplica solo si falta.
-- ============================================================================

USE empresa_financiera;

DROP PROCEDURE IF EXISTS finatech_migrar_v2;

DELIMITER //

CREATE PROCEDURE finatech_migrar_v2()
BEGIN
    -- ------------------------------------------------------------------
    -- 1. Clientes: segundo nombre y segundo apellido.
    -- ------------------------------------------------------------------
    IF NOT EXISTS (SELECT 1 FROM information_schema.COLUMNS
                   WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'clientes'
                     AND COLUMN_NAME = 'segundo_nombre') THEN
        ALTER TABLE clientes ADD COLUMN segundo_nombre VARCHAR(60) NULL AFTER nombre;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM information_schema.COLUMNS
                   WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'clientes'
                     AND COLUMN_NAME = 'segundo_apellido') THEN
        ALTER TABLE clientes ADD COLUMN segundo_apellido VARCHAR(60) NULL AFTER apellidos;
    END IF;

    -- Cedula: de VARCHAR(20) a VARCHAR(15) solo si aun es mas ancha.
    IF EXISTS (SELECT 1 FROM information_schema.COLUMNS
               WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'clientes'
                 AND COLUMN_NAME = 'cedula' AND CHARACTER_MAXIMUM_LENGTH > 15) THEN
        ALTER TABLE clientes MODIFY COLUMN cedula VARCHAR(15) NOT NULL;
    END IF;

    -- Reparte nombres y apellidos compuestos de dos palabras. Solo actua
    -- cuando el segundo campo esta vacio para no duplicar informacion.
    UPDATE clientes
       SET segundo_nombre = TRIM(SUBSTRING(nombre, CHAR_LENGTH(SUBSTRING_INDEX(nombre, ' ', 1)) + 2))
     WHERE (segundo_nombre IS NULL OR segundo_nombre = '')
       AND nombre LIKE '% %'
       AND nombre NOT LIKE '% % %';

    UPDATE clientes
       SET nombre = SUBSTRING_INDEX(nombre, ' ', 1)
     WHERE segundo_nombre IS NOT NULL AND segundo_nombre <> ''
       AND nombre LIKE '% %'
       AND nombre NOT LIKE '% % %';

    UPDATE clientes
       SET segundo_apellido = TRIM(SUBSTRING(apellidos, CHAR_LENGTH(SUBSTRING_INDEX(apellidos, ' ', 1)) + 2))
     WHERE (segundo_apellido IS NULL OR segundo_apellido = '')
       AND apellidos LIKE '% %'
       AND apellidos NOT LIKE '% % %';

    UPDATE clientes
       SET apellidos = SUBSTRING_INDEX(apellidos, ' ', 1)
     WHERE segundo_apellido IS NOT NULL AND segundo_apellido <> ''
       AND apellidos LIKE '% %'
       AND apellidos NOT LIKE '% % %';

    -- ------------------------------------------------------------------
    -- 2. Solicitudes: monto aprobado, tipo de tasa, comision y gastos.
    -- ------------------------------------------------------------------
    IF NOT EXISTS (SELECT 1 FROM information_schema.COLUMNS
                   WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'solicitudes_prestamo'
                     AND COLUMN_NAME = 'monto_aprobado') THEN
        ALTER TABLE solicitudes_prestamo ADD COLUMN monto_aprobado DECIMAL(12, 2) NULL AFTER monto_solicitado;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM information_schema.COLUMNS
                   WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'solicitudes_prestamo'
                     AND COLUMN_NAME = 'tipo_tasa') THEN
        ALTER TABLE solicitudes_prestamo ADD COLUMN tipo_tasa ENUM('FIJA', 'VARIABLE') NOT NULL DEFAULT 'FIJA' AFTER tasa_interes;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM information_schema.COLUMNS
                   WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'solicitudes_prestamo'
                     AND COLUMN_NAME = 'comision') THEN
        ALTER TABLE solicitudes_prestamo ADD COLUMN comision DECIMAL(12, 2) NOT NULL DEFAULT 0.00 AFTER tipo_tasa;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM information_schema.COLUMNS
                   WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'solicitudes_prestamo'
                     AND COLUMN_NAME = 'gastos_asociados') THEN
        ALTER TABLE solicitudes_prestamo ADD COLUMN gastos_asociados DECIMAL(12, 2) NOT NULL DEFAULT 0.00 AFTER comision;
    END IF;

    -- Las solicitudes ya aprobadas o formalizadas conservan su monto.
    UPDATE solicitudes_prestamo
       SET monto_aprobado = monto_solicitado
     WHERE monto_aprobado IS NULL
       AND estado IN ('APROBADO', 'FORMALIZADO');

    -- ------------------------------------------------------------------
    -- 3. Prestamos: columnas nuevas por si la base es anterior a v1.
    -- ------------------------------------------------------------------
    IF NOT EXISTS (SELECT 1 FROM information_schema.COLUMNS
                   WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'prestamos'
                     AND COLUMN_NAME = 'fecha_solicitud') THEN
        ALTER TABLE prestamos ADD COLUMN fecha_solicitud DATE NULL AFTER usuario_id;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM information_schema.COLUMNS
                   WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'prestamos'
                     AND COLUMN_NAME = 'fecha_aprobacion') THEN
        ALTER TABLE prestamos ADD COLUMN fecha_aprobacion DATE NULL AFTER fecha_solicitud;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM information_schema.COLUMNS
                   WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'prestamos'
                     AND COLUMN_NAME = 'fecha_desembolso') THEN
        ALTER TABLE prestamos ADD COLUMN fecha_desembolso DATE NULL AFTER fecha_aprobacion;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM information_schema.COLUMNS
                   WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'prestamos'
                     AND COLUMN_NAME = 'monto_solicitado') THEN
        ALTER TABLE prestamos ADD COLUMN monto_solicitado DECIMAL(12, 2) NOT NULL DEFAULT 0.00 AFTER fecha_desembolso;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM information_schema.COLUMNS
                   WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'prestamos'
                     AND COLUMN_NAME = 'monto_aprobado') THEN
        ALTER TABLE prestamos ADD COLUMN monto_aprobado DECIMAL(12, 2) NOT NULL DEFAULT 0.00 AFTER monto_solicitado;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM information_schema.COLUMNS
                   WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'prestamos'
                     AND COLUMN_NAME = 'tipo_tasa') THEN
        ALTER TABLE prestamos ADD COLUMN tipo_tasa ENUM('FIJA', 'VARIABLE') NOT NULL DEFAULT 'FIJA' AFTER tasa_interes;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM information_schema.COLUMNS
                   WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'prestamos'
                     AND COLUMN_NAME = 'comision') THEN
        ALTER TABLE prestamos ADD COLUMN comision DECIMAL(12, 2) NOT NULL DEFAULT 0.00 AFTER cantidad_cuotas;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM information_schema.COLUMNS
                   WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'prestamos'
                     AND COLUMN_NAME = 'gastos_asociados') THEN
        ALTER TABLE prestamos ADD COLUMN gastos_asociados DECIMAL(12, 2) NOT NULL DEFAULT 0.00 AFTER comision;
    END IF;

    -- Rellena las fechas y montos de los prestamos ya registrados.
    UPDATE prestamos
       SET fecha_solicitud = DATE(fecha_creacion)
     WHERE fecha_solicitud IS NULL;

    UPDATE prestamos
       SET fecha_aprobacion = DATE(fecha_creacion)
     WHERE fecha_aprobacion IS NULL;

    UPDATE prestamos
       SET monto_solicitado = monto
     WHERE monto_solicitado = 0.00;

    UPDATE prestamos
       SET monto_aprobado = monto
     WHERE monto_aprobado = 0.00;

    -- Los prestamos que ya tienen cuotas ya fueron desembolsados: si la
    -- fecha esta vacia se usa la fecha de inicio registrada.
    UPDATE prestamos pr
       SET pr.fecha_desembolso = pr.fecha_inicio
     WHERE pr.fecha_desembolso IS NULL
       AND EXISTS (SELECT 1 FROM cuotas c WHERE c.prestamo_id = pr.id);

    -- ------------------------------------------------------------------
    -- 3.1 Pagos: cargos visibles en el historial y reportes.
    -- ------------------------------------------------------------------
    IF NOT EXISTS (SELECT 1 FROM information_schema.COLUMNS
                   WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'pagos'
                     AND COLUMN_NAME = 'otros_cargos') THEN
        ALTER TABLE pagos ADD COLUMN otros_cargos DECIMAL(12, 2) NOT NULL DEFAULT 0.00 AFTER mora;
    END IF;

    IF NOT EXISTS (SELECT 1 FROM information_schema.COLUMNS
                   WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'pagos'
                     AND COLUMN_NAME = 'mora') THEN
        ALTER TABLE pagos ADD COLUMN mora DECIMAL(12, 2) NOT NULL DEFAULT 0.00 AFTER capital;
    END IF;

    -- ------------------------------------------------------------------
    -- 4. Indice de busqueda por nombre completo.
    -- ------------------------------------------------------------------
    IF NOT EXISTS (SELECT 1 FROM information_schema.STATISTICS
                   WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'clientes'
                     AND INDEX_NAME = 'ix_cliente_nombre_completo') THEN
        CREATE INDEX ix_cliente_nombre_completo
            ON clientes (apellidos, segundo_apellido, nombre, segundo_nombre);
    END IF;
END //

DELIMITER ;

CALL finatech_migrar_v2();

DROP PROCEDURE finatech_migrar_v2;

SELECT 'Migracion v2 completada correctamente.' AS resultado;
