# Modelo lógico de datos — FINATECH

## 1. Convenciones

- Esquema final tras `empresa_financiera.sql` + migraciones v2, v3, v4 y v5.
- Tipos MySQL/MariaDB: `INT` (auto incremento en las PK), `VARCHAR(n)`, `DECIMAL(p,s)`, `DATE`, `DATETIME` y `ENUM(...)`.
- `PK` = llave primaria, `FK` = llave foránea, `UK` = llave única.
- Los valores entre comillas en el diagrama son precisiones de tipo, valores de `ENUM`, defaults o notas de auditoría.
- Toda tabla usa `ENGINE = InnoDB` y `CHARSET utf8mb4 COLLATE utf8mb4_unicode_ci`.

## 2. Diagrama lógico (Mermaid)

```mermaid
erDiagram
    PROVINCIAS ||--o{ DISTRITOS : "fk_distritos_provincia"
    DISTRITOS ||--o{ CORREGIMIENTOS : "fk_corregimientos_distrito"
    PROVINCIAS ||--o{ CLIENTES : "fk_cliente_provincia"
    DISTRITOS ||--o{ CLIENTES : "fk_cliente_distrito"
    CORREGIMIENTOS ||--o{ CLIENTES : "fk_cliente_corregimiento"
    USUARIOS ||--o{ SOLICITUDES_PRESTAMO : "fk_solicitud_usuario"
    CLIENTES ||--o{ SOLICITUDES_PRESTAMO : "fk_solicitud_cliente"
    PRODUCTOS_FINANCIEROS ||--o{ SOLICITUDES_PRESTAMO : "fk_solicitud_producto"
    PRODUCTOS_FINANCIEROS ||--o{ TASAS : "fk_tasas_producto"
    USUARIOS ||--o{ PRESTAMOS : "fk_prestamo_usuario"
    CLIENTES ||--o{ PRESTAMOS : "fk_prestamo_cliente"
    PRODUCTOS_FINANCIEROS ||--o{ PRESTAMOS : "fk_prestamo_producto"
    SOLICITUDES_PRESTAMO |o--o| PRESTAMOS : "fk_prestamo_solicitud"
    PRESTAMOS ||--o{ CUOTAS : "fk_cuota_prestamo"
    PRESTAMOS ||--o{ PAGOS : "fk_pago_prestamo"
    USUARIOS ||--o{ PAGOS : "fk_pago_usuario"
    USUARIOS |o--o{ AUDITORIA_OPERACIONES : "fk_auditoria_usuario"

    PROVINCIAS {
        INT id PK "AUTO_INCREMENT"
        VARCHAR80 nombre UK "NOT NULL"
    }

    DISTRITOS {
        INT id PK "AUTO_INCREMENT"
        INT provincia_id FK "NOT NULL, ON DELETE CASCADE ON UPDATE CASCADE"
        VARCHAR80 nombre "NOT NULL, UK compuesto con provincia_id"
    }

    CORREGIMIENTOS {
        INT id PK "AUTO_INCREMENT"
        INT distrito_id FK "NOT NULL, ON DELETE CASCADE ON UPDATE CASCADE"
        VARCHAR100 nombre "NOT NULL, UK compuesto con distrito_id"
    }

    USUARIOS {
        INT id PK "AUTO_INCREMENT"
        VARCHAR50 usuario UK "NOT NULL"
        VARCHAR255 clave_hash "NOT NULL, PBKDF2 desde v3"
        VARCHAR120 nombre_completo "NOT NULL"
        VARCHAR120 email UK "NULL"
        ENUM rol "ADMINISTRADOR, OFICIAL_CREDITO, CAJERO, CONSULTA; NOT NULL DEFAULT CONSULTA"
        ENUM estado "ACTIVO, INACTIVO; NOT NULL DEFAULT ACTIVO"
        DATETIME fecha_creacion "NOT NULL DEFAULT CURRENT_TIMESTAMP, auditoria"
    }

    PRODUCTOS_FINANCIEROS {
        INT id PK "AUTO_INCREMENT"
        VARCHAR80 nombre UK "NOT NULL"
        VARCHAR250 descripcion "NULL"
        DECIMAL12_2 monto_minimo "NOT NULL DEFAULT 0.00"
        DECIMAL12_2 monto_maximo "NOT NULL DEFAULT 0.00"
        DECIMAL6_2 tasa_base "NOT NULL DEFAULT 0.00"
        INT plazo_minimo "NOT NULL DEFAULT 1"
        INT plazo_maximo "NOT NULL DEFAULT 600"
        DECIMAL12_2 comision_fija "NOT NULL DEFAULT 0.00, v3"
        DECIMAL6_2 comision_porcentaje "NOT NULL DEFAULT 0.00, v4"
        DECIMAL12_2 gastos_fijos "NOT NULL DEFAULT 0.00, v3"
        VARCHAR40 metodo_calculo "NOT NULL DEFAULT MetodoFrances, v3"
        ENUM estado "ACTIVO, INACTIVO; NOT NULL DEFAULT ACTIVO"
    }

    TASAS {
        INT id PK "AUTO_INCREMENT"
        INT producto_financiero_id FK "NOT NULL"
        ENUM tipo_tasa "FIJA, VARIABLE; NOT NULL DEFAULT FIJA"
        DECIMAL6_2 porcentaje "NOT NULL"
        DATE vigencia_desde "NOT NULL"
        DATE vigencia_hasta "NULL"
        ENUM estado "ACTIVA, INACTIVA; NOT NULL DEFAULT ACTIVA"
    }

    CLIENTES {
        INT id PK "AUTO_INCREMENT"
        ENUM tipo_persona "NATURAL, JURIDICA; NOT NULL DEFAULT NATURAL"
        VARCHAR15 cedula UK "NOT NULL"
        VARCHAR60 nombre "NOT NULL"
        VARCHAR60 segundo_nombre "NULL, v2"
        VARCHAR60 apellidos "NOT NULL"
        VARCHAR60 segundo_apellido "NULL, v2"
        ENUM sexo "M, F, NO_INDICA; NOT NULL DEFAULT NO_INDICA"
        ENUM estado_civil "SOLTERO, CASADO, UNIDO, DIVORCIADO, VIUDO, NO_INDICA; NOT NULL DEFAULT NO_INDICA"
        VARCHAR120 email "NULL"
        VARCHAR20 telefono "NULL"
        DATE fecha_nacimiento "NULL"
        INT provincia_id FK "NOT NULL"
        INT distrito_id FK "NOT NULL"
        INT corregimiento_id FK "NOT NULL"
        VARCHAR200 direccion "NULL"
        VARCHAR200 informacion_laboral "NULL"
        DECIMAL12_2 ingresos "NULL"
        VARCHAR300 referencias "NULL"
        ENUM estado "ACTIVO, INACTIVO, EN_MORA; NOT NULL DEFAULT ACTIVO"
        DATETIME fecha_registro "NOT NULL DEFAULT CURRENT_TIMESTAMP, auditoria"
    }

    SOLICITUDES_PRESTAMO {
        INT id PK "AUTO_INCREMENT"
        INT cliente_id FK "NOT NULL"
        INT producto_financiero_id FK "NOT NULL"
        INT usuario_id FK "NOT NULL"
        DECIMAL12_2 monto_solicitado "NOT NULL"
        DECIMAL12_2 monto_aprobado "NULL, v2"
        INT plazo "NOT NULL, meses"
        DECIMAL6_2 tasa_interes "NOT NULL, porcentaje anual"
        ENUM tipo_tasa "FIJA, VARIABLE; NOT NULL DEFAULT FIJA, v2"
        DECIMAL12_2 comision "NOT NULL DEFAULT 0.00, v2"
        DECIMAL12_2 gastos_asociados "NOT NULL DEFAULT 0.00, v2"
        ENUM periodicidad "MENSUAL, BIMESTRAL, TRIMESTRAL, SEMESTRAL, ANUAL; NOT NULL DEFAULT MENSUAL"
        VARCHAR40 metodo_calculo "NOT NULL"
        DECIMAL8_4 tasa_efectiva "NULL, TIE porcentual, v3"
        DECIMAL12_2 costo_total "NULL, v3"
        ENUM estado "SOLICITUD, EN_EVALUACION, APROBADO, RECHAZADO, FORMALIZADO; NOT NULL DEFAULT SOLICITUD"
        DATETIME fecha_solicitud "NOT NULL DEFAULT CURRENT_TIMESTAMP, auditoria"
        DATETIME fecha_decision "NULL, auditoria"
        VARCHAR250 observacion "NULL"
    }

    PRESTAMOS {
        INT id PK "AUTO_INCREMENT"
        VARCHAR20 numero_prestamo UK "NOT NULL"
        INT cliente_id FK "NOT NULL"
        INT producto_financiero_id FK "NOT NULL"
        INT solicitud_id FK "NULL, 0 o 1 solicitud"
        INT usuario_id FK "NOT NULL"
        DATE fecha_solicitud "NOT NULL"
        DATE fecha_aprobacion "NULL"
        DATE fecha_desembolso "NULL"
        DECIMAL12_2 monto_solicitado "NOT NULL"
        DECIMAL12_2 monto_aprobado "NOT NULL"
        DECIMAL12_2 monto "NOT NULL"
        DECIMAL6_2 tasa_interes "NOT NULL, porcentaje anual"
        ENUM tipo_tasa "FIJA, VARIABLE; NOT NULL DEFAULT FIJA, v2"
        INT plazo "NOT NULL, meses"
        ENUM periodicidad "MENSUAL, BIMESTRAL, TRIMESTRAL, SEMESTRAL, ANUAL; NOT NULL DEFAULT MENSUAL"
        VARCHAR40 metodo_calculo "NOT NULL"
        DATE fecha_inicio "NOT NULL"
        DATE fecha_primer_pago "NOT NULL"
        INT cantidad_cuotas "NOT NULL"
        DECIMAL12_2 comision "NOT NULL DEFAULT 0.00, v2"
        DECIMAL12_2 gastos_asociados "NOT NULL DEFAULT 0.00, v2"
        DECIMAL12_2 monto_neto "NOT NULL DEFAULT 0.00, v3"
        DECIMAL8_4 tasa_efectiva "NULL, TIE porcentual, v3"
        DECIMAL12_2 costo_total "NOT NULL DEFAULT 0.00, v3"
        DECIMAL12_2 total_pagar "NOT NULL"
        DECIMAL12_2 saldo_pendiente "NOT NULL"
        DECIMAL12_2 saldo_capital "NOT NULL DEFAULT 0.00, v3"
        ENUM estado "SOLICITUD, EN_EVALUACION, APROBADO, RECHAZADO, DESEMBOLSADO, VIGENTE, EN_MORA, CANCELADO, PAGADO, REFINANCIADO; NOT NULL DEFAULT SOLICITUD"
        DATE fecha_cancelacion "NULL, v5"
        DATETIME fecha_creacion "NOT NULL DEFAULT CURRENT_TIMESTAMP, auditoria"
    }

    CUOTAS {
        INT id PK "AUTO_INCREMENT"
        INT prestamo_id FK "NOT NULL, ON DELETE CASCADE ON UPDATE CASCADE"
        INT numero_cuota "NOT NULL, UK compuesto con prestamo_id"
        DATE fecha_vencimiento "NOT NULL"
        DECIMAL12_2 monto_cuota "NOT NULL"
        DECIMAL12_2 interes "NOT NULL"
        DECIMAL12_2 capital "NOT NULL"
        DECIMAL12_2 saldo_programado "NOT NULL"
        ENUM estado "PENDIENTE, PAGADA, VENCIDA, REFINANCIADA, CANCELADA; NOT NULL DEFAULT PENDIENTE; CANCELADA agregada en v5"
    }

    PAGOS {
        INT id PK "AUTO_INCREMENT"
        INT prestamo_id FK "NOT NULL"
        INT usuario_id FK "NOT NULL"
        INT numero_cuota "NULL"
        DECIMAL12_2 monto "NOT NULL"
        DECIMAL12_2 interes "NOT NULL DEFAULT 0.00"
        DECIMAL12_2 capital "NOT NULL DEFAULT 0.00"
        DECIMAL12_2 mora "NOT NULL DEFAULT 0.00, v2"
        DECIMAL12_2 otros_cargos "NOT NULL DEFAULT 0.00, v2"
        DECIMAL12_2 saldo_posterior "NOT NULL DEFAULT 0.00"
        ENUM metodo_pago "EFECTIVO, TRANSFERENCIA, TARJETA, DEPOSITO; NOT NULL DEFAULT EFECTIVO"
        ENUM tipo_pago "CUOTA, ANTICIPO, CANCELACION; NOT NULL DEFAULT CUOTA, v5"
        DATETIME fecha_pago "NOT NULL DEFAULT CURRENT_TIMESTAMP, auditoria"
        VARCHAR200 observacion "NULL"
    }

    AUDITORIA_OPERACIONES {
        INT id PK "AUTO_INCREMENT"
        INT usuario_id FK "NULL"
        VARCHAR60 entidad "NOT NULL"
        INT entidad_id "NULL, referencia logica sin FK"
        VARCHAR60 accion "NOT NULL"
        VARCHAR500 detalle "NULL"
        DATETIME fecha_operacion "NOT NULL DEFAULT CURRENT_TIMESTAMP, auditoria"
    }
```

