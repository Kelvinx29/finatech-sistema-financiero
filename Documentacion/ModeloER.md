# Modelo entidad-relación (MER) — FINATECH

## 1. Alcance

Este modelo describe el esquema **final** de MySQL/MariaDB después de aplicar `Database/empresa_financiera.sql` y las migraciones `migracion_v2.sql`, `migracion_v3.sql`, `migracion_v4.sql` y `migracion_v5.sql`.

El script base ya incorpora físicamente todas las columnas; las migraciones son idempotentes y están pensadas para bases anteriores. En particular, la migración v5 garantiza:

- `prestamos.fecha_cancelacion DATE NULL`
- `pagos.tipo_pago ENUM('CUOTA','ANTICIPO','CANCELACION') NOT NULL DEFAULT 'CUOTA'`
- `cuotas.estado ENUM('PENDIENTE','PAGADA','VENCIDA','REFINANCIADA','CANCELADA') NOT NULL DEFAULT 'PENDIENTE'`

La vida útil del sistema involucra tres jerarquías de ubicación (provincia → distrito → corregimiento), usuarios con roles, productos financieros con tasas vigentes, solicitudes, préstamos, cuotas, pagos y auditoría de operaciones.

## 2. Diagrama entidad-relación

```mermaid
erDiagram
    PROVINCIAS ||--o{ DISTRITOS : "contiene"
    DISTRITOS ||--o{ CORREGIMIENTOS : "contiene"
    PROVINCIAS ||--o{ CLIENTES : "ubicacion"
    DISTRITOS ||--o{ CLIENTES : "ubicacion"
    CORREGIMIENTOS ||--o{ CLIENTES : "ubicacion"
    USUARIOS ||--o{ SOLICITUDES_PRESTAMO : "registra"
    CLIENTES ||--o{ SOLICITUDES_PRESTAMO : "solicita"
    PRODUCTOS_FINANCIEROS ||--o{ SOLICITUDES_PRESTAMO : "aplica"
    PRODUCTOS_FINANCIEROS ||--o{ TASAS : "vigencia"
    CLIENTES ||--o{ PRESTAMOS : "titular"
    PRODUCTOS_FINANCIEROS ||--o{ PRESTAMOS : "origen"
    SOLICITUDES_PRESTAMO |o--o| PRESTAMOS : "formaliza 0 o 1"
    USUARIOS ||--o{ PRESTAMOS : "gestiona"
    PRESTAMOS ||--o{ CUOTAS : "amortiza"
    PRESTAMOS ||--o{ PAGOS : "recibe"
    USUARIOS ||--o{ PAGOS : "registra"
    USUARIOS |o--o{ AUDITORIA_OPERACIONES : "accion"

    PROVINCIAS {
        int id PK
        string nombre UK
    }

    DISTRITOS {
        int id PK
        int provincia_id FK
        string nombre
    }

    CORREGIMIENTOS {
        int id PK
        int distrito_id FK
        string nombre
    }

    USUARIOS {
        int id PK
        string usuario UK
        string clave_hash "PBKDF2 SHA256, VARCHAR(255)"
        string nombre_completo
        string email UK
        ENUM rol "ADMINISTRADOR, OFICIAL_CREDITO, CAJERO, CONSULTA; default CONSULTA"
        ENUM estado "ACTIVO, INACTIVO; default ACTIVO"
        DATETIME fecha_creacion "auditoria, default CURRENT_TIMESTAMP"
    }

    PRODUCTOS_FINANCIEROS {
        int id PK
        string nombre UK
        string descripcion
        DECIMAL monto_minimo "12,2; default 0.00"
        DECIMAL monto_maximo "12,2; default 0.00"
        DECIMAL tasa_base "6,2; default 0.00"
        int plazo_minimo "default 1"
        int plazo_maximo "default 600"
        DECIMAL comision_fija "12,2; default 0.00"
        DECIMAL comision_porcentaje "6,2; default 0.00; migracion v4"
        DECIMAL gastos_fijos "12,2; default 0.00"
        string metodo_calculo "VARCHAR(40); default MetodoFrances"
        ENUM estado "ACTIVO, INACTIVO; default ACTIVO"
    }

    TASAS {
        int id PK
        int producto_financiero_id FK
        ENUM tipo_tasa "FIJA, VARIABLE; default FIJA"
        DECIMAL porcentaje "6,2"
        DATE vigencia_desde
        DATE vigencia_hasta
        ENUM estado "ACTIVA, INACTIVA; default ACTIVA"
    }

    CLIENTES {
        int id PK
        ENUM tipo_persona "NATURAL, JURIDICA; default NATURAL"
        string cedula UK "VARCHAR(15)"
        string nombre
        string segundo_nombre "migracion v2"
        string apellidos
        string segundo_apellido "migracion v2"
        ENUM sexo "M, F, NO_INDICA; default NO_INDICA"
        ENUM estado_civil "SOLTERO, CASADO, UNIDO, DIVORCIADO, VIUDO, NO_INDICA; default NO_INDICA"
        string email
        string telefono
        DATE fecha_nacimiento
        int provincia_id FK
        int distrito_id FK
        int corregimiento_id FK
        string direccion
        string informacion_laboral
        DECIMAL ingresos "12,2"
        string referencias "VARCHAR(300)"
        ENUM estado "ACTIVO, INACTIVO, EN_MORA; default ACTIVO"
        DATETIME fecha_registro "auditoria, default CURRENT_TIMESTAMP"
    }

    SOLICITUDES_PRESTAMO {
        int id PK
        int cliente_id FK
        int producto_financiero_id FK
        int usuario_id FK
        DECIMAL monto_solicitado "12,2"
        DECIMAL monto_aprobado "12,2"
        int plazo "meses"
        DECIMAL tasa_interes "6,2; porcentaje anual"
        ENUM tipo_tasa "FIJA, VARIABLE; default FIJA"
        DECIMAL comision "12,2; default 0.00"
        DECIMAL gastos_asociados "12,2; default 0.00"
        ENUM periodicidad "MENSUAL, BIMESTRAL, TRIMESTRAL, SEMESTRAL, ANUAL; default MENSUAL"
        string metodo_calculo "VARCHAR(40)"
        DECIMAL tasa_efectiva "8,4; TIE porcentual; migracion v3"
        DECIMAL costo_total "12,2; migracion v3"
        ENUM estado "SOLICITUD, EN_EVALUACION, APROBADO, RECHAZADO, FORMALIZADO; default SOLICITUD"
        DATETIME fecha_solicitud "auditoria, default CURRENT_TIMESTAMP"
        DATETIME fecha_decision "auditoria"
        string observacion "VARCHAR(250)"
    }

    PRESTAMOS {
        int id PK
        string numero_prestamo UK "VARCHAR(20)"
        int cliente_id FK
        int producto_financiero_id FK
        int solicitud_id FK "nullable"
        int usuario_id FK
        DATE fecha_solicitud
        DATE fecha_aprobacion
        DATE fecha_desembolso
        DECIMAL monto_solicitado "12,2"
        DECIMAL monto_aprobado "12,2"
        DECIMAL monto "12,2; desembolsado"
        DECIMAL tasa_interes "6,2; porcentaje anual"
        ENUM tipo_tasa "FIJA, VARIABLE; default FIJA"
        int plazo "meses"
        ENUM periodicidad "MENSUAL, BIMESTRAL, TRIMESTRAL, SEMESTRAL, ANUAL; default MENSUAL"
        string metodo_calculo "VARCHAR(40)"
        DATE fecha_inicio
        DATE fecha_primer_pago
        int cantidad_cuotas
        DECIMAL comision "12,2; default 0.00"
        DECIMAL gastos_asociados "12,2; default 0.00"
        DECIMAL monto_neto "12,2; default 0.00; migracion v3"
        DECIMAL tasa_efectiva "8,4; TIE porcentual; migracion v3"
        DECIMAL costo_total "12,2; default 0.00; migracion v3"
        DECIMAL total_pagar "12,2"
        DECIMAL saldo_pendiente "12,2"
        DECIMAL saldo_capital "12,2; default 0.00; migracion v3"
        ENUM estado "SOLICITUD, EN_EVALUACION, APROBADO, RECHAZADO, DESEMBOLSADO, VIGENTE, EN_MORA, CANCELADO, PAGADO, REFINANCIADO; default SOLICITUD"
        DATE fecha_cancelacion "nullable; migracion v5"
        DATETIME fecha_creacion "auditoria, default CURRENT_TIMESTAMP"
    }

    CUOTAS {
        int id PK
        int prestamo_id FK
        int numero_cuota
        DATE fecha_vencimiento
        DECIMAL monto_cuota "12,2"
        DECIMAL interes "12,2"
        DECIMAL capital "12,2"
        DECIMAL saldo_programado "12,2"
        ENUM estado "PENDIENTE, PAGADA, VENCIDA, REFINANCIADA, CANCELADA; default PENDIENTE; CANCELADA en v5"
    }

    PAGOS {
        int id PK
        int prestamo_id FK
        int usuario_id FK
        int numero_cuota "nullable"
        DECIMAL monto "12,2"
        DECIMAL interes "12,2; default 0.00"
        DECIMAL capital "12,2; default 0.00"
        DECIMAL mora "12,2; default 0.00"
        DECIMAL otros_cargos "12,2; default 0.00"
        DECIMAL saldo_posterior "12,2; default 0.00"
        ENUM metodo_pago "EFECTIVO, TRANSFERENCIA, TARJETA, DEPOSITO; default EFECTIVO"
        ENUM tipo_pago "CUOTA, ANTICIPO, CANCELACION; default CUOTA; migracion v5"
        DATETIME fecha_pago "auditoria, default CURRENT_TIMESTAMP"
        string observacion "VARCHAR(200)"
    }

    AUDITORIA_OPERACIONES {
        int id PK
        int usuario_id FK "nullable; operaciones del sistema"
        string entidad "VARCHAR(60)"
        int entidad_id "referencia logica, sin FK"
        string accion "VARCHAR(60)"
        string detalle "VARCHAR(500)"
        DATETIME fecha_operacion "auditoria, default CURRENT_TIMESTAMP"
    }
```

