# Diccionario de datos — FINATECH

Esquema final tras `empresa_financiera.sql` + migraciones v2–v5. Los tipos, nulabilidad y defaults son los declarados en MySQL; las reglas de validación se derivan de los scripts y de `App_Code` (`Entidades`, `Negocio`, `Datos` y `Calculo`).

Convenciones: **NN** = `NOT NULL`, **NULL** = permite `NULL`. Los importes son `DECIMAL(12,2)` salvo indicación contraria; las tasas porcentuales son `DECIMAL(6,2)` y la TIE `DECIMAL(8,4)` (se almacena como porcentaje, p. ej. `12.6825` = 12.6825 %).

---

## 1. `usuarios`

| Campo | Tipo | Nulo | Default | Descripción | Regla / validación |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `id` | INT AUTO_INCREMENT | NN | — | Identificador del usuario | PK |
| `usuario` | VARCHAR(50) | NN | — | Nombre de inicio de sesión | UK `uq_usuario`; único |
| `clave_hash` | VARCHAR(255) | NN | — | Hash de la contraseña | SHA-256 heredado o PBKDF2 (v3 amplió el campo a 255); nunca texto plano |
| `nombre_completo` | VARCHAR(120) | NN | — | Nombre mostrado en la interfaz | — |
| `email` | VARCHAR(120) | NULL | NULL | Correo del usuario | UK `uq_usuario_email`; se permiten varios NULL |
| `rol` | ENUM('ADMINISTRADOR','OFICIAL_CREDITO','CAJERO','CONSULTA') | NN | `'CONSULTA'` | Perfil de acceso | `Usuario.EsAdministrador` y `NombreRol` en Entidades.vb:mapean el valor |
| `estado` | ENUM('ACTIVO','INACTIVO') | NN | `'ACTIVO'` | Habilitación de la cuenta | Solo usuarios activos pueden autenticarse |
| `fecha_creacion` | DATETIME | NN | `CURRENT_TIMESTAMP` | Auditoría de creación | No se actualiza |

## 2. `clientes`

| Campo | Tipo | Nulo | Default | Descripción | Regla / validación |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `id` | INT AUTO_INCREMENT | NN | — | Identificador del cliente | PK |
| `tipo_persona` | ENUM('NATURAL','JURIDICA') | NN | `'NATURAL'` | Tipo de persona | — |
| `cedula` | VARCHAR(15) | NN | — | Cédula o identificación panameña | UK `uq_cliente_cedula`. Formatos usuales `8-578-1439`; v2 redujo el ancho de 20 a 15 |
| `nombre` | VARCHAR(60) | NN | — | Primer nombre | v2 separa el segundo nombre cuando estaba incrustado |
| `segundo_nombre` | VARCHAR(60) | NULL | NULL | Segundo nombre | Agregado en v2 |
| `apellidos` | VARCHAR(60) | NN | — | Primer apellido | v2 separa el segundo apellido cuando estaba incrustado |
| `segundo_apellido` | VARCHAR(60) | NULL | NULL | Segundo apellido | Agregado en v2 |
| `sexo` | ENUM('M','F','NO_INDICA') | NN | `'NO_INDICA'` | Sexo | — |
| `estado_civil` | ENUM('SOLTERO','CASADO','UNIDO','DIVORCIADO','VIUDO','NO_INDICA') | NN | `'NO_INDICA'` | Estado civil | — |
| `email` | VARCHAR(120) | NULL | NULL | Correo del cliente | Formato de correo |
| `telefono` | VARCHAR(20) | NULL | NULL | Teléfono | — |
| `fecha_nacimiento` | DATE | NULL | NULL | Fecha de nacimiento | Debe ser anterior a la fecha actual |
| `provincia_id` | INT | NN | — | Provincia de residencia | FK → `provincias.id` (`fk_cliente_provincia`) |
| `distrito_id` | INT | NN | — | Distrito de residencia | FK → `distritos.id` (`fk_cliente_distrito`); coherente con `provincia_id` |
| `corregimiento_id` | INT | NN | — | Corregimiento de residencia | FK → `corregimientos.id` (`fk_cliente_corregimiento`); coherente con `distrito_id` |
| `direccion` | VARCHAR(200) | NULL | NULL | Dirección física | — |
| `informacion_laboral` | VARCHAR(200) | NULL | NULL | Ocupación / empleador | — |
| `ingresos` | DECIMAL(12,2) | NULL | NULL | Ingresos mensuales declarados | ≥ 0 |
| `referencias` | VARCHAR(300) | NULL | NULL | Referencias personales o comerciales | — |
| `estado` | ENUM('ACTIVO','INACTIVO','EN_MORA') | NN | `'ACTIVO'` | Estado del cliente | `EN_MORA` se usa en reportes y KPIs (`PrestamoDAO.vb:491-493`) |
| `fecha_registro` | DATETIME | NN | `CURRENT_TIMESTAMP` | Auditoría de registro | — |