## 3. Restricciones de integridad referencial

| FK | Columna | Referencia | ON DELETE | ON UPDATE |
| :--- | :--- | :--- | :--- | :--- |
| `fk_distritos_provincia` | `distritos.provincia_id` | `provincias.id` | CASCADE | CASCADE |
| `fk_corregimientos_distrito` | `corregimientos.distrito_id` | `distritos.id` | CASCADE | CASCADE |
| `fk_cliente_provincia` | `clientes.provincia_id` | `provincias.id` | RESTRICT | RESTRICT |
| `fk_cliente_distrito` | `clientes.distrito_id` | `distritos.id` | RESTRICT | RESTRICT |
| `fk_cliente_corregimiento` | `clientes.corregimiento_id` | `corregimientos.id` | RESTRICT | RESTRICT |
| `fk_tasas_producto` | `tasas.producto_financiero_id` | `productos_financieros.id` | RESTRICT | RESTRICT |
| `fk_solicitud_cliente` | `solicitudes_prestamo.cliente_id` | `clientes.id` | RESTRICT | RESTRICT |
| `fk_solicitud_producto` | `solicitudes_prestamo.producto_financiero_id` | `productos_financieros.id` | RESTRICT | RESTRICT |
| `fk_solicitud_usuario` | `solicitudes_prestamo.usuario_id` | `usuarios.id` | RESTRICT | RESTRICT |
| `fk_prestamo_cliente` | `prestamos.cliente_id` | `clientes.id` | RESTRICT | RESTRICT |
| `fk_prestamo_producto` | `prestamos.producto_financiero_id` | `productos_financieros.id` | RESTRICT | RESTRICT |
| `fk_prestamo_solicitud` | `prestamos.solicitud_id` | `solicitudes_prestamo.id` | RESTRICT | RESTRICT |
| `fk_prestamo_usuario` | `prestamos.usuario_id` | `usuarios.id` | RESTRICT | RESTRICT |
| `fk_cuota_prestamo` | `cuotas.prestamo_id` | `prestamos.id` | CASCADE | CASCADE |
| `fk_pago_prestamo` | `pagos.prestamo_id` | `prestamos.id` | RESTRICT | RESTRICT |
| `fk_pago_usuario` | `pagos.usuario_id` | `usuarios.id` | RESTRICT | RESTRICT |
| `fk_auditoria_usuario` | `auditoria_operaciones.usuario_id` | `usuarios.id` | RESTRICT | RESTRICT |