## 3. Lectura de cardinalidades

| Relación | Cardinalidad | Justificación |
| :--- | :--- | :--- |
| PROVINCIAS → DISTRITOS | 1:N | `distritos.provincia_id` NOT NULL, `ON DELETE CASCADE` |
| DISTRITOS → CORREGIMIENTOS | 1:N | `corregimientos.distrito_id` NOT NULL, `ON DELETE CASCADE` |
| Ubicación → CLIENTES | 1:N | Tres FK NOT NULL en `clientes`; el cliente pertenece a un corregimiento y, por jerarquía, a un distrito y una provincia |
| USUARIOS → SOLICITUDES_PRESTAMO | 1:N | `solicitudes_prestamo.usuario_id` NOT NULL |
| CLIENTES → SOLICITUDES_PRESTAMO | 1:N | `solicitudes_prestamo.cliente_id` NOT NULL |
| PRODUCTOS_FINANCIEROS → SOLICITUDES_PRESTAMO | 1:N | `solicitudes_prestamo.producto_financiero_id` NOT NULL |
| PRODUCTOS_FINANCIEROS → TASAS | 1:N | `tasas.producto_financiero_id` NOT NULL; several vigencias por producto |
| SOLICITUDES_PRESTAMO ↔ PRESTAMOS | 0:1 | `prestamos.solicitud_id` es NULLABLE; una solicitud formaliza como máximo un préstamo y un préstamo puede no tener solicitud |
| CLIENTES → PRESTAMOS | 1:N | `prestamos.cliente_id` NOT NULL |
| PRODUCTOS_FINANCIEROS → PRESTAMOS | 1:N | `prestamos.producto_financiero_id` NOT NULL |
| USUARIOS → PRESTAMOS | 1:N | `prestamos.usuario_id` NOT NULL |
| PRESTAMOS → CUOTAS | 1:N | `cuotas.prestamo_id` NOT NULL, `ON DELETE CASCADE ON UPDATE CASCADE`; `uq_cuota_prestamo_numero` |
| PRESTAMOS → PAGOS | 1:N | `pagos.prestamo_id` NOT NULL |
| USUARIOS → PAGOS | 1:N | `pagos.usuario_id` NOT NULL |
| USUARIOS → AUDITORIA_OPERACIONES | 0:N | `auditoria_operaciones.usuario_id` NULLABLE |