## 3. `productos_financieros`

| Campo | Tipo | Nulo | Default | Descripción | Regla / validación |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `id` | INT AUTO_INCREMENT | NN | — | Identificador del producto | PK |
| `nombre` | VARCHAR(80) | NN | — | Nombre comercial | UK `uq_producto_nombre` |
| `descripcion` | VARCHAR(250) | NULL | NULL | Descripción del producto | — |
| `monto_minimo` | DECIMAL(12,2) | NN | `0.00` | Monto mínimo financiable | ≤ `monto_maximo` |
| `monto_maximo` | DECIMAL(12,2) | NN | `0.00` | Monto máximo financiable | ≥ `monto_minimo` |
| `tasa_base` | DECIMAL(6,2) | NN | `0.00` | Tasa anual base en % | ≥ 0 |
| `plazo_minimo` | INT | NN | `1` | Plazo mínimo en meses | ≥ 1 |
| `plazo_maximo` | INT | NN | `600` | Plazo máximo en meses | ≤ 600 (`MetodoCalculoPrestamo.MaximoMesesPlazo`) |
| `comision_fija` | DECIMAL(12,2) | NN | `0.00` | Comisión fija | Agregada en v3; ≥ 0 |
| `comision_porcentaje` | DECIMAL(6,2) | NN | `0.00` | Comisión porcentual sobre el monto | Agregada en v4; v4 la fija en `1.50` para «Prestamo comercial» |
| `gastos_fijos` | DECIMAL(12,2) | NN | `0.00` | Gastos fijos del producto | Agregado en v3; ≥ 0 |
| `metodo_calculo` | VARCHAR(40) | NN | `'MetodoFrances'` | Estrategia de cálculo por defecto | Agregado en v3; debe ser una clave registrada: `MetodoFrances`, `MetodoAleman`, `MetodoAmericano`, `InteresSimple`, `InteresCompuesto` |
| `estado` | ENUM('ACTIVO','INACTIVO') | NN | `'ACTIVO'` | Disponibilidad del producto | — |

## 4. `solicitudes_prestamo`

| Campo | Tipo | Nulo | Default | Descripción | Regla / validación |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `id` | INT AUTO_INCREMENT | NN | — | Identificador de la solicitud | PK |
| `cliente_id` | INT | NN | — | Cliente solicitante | FK → `clientes.id` (`fk_solicitud_cliente`) |
| `producto_financiero_id` | INT | NN | — | Producto solicitado | FK → `productos_financieros.id` (`fk_solicitud_producto`) |
| `usuario_id` | INT | NN | — | Oficial que registra | FK → `usuarios.id` (`fk_solicitud_usuario`) |
| `monto_solicitado` | DECIMAL(12,2) | NN | — | Monto pedido | > 0; dentro del rango del producto |
| `monto_aprobado` | DECIMAL(12,2) | NULL | NULL | Monto autorizado | Agregado en v2; v2 lo copia de `monto_solicitado` cuando estado APROBADO/FORMALIZADO y está NULL |
| `plazo` | INT | NN | — | Plazo en meses | 1–600 y múltiplo de la periodicidad |
| `tasa_interes` | DECIMAL(6,2) | NN | — | Tasa anual en % | > 0 |
| `tipo_tasa` | ENUM('FIJA','VARIABLE') | NN | `'FIJA'` | Tipo de tasa | Agregado en v2 |
| `comision` | DECIMAL(12,2) | NN | `0.00` | Comisión cobrada | Agregado en v2; ≥ 0 |
| `gastos_asociados` | DECIMAL(12,2) | NN | `0.00` | Gastos cobrados | Agregado en v2; ≥ 0 |
| `periodicidad` | ENUM('MENSUAL','BIMESTRAL','TRIMESTRAL','SEMESTRAL','ANUAL') | NN | `'MENSUAL'` | Frecuencia de pago | Meses por periodo: 1, 2, 3, 6, 12 |
| `metodo_calculo` | VARCHAR(40) | NN | — | Método simulado | Debe ser válido en `MetodoCalculoPrestamo` |
| `tasa_efectiva` | DECIMAL(8,4) | NULL | NULL | TIE anual en % calculada al aprobar | Agregada en v3; `CalculadoraTIE.Calcular` |
| `costo_total` | DECIMAL(12,2) | NULL | NULL | Intereses + comisión + gastos | Agregado en v3; ≥ 0 |
| `estado` | ENUM('SOLICITUD','EN_EVALUACION','APROBADO','RECHAZADO','FORMALIZADO') | NN | `'SOLICITUD'` | Estado del trámite | Solo APROBADO/FORMALIZADO pueden derivar en préstamo |
| `fecha_solicitud` | DATETIME | NN | `CURRENT_TIMESTAMP` | Auditoría de entrada | — |
| `fecha_decision` | DATETIME | NULL | NULL | Auditoría de aprobación/rechazo | Se llena al decidir |
| `observacion` | VARCHAR(250) | NULL | NULL | Notas del oficial | — |