## 4. Llaves únicas e índices

| Tabla | Llave / índice | Columnas |
| :--- | :--- | :--- |
| `provincias` | `uq_provincia_nombre` | `nombre` |
| `distritos` | `uq_distrito_provincia_nombre` | `provincia_id, nombre` |
| `corregimientos` | `uq_corregimiento_distrito_nombre` | `distrito_id, nombre` |
| `usuarios` | `uq_usuario` / `uq_usuario_email` | `usuario` / `email` |
| `productos_financieros` | `uq_producto_nombre` | `nombre` |
| `clientes` | `uq_cliente_cedula` | `cedula` |
| `clientes` | `ix_cliente_nombre` | `apellidos, segundo_apellido, nombre, segundo_nombre` |
| `clientes` | `ix_cliente_nombre_completo` (v2) | `apellidos, segundo_apellido, nombre, segundo_nombre` |
| `solicitudes_prestamo` | sin índices adicionales | — |
| `prestamos` | `uq_prestamo_numero` | `numero_prestamo` |
| `prestamos` | `ix_prestamo_estado` / `ix_prestamo_cliente` | `estado` / `cliente_id` |
| `cuotas` | `uq_cuota_prestamo_numero` | `prestamo_id, numero_cuota` |
| `pagos` | `ix_pago_fecha` / `ix_pago_prestamo` | `fecha_pago` / `prestamo_id` |
| `auditoria_operaciones` | `ix_auditoria_fecha` | `fecha_operacion` |