## 4. Observaciones del modelo

- `auditoria_operaciones.entidad` + `entidad_id` forman una referencia polimórfica: no existe FK hacia la tabla auditada porque una misma tabla registra operaciones sobre clientes, productos, solicitudes, préstamos, cuotas y pagos.
- Los estados se modelan como `ENUM`, no como tablas de dominio independientes; por eso en el MER aparecen como atributos con su lista de valores.
- `metodo_calculo` se almacena como `VARCHAR(40)` porque el registro de estrategias es extensible en código (`MetodoCalculoPrestamo.RegistrarRespaldo` y el atributo `MetodoCalculoAttribute`); los valores vigentes son `MetodoFrances`, `MetodoAleman`, `MetodoAmericano`, `InteresSimple` e `InteresCompuesto`.
- Los campos de auditoría temporal son `fecha_creacion` (usuarios, clientes, solicitudes, préstamos), `fecha_registro` (clientes), `fecha_solicitud`/`fecha_decision`, `fecha_aprobacion`, `fecha_desembolso`, `fecha_inicio`, `fecha_primer_pago`, `fecha_cancelacion`, `fecha_pago` y `fecha_operacion`. Todos los `DATETIME` de creación usan `DEFAULT CURRENT_TIMESTAMP`.
- Motores y codificación: todas las tablas usan `ENGINE = InnoDB DEFAULT CHARSET = utf8mb4 COLLATE = utf8mb4_unicode_ci`.