## 5. `prestamos`

| Campo | Tipo | Nulo | Default | Descripción | Regla / validación |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `id` | INT AUTO_INCREMENT | NN | — | Identificador del préstamo | PK |
| `numero_prestamo` | VARCHAR(20) | NN | — | Número de contrato visible | UK `uq_prestamo_numero`; `PRST-` + 6 dígitos en `Refinanciar` |
| `cliente_id` | INT | NN | — | Titular | FK → `clientes.id` (`fk_prestamo_cliente`) |
| `producto_financiero_id` | INT | NN | — | Producto originante | FK → `productos_financieros.id` (`fk_prestamo_producto`) |
| `solicitud_id` | INT | NULL | NULL | Solicitud de origen | FK → `solicitudes_prestamo.id` (`fk_prestamo_solicitud`); 0 o 1 por préstamo |
| `usuario_id` | INT | NN | — | Usuario gestor | FK → `usuarios.id` (`fk_prestamo_usuario`) |
| `fecha_solicitud` | DATE | NN | — | Fecha de solicitud | v2 la agregaba NULL; en el esquema final es NN |
| `fecha_aprobacion` | DATE | NULL | NULL | Fecha de aprobación | ≤ `fecha_desembolso` |
| `fecha_desembolso` | DATE | NULL | NULL | Fecha de entrega | `Desembolsar` exige ≤ hoy y ≥ `fecha_aprobacion` (PrestamoDAO.vb:153-167) |
| `monto_solicitado` | DECIMAL(12,2) | NN | — | Monto original pedido | > 0 |
| `monto_aprobado` | DECIMAL(12,2) | NN | — | Monto aprobado | > 0; base del cálculo |
| `monto` | DECIMAL(12,2) | NN | — | Capital desembolsado | `Desembolsar` lo iguala a `monto_aprobado` |
| `tasa_interes` | DECIMAL(6,2) | NN | — | Tasa anual en % | > 0 |
| `tipo_tasa` | ENUM('FIJA','VARIABLE') | NN | `'FIJA'` | Tipo de tasa | Agregado en v2 |
| `plazo` | INT | NN | — | Plazo en meses | 1–600; múltiplo de la periodicidad |
| `periodicidad` | ENUM('MENSUAL','BIMESTRAL','TRIMESTRAL','SEMESTRAL','ANUAL') | NN | `'MENSUAL'` | Frecuencia de pago | Determina `cantidad_cuotas` y `periodos_por_anio` |
| `metodo_calculo` | VARCHAR(40) | NN | — | Estrategia usada | Validado por `EsMetodoValido` antes de desembolsar/refinanciar |
| `fecha_inicio` | DATE | NN | — | Inicio del devengo | `Desembolsar` la fija igual a `fecha_desembolso` |
| `fecha_primer_pago` | DATE | NN | — | Primer vencimiento | `FechaDeCuota(1) = fecha_inicio.AddMonths(meses_por_periodo)` |
| `cantidad_cuotas` | INT | NN | — | Número de cuotas | `plazo / meses_por_periodo` |
| `comision` | DECIMAL(12,2) | NN | `0.00` | Comisión cobrada | ≥ 0 |
| `gastos_asociados` | DECIMAL(12,2) | NN | `0.00` | Gastos cobrados | ≥ 0 |
| `monto_neto` | DECIMAL(12,2) | NN | `0.00` | Desembolso neto entregado | v3; `monto_aprobado - comision - gastos_asociados`; debe ser > 0 |
| `tasa_efectiva` | DECIMAL(8,4) | NULL | NULL | TIE anual en % | v3; TIR por bisección sobre el flujo de cuotas |
| `costo_total` | DECIMAL(12,2) | NN | `0.00` | Costo financiero sin capital | v3; `GREATEST(total_pagar + comision + gastos - monto_aprobado, 0)` |
| `total_pagar` | DECIMAL(12,2) | NN | — | Suma de cuotas programadas | `Σ cuotas.monto_cuota` |
| `saldo_pendiente` | DECIMAL(12,2) | NN | — | Saldo global pendiente | Al desembolso = `total_pagar`; se reduce con pagos |
| `saldo_capital` | DECIMAL(12,2) | NN | `0.00` | Capital insoluto | v3; al desembolso = `monto_aprobado`; 0 en PAGADO/CANCELADO/REFINANCIADO |
| `estado` | ENUM('SOLICITUD','EN_EVALUACION','APROBADO','RECHAZADO','DESEMBOLSADO','VIGENTE','EN_MORA','CANCELADO','PAGADO','REFINANCIADO') | NN | `'SOLICITUD'` | Estado del contrato | `Desembolsar` exige APROBADO; `Refinanciar` exige VIGENTE o EN_MORA |
| `fecha_cancelacion` | DATE | NULL | NULL | Fecha de cancelación anticipada | Agregada en v5; se usa con `pagos.tipo_pago = 'CANCELACION'` |
| `fecha_creacion` | DATETIME | NN | `CURRENT_TIMESTAMP` | Auditoría de creación | Usada para ordenar listados (`ORDER BY pr.fecha_creacion DESC`) |