> Nota: `ix_cliente_nombre` y `ix_cliente_nombre_completo` tienen la misma definición; la migración v2 agrega el segundo solo si no existe. En una base creada con el script base conviven ambos.

## 5. Dominios ENUM vigentes

| Tabla.Columna | Valores |
| :--- | :--- |
| `usuarios.rol` | ADMINISTRADOR, OFICIAL_CREDITO, CAJERO, CONSULTA |
| `usuarios.estado` | ACTIVO, INACTIVO |
| `productos_financieros.estado` | ACTIVO, INACTIVO |
| `tasas.tipo_tasa` | FIJA, VARIABLE |
| `tasas.estado` | ACTIVA, INACTIVA |
| `clientes.tipo_persona` | NATURAL, JURIDICA |
| `clientes.sexo` | M, F, NO_INDICA |
| `clientes.estado_civil` | SOLTERO, CASADO, UNIDO, DIVORCIADO, VIUDO, NO_INDICA |
| `clientes.estado` | ACTIVO, INACTIVO, EN_MORA |
| `solicitudes_prestamo.tipo_tasa` | FIJA, VARIABLE |
| `solicitudes_prestamo.periodicidad` | MENSUAL, BIMESTRAL, TRIMESTRAL, SEMESTRAL, ANUAL |
| `solicitudes_prestamo.estado` | SOLICITUD, EN_EVALUACION, APROBADO, RECHAZADO, FORMALIZADO |
| `prestamos.tipo_tasa` | FIJA, VARIABLE |
| `prestamos.periodicidad` | MENSUAL, BIMESTRAL, TRIMESTRAL, SEMESTRAL, ANUAL |
| `prestamos.estado` | SOLICITUD, EN_EVALUACION, APROBADO, RECHAZADO, DESEMBOLSADO, VIGENTE, EN_MORA, CANCELADO, PAGADO, REFINANCIADO |
| `cuotas.estado` | PENDIENTE, PAGADA, VENCIDA, REFINANCIADA, **CANCELADA** (v5) |
| `pagos.metodo_pago` | EFECTIVO, TRANSFERENCIA, TARJETA, DEPOSITO |
| `pagos.tipo_pago` | CUOTA, ANTICIPO, **CANCELACION** (v5) |