## 6. `cuotas`

| Campo | Tipo | Nulo | Default | Descripción | Regla / validación |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `id` | INT AUTO_INCREMENT | NN | — | Identificador de la cuota | PK |
| `prestamo_id` | INT | NN | — | Préstamo amortizado | FK → `prestamos.id` (`fk_cuota_prestamo`), ON DELETE/UPDATE CASCADE |
| `numero_cuota` | INT | NN | — | Correlativo dentro del préstamo | UK compuesta `uq_cuota_prestamo_numero (prestamo_id, numero_cuota)`; 1..`cantidad_cuotas` |
| `fecha_vencimiento` | DATE | NN | — | Fecha límite de pago | `fecha_inicio + numero_cuota * meses_por_periodo` |
| `monto_cuota` | DECIMAL(12,2) | NN | — | Cuota a pagar | `interes + capital`; en la última cuota puede diferir de la referencia por ajuste de redondeo |
| `interes` | DECIMAL(12,2) | NN | — | Porción de intereses | Según el método seleccionado |
| `capital` | DECIMAL(12,2) | NN | — | Abono a capital | `Σ capital = monto_aprobado` al terminar el plan |
| `saldo_programado` | DECIMAL(12,2) | NN | — | Saldo después de la cuota | `saldo_anterior - capital`; la última debe ser `0.00` |
| `estado` | ENUM('PENDIENTE','PAGADA','VENCIDA','REFINANCIADA','CANCELADA') | NN | `'PENDIENTE'` | Estado de la cuota | `CANCELADA` agregada en v5; `REFINANCIADA` la asigna `Refinanciar`; `VENCIDA` cuando `fecha_vencimiento < CURDATE()` y sigue sin pagar |

## 7. `pagos`