## 6. Campos derivados y reglas de negocio relevantes

| Campo | Origen / regla |
| :--- | :--- |
| `prestamos.monto_neto` | `monto_aprobado - comision - gastos_asociados` (CalculadoraTIE.vb:30); debe ser > 0 para desembolsar (PrestamoDAO.vb:196-200) |
| `prestamos.total_pagar` | Suma de `cuotas.monto_cuota` generadas por el método (PrestamoDAO.vb:192) |
| `prestamos.saldo_pendiente` | Al desembolso se inicializa con `total_pagar` (PrestamoDAO.vb:230); luego se reduce con cada pago |
| `prestamos.saldo_capital` | Al desembolso = `monto_aprobado` (PrestamoDAO.vb:234); históricamente = Σ capital de cuotas PENDIENTE/VENCIDA, o 0 si el préstamo está PAGADO/CANCELADO/REFINANCIADO (migración v3) |
| `prestamos.tasa_efectiva` | TIE anual porcentual, `DECIMAL(8,4)`, resuelta por TIR sobre el flujo neto (CalculadoraTIE.vb:64-104) |
| `prestamos.costo_total` | `total_pagar + comision + gastos_asociados - monto_aprobado`, con piso 0 (CalculadoraTIE.vb:51-57) |
| `cuotas.estado` | `PENDIENTE` al desembolsar; `REFINANCIADA` al reestructurar; `CANCELADA` disponible desde v5 para cuotas extinguadas por cancelación anticipada |
| `pagos.tipo_pago` | Distingue cuota normal, abono anticipado y cancelación total (v5) |
| `prestamos.fecha_cancelacion` | Fecha de cancelación anticipada; nula mientras el préstamo está vigente (v5) |
| `numero_prestamo` | Formato `PRST-\d{6}` en `PrestamoDAO.Refinanciar` (PrestamoDAO.vb:356-359); `uq_prestamo_numero` garantiza unicidad |
| `metodo_calculo` | `VARCHAR(40)` extensible; validado por `MetodoCalculoPrestamo.EsMetodoValido` (PrestamoDAO.vb:168) |
| `plazo / periodicidad` | `plazo` en meses y múltiplo de `MesesPorPeriodicidad`; `cantidad_cuotas = plazo / meses_por_periodo` (MetodoCalculoPrestamo.vb:50-56, 74-78) |