| Campo | Tipo | Nulo | Default | Descripción | Regla / validación |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `id` | INT AUTO_INCREMENT | NN | — | Identificador del pago | PK |
| `prestamo_id` | INT | NN | — | Préstamo abonado | FK → `prestamos.id` (`fk_pago_prestamo`) |
| `usuario_id` | INT | NN | — | Cajero que registra | FK → `usuarios.id` (`fk_pago_usuario`) |
| `numero_cuota` | INT | NULL | NULL | Cuota afectada | NULL en abonos globales o cancelaciones |
| `monto` | DECIMAL(12,2) | NN | — | Total recibido | Debe corresponderse con `interes + capital + mora + otros_cargos` |
| `interes` | DECIMAL(12,2) | NN | `0.00` | Intereses pagados | ≥ 0 |
| `capital` | DECIMAL(12,2) | NN | `0.00` | Capital amortizado | ≥ 0; reduce `saldo_capital` |
| `mora` | DECIMAL(12,2) | NN | `0.00` | Interés de mora | Agregada en v2; ≥ 0 |
| `otros_cargos` | DECIMAL(12,2) | NN | `0.00` | Cargos adicionales | Agregado en v2; ≥ 0 |
| `saldo_posterior` | DECIMAL(12,2) | NN | `0.00` | Saldo tras el pago | ≥ 0; se usa en estados de cuenta |
| `metodo_pago` | ENUM('EFECTIVO','TRANSFERENCIA','TARJETA','DEPOSITO') | NN | `'EFECTIVO'` | Instrumento de pago | — |
| `tipo_pago` | ENUM('CUOTA','ANTICIPO','CANCELACION') | NN | `'CUOTA'` | Naturaleza del abono | Agregado en v5; `CANCELACION` coherente con `prestamos.fecha_cancelacion` |
| `fecha_pago` | DATETIME | NN | `CURRENT_TIMESTAMP` | Auditoría del pago | Indexada (`ix_pago_fecha`) para reportes por período |
| `observacion` | VARCHAR(200) | NULL | NULL | Nota de caja | — |

## 8. `auditoria_operaciones`

| Campo | Tipo | Nulo | Default | Descripción | Regla / validación |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `id` | INT AUTO_INCREMENT | NN | — | Identificador del evento | PK |
| `usuario_id` | INT | NULL | NULL | Usuario que ejecuta | FK → `usuarios.id` (`fk_auditoria_usuario`); NULL para procesos del sistema |
| `entidad` | VARCHAR(60) | NN | — | Entidad afectada | Ej.: `CLIENTE`, `PRESTAMO`, `PAGO`, `BASE_DATOS` |
| `entidad_id` | INT | NULL | NULL | Identificador de la entidad | Referencia lógica: no tiene FK porque la entidad varía |
| `accion` | VARCHAR(60) | NN | — | Operación realizada | Ej.: `CARGA_INICIAL`, `DESEMBOLSO`, `PAGO` |
| `detalle` | VARCHAR(500) | NULL | NULL | Descripción libre del evento | No debe contener datos sensibles como claves |
| `fecha_operacion` | DATETIME | NN | `CURRENT_TIMESTAMP` | Auditoría del evento | Indexada (`ix_auditoria_fecha`) |

---

## 9. Tablas de apoyo (completan el esquema)

### `provincias`

| Campo | Tipo | Nulo | Default | Descripción | Regla / validación |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `id` | INT AUTO_INCREMENT | NN | — | Identificador | PK; catálogo precargado con 14 provincias |
| `nombre` | VARCHAR(80) | NN | — | Nombre de la provincia | UK `uq_provincia_nombre` |

### `distritos`

| Campo | Tipo | Nulo | Default | Descripción | Regla / validación |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `id` | INT AUTO_INCREMENT | NN | — | Identificador | PK |
| `provincia_id` | INT | NN | — | Provincia contenedora | FK → `provincias.id`; CASCADE en DELETE/UPDATE |
| `nombre` | VARCHAR(80) | NN | — | Nombre del distrito | UK compuesta con `provincia_id` |

### `corregimientos`

| Campo | Tipo | Nulo | Default | Descripción | Regla / validación |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `id` | INT AUTO_INCREMENT | NN | — | Identificador | PK |
| `distrito_id` | INT | NN | — | Distrito contenedor | FK → `distritos.id`; CASCADE en DELETE/UPDATE |
| `nombre` | VARCHAR(100) | NN | — | Nombre del corregimiento | UK compuesta con `distrito_id` |

### `tasas`

| Campo | Tipo | Nulo | Default | Descripción | Regla / validación |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `id` | INT AUTO_INCREMENT | NN | — | Identificador | PK |
| `producto_financiero_id` | INT | NN | — | Producto al que aplica | FK → `productos_financieros.id` (`fk_tasas_producto`) |
| `tipo_tasa` | ENUM('FIJA','VARIABLE') | NN | `'FIJA'` | Tipo de tasa | — |
| `porcentaje` | DECIMAL(6,2) | NN | — | Tasa anual en % | > 0 |
| `vigencia_desde` | DATE | NN | — | Inicio de vigencia | — |
| `vigencia_hasta` | DATE | NULL | NULL | Fin de vigencia | Si se llena, debe ser ≥ `vigencia_desde` |
| `estado` | ENUM('ACTIVA','INACTIVA') | NN | `'ACTIVA'` | Vigencia activa | Solo tasas ACTIVA deben usarse en nuevas solicitudes |
