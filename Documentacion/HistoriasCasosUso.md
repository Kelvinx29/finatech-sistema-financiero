# Historias de usuario y casos de uso — FINATECH

## 1. Propósito

Este documento describe las necesidades funcionales del Sistema de Gestión para Empresas Financieras (FINATECH) desde la perspectiva de sus actores, y las transforma en historias de usuario verificables y casos de uso trazables con los requisitos `RF-01` a `RF-27`.

La implementación de referencia se encuentra en la raíz del repositorio `Proyecto_2`, desarrollada con ASP.NET Web Forms, VB.NET, .NET Framework 4.8 y MySQL.

## 2. Actores

| Actor | Descripción | Permisos principales |
|---|---|---|
| Administrador | Usuario con acceso total a la operación y a la configuración. | Clientes, solicitudes, préstamos, pagos, simulador, reportes, productos y usuarios. |
| Oficial de crédito | Usuario responsable de la gestión comercial y de la evaluación de crédito. | Clientes, solicitudes, simulador, préstamos, reportes y tablero. |
| Cajero | Usuario responsable de la recepción de pagos y movimientos de caja. | Préstamos en consulta, pagos, reportes y tablero. |
| Consulta | Usuario con acceso de lectura para seguimiento y análisis. | Clientes en consulta, simulador, préstamos en consulta, pagos en consulta, reportes y tablero. |
| Sistema | Actor interno que ejecuta validaciones, cálculos, auditoría y cambios de estado. | Cálculo de cuotas, mora, TIE, estados vencidos y registro de bitácora. |

## 3. Catálogo de historias de usuario

| ID | Historia | Actor principal | Requisitos | Caso de uso |
|---|---|---|---|---|
| HU-01 | Iniciar sesión y obtener acceso según el rol. | Todos | RF-24, RNF-01 | UC-01 |
| HU-02 | Registrar, editar, consultar y cambiar el estado de clientes. | Administrador, Oficial de crédito | RF-01, RF-02 | UC-02 |
| HU-03 | Administrar productos financieros y parámetros de cálculo. | Administrador | RF-03 | UC-03 |
| HU-04 | Registrar una solicitud de préstamo. | Oficial de crédito, Administrador | RF-04 | UC-04 |
| HU-05 | Evaluar, aprobar o rechazar una solicitud. | Oficial de crédito, Administrador | RF-05 | UC-05 |
| HU-06 | Formalizar una solicitud aprobada y generar el préstamo. | Oficial de crédito, Administrador | RF-06, RF-07 | UC-06 |
| HU-07 | Simular un préstamo y comparar métodos de amortización. | Oficial de crédito, Administrador, Consulta | RF-08, RF-09 | UC-07 |
| HU-08 | Desembolsar un préstamo aprobado. | Oficial de crédito, Administrador | RF-11 | UC-08 |
| HU-09 | Consultar préstamos, detalle, cuotas y estado de cuenta. | Todos | RF-21 | UC-09 |
| HU-10 | Registrar el pago de una cuota con cálculo de mora. | Cajero, Administrador | RF-12, RF-13, RF-14, RF-15, RF-20 | UC-10 |
| HU-11 | Registrar un pago anticipado a capital. | Cajero, Administrador | RF-16 | UC-11 |
| HU-12 | Cancelar anticipadamente un préstamo. | Cajero, Administrador | RF-17, RF-18 | UC-12 |
| HU-13 | Refinanciar un préstamo vigente. | Oficial de crédito, Administrador | RF-19 | UC-13 |
| HU-14 | Generar reportes operativos y financieros. | Todos | RF-22 | UC-14 |
| HU-15 | Administrar usuarios, claves, roles y estados. | Administrador | RF-23, RF-24 | UC-15 |
| HU-16 | Consultar el tablero con indicadores operativos. | Todos | RF-26 | UC-16 |
| HU-17 | Obtener trazabilidad de operaciones sensibles. | Administrador, Oficial de crédito | RF-25 | UC-17 |
| HU-18 | Extender el sistema con un nuevo método de cálculo. | Administrador técnico | RF-27 | UC-18 |

## 4. Historias detalladas

### HU-01 — Iniciar sesión y obtener acceso según el rol

**Como** usuario del sistema, **quiero** autenticarme con mi usuario y clave, **para** acceder únicamente a las funciones autorizadas para mi rol.

**Criterios de aceptación**

- CA-HU-01-1: El sistema valida las credenciales mediante `UsuarioBLL.Autenticar`.
- CA-HU-01-2: Una autenticación correcta crea `Session("UsuarioActual")` y redirige a `~/Default.aspx`.
- CA-HU-01-3: Una autenticación incorrecta o una cuenta inactiva muestra el mensaje `Usuario o clave incorrectos, o la cuenta se encuentra inactiva.`
- CA-HU-01-4: Las páginas protegidas redirigen a `~/Login.aspx` cuando no existe sesión activa.
- CA-HU-01-5: El acceso a menús y páginas respeta los roles definidos en `Site.master.vb` y en `ExigirRol`.

### HU-02 — Registrar, editar, consultar y cambiar el estado de clientes

**Como** oficial de crédito o administrador, **quiero** mantener la información de los clientes, **para** usar datos confiables en solicitudes, préstamos y reportes.

**Criterios de aceptación**

- CA-HU-02-1: El formulario permite registrar personas naturales o jurídicas con cédula, nombres, apellidos, sexo, estado civil, fecha de nacimiento, correo, teléfono e ingresos.
- CA-HU-02-2: Las listas de provincia, distrito y corregimiento se cargan de forma dependiente.
- CA-HU-02-3: El sistema impide registrar una cédula duplicada mediante `ClienteDAO.ExisteCedula`.
- CA-HU-02-4: La edición conserva el identificador del cliente y actualiza los campos modificados.
- CA-HU-02-5: El rol Consulta puede visualizar la información, pero no ve `pnlRegistro` ni `btnGuardar`.

### HU-03 — Administrar productos financieros y parámetros de cálculo

**Como** administrador, **quiero** configurar productos financieros, **para** definir tasas, plazos, comisiones, gastos y método de cálculo por defecto.

**Criterios de aceptación**

- CA-HU-03-1: La pantalla `Productos.aspx` permite crear, editar, activar y desactivar productos.
- CA-HU-03-2: Cada producto registra tasa, plazo mínimo y máximo, periodicidad, comisión, gastos y método de cálculo.
- CA-HU-03-3: El catálogo de métodos se obtiene desde `MetodoCalculoPrestamo.ListarOpcionesMetodo`.
- CA-HU-03-4: Los cambios de parámetros no alteran préstamos ya formalizados.

### HU-04 — Registrar una solicitud de préstamo

**Como** oficial de crédito, **quiero** registrar una solicitud asociada a un cliente y a un producto, **para** iniciar el proceso de evaluación crediticia.

**Criterios de aceptación**

- CA-HU-04-1: La solicitud requiere cliente, producto, monto, plazo, tasa, periodicidad y método de cálculo.
- CA-HU-04-2: El sistema valida que los datos numéricos sean positivos y que el plazo sea entero.
- CA-HU-04-3: La solicitud se crea con estado inicial `SOLICITADA`.
- CA-HU-04-4: La interfaz `Solicitudes.aspx` carga clientes, productos y métodos desde capa de negocio.
- CA-HU-04-5: La operación queda registrada en auditoría.

### HU-05 — Evaluar, aprobar o rechazar una solicitud

**Como** oficial de crédito, **quiero** aprobar o rechazar una solicitud, **para** determinar si puede continuar hacia la formalización.

**Criterios de aceptación**

- CA-HU-05-1: Solo las solicitudes en estado `SOLICITADA` pueden evaluarse.
- CA-HU-05-2: La aprobación requiere monto aprobado y tasa aprobada.
- CA-HU-05-3: El rechazo requiere una observación.
- CA-HU-05-4: Los cambios de estado quedan registrados con usuario, fecha y observación.
- CA-HU-05-5: El avaluador de resultados `ResultadoOperacion` informa éxito o error de forma consistente.

### HU-06 — Formalizar una solicitud aprobada y generar el préstamo

**Como** oficial de crédito, **quiero** formalizar una solicitud aprobada, **para** generar el préstamo, la tabla de amortización y sus cuotas pendientes.

**Criterios de aceptación**

- CA-HU-06-1: Solo una solicitud aprobada puede formalizarse.
- CA-HU-06-2: El sistema genera un número de préstamo con formato `PRST-AAAA-####`.
- CA-HU-06-3: Se calcula el neto desembolsado restando comisión y gastos asociados del monto aprobado.
- CA-HU-06-4: Se crea la tabla de amortización usando el método seleccionado.
- CA-HU-06-5: La solicitud pasa a estado `FORMALIZADA` y el préstamo queda en estado `APROBADO`.

### HU-07 — Simular un préstamo y comparar métodos de amortización

**Como** oficial de crédito, analista o usuario de consulta, **quiero** simular un préstamo, **para** comparar cuotas, costos financieros y TIE antes de registrar una solicitud.

**Criterios de aceptación**

- CA-HU-07-1: La simulación admite montos decimales positivos, tasa, plazo, periodicidad, fecha de inicio y método.
- CA-HU-07-2: `PrestamoBLL.ValidarSimulacion` valida los parámetros antes de calcular.
- CA-HU-07-3: La tabla de amortización respeta el redondeo comercial a dos decimales con `MidpointRounding.AwayFromZero`.
- CA-HU-07-4: La última cuota absorbe el residuo para que el saldo final sea `0.00`.
- CA-HU-07-5: `CalculadoraTIE` calcula la tasa efectiva interna usando TIR por bisección.
- CA-HU-07-6: Los resultados muestran neto desembolsado, total a pagar, costo total y TIE.

### HU-08 — Desembolsar un préstamo aprobado

**Como** oficial de crédito o administrador, **quiero** desembolsar un préstamo aprobado, **para** ponerlo en estado vigente e iniciar el cobro de cuotas.

**Criterios de aceptación**

- CA-HU-08-1: Solo se desembolsan préstamos en estado `APROBADO`.
- CA-HU-08-2: La operación registra fecha de desembolso, forma de pago y observación.
- CA-HU-08-3: El préstamo pasa a estado `VIGENTE`.
- CA-HU-08-4: Las cuotas asociadas quedan disponibles para cobro.
- CA-HU-08-5: La operación se registra en auditoría.

### HU-09 — Consultar préstamos, detalle, cuotas y estado de cuenta

**Como** usuario autorizado, **quiero** consultar préstamos y su detalle, **para** hacer seguimiento de saldos, cuotas y estado contractual.

**Criterios de aceptación**

- CA-HU-09-1: `Prestamos.aspx` permite filtrar por estado y cédula del cliente.
- CA-HU-09-2: La grilla muestra número de préstamo, cliente, producto, monto, saldo, estado y fecha de inicio.
- CA-HU-09-3: El detalle muestra solicitud, cliente, producto, tabla de amortización y pagos.
- CA-HU-09-4: Los comandos de fila `Detalle`, `Desembolso`, `Cuotas` y `Refinanciar` respetan el rol del usuario.
- CA-HU-09-5: Los roles sin permisos de escritura no pueden ejecutar acciones de cambio.

### HU-10 — Registrar el pago de una cuota con cálculo de mora

**Como** cajero o administrador, **quiero** registrar pagos de cuotas, **para** reducir el saldo del préstamo y mantener al día la cartera.

**Criterios de aceptación**

- CA-HU-10-1: La búsqueda de préstamo usa número de préstamo o cédula.
- CA-HU-10-2: Se pueden pagar cuotas `PENDIENTES` o `VENCIDAS`.
- CA-HU-10-3: La mora se calcula como `montoCuota * 0.02 * dias / 30`, redondeada a dos decimales.
- CA-HU-10-4: Antes del cobro se actualizan las cuotas vencidas mediante `ActualizarEstadosVencidos`.
- CA-HU-10-5: El pago distribuye intereses, mora y capital, actualiza saldo y marca la cuota como `PAGADA`.
- CA-HU-10-6: La operación se registra en `pagos` y en auditoría.

### HU-11 — Registrar un pago anticipado a capital

**Como** cajero o administrador, **quiero** aplicar un abono anticipado a capital, **para** reducir el saldo y los intereses futuros del préstamo.

**Criterios de aceptación**

- CA-HU-11-1: El sistema muestra una vista previa con saldo, interés cobrado, capital abonado y cuotas restantes.
- CA-HU-11-2: El monto del anticipo debe ser mayor que cero y no mayor que el saldo capital.
- CA-HU-11-3: La operación usa `ObtenerResumenAnticipo` y `RegistrarPagoAnticipado`.
- CA-HU-11-4: El pago se registra con `tipo_pago = 'ANTICIPO'`.
- CA-HU-11-5: La operación queda en auditoría.

### HU-12 — Cancelar anticipadamente un préstamo

**Como** cajero o administrador, **quiero** cancelar anticipadamente un préstamo, **para** liquidar totalmente la obligación antes del plazo pactado.

**Criterios de aceptación**

- CA-HU-12-1: El sistema calcula saldo capital, intereses proporcionales, comisión por cancelación y total a cancelar.
- CA-HU-12-2: El resumen se obtiene mediante `ObtenerResumenCancelacion`.
- CA-HU-12-3: La cancelación usa `CancelarAnticipadamente` y registra `tipo_pago = 'CANCELACION'`.
- CA-HU-12-4: El préstamo pasa a estado `CANCELADA` y guarda `fecha_cancelacion`.
- CA-HU-12-5: Las cuotas pendientes pasan a estado `CANCELADA`.

### HU-13 — Refinanciar un préstamo vigente

**Como** oficial de crédito o administrador, **quiero** refinanciar un préstamo vigente, **para** reestructurar plazos y cuotas del saldo pendiente.

**Criterios de aceptación**

- CA-HU-13-1: Solo se refinancian préstamos vigentes.
- CA-HU-13-2: El sistema calcula el saldo a refinanciar antes de generar el nuevo plan.
- CA-HU-13-3: El préstamo original pasa a estado `REFINANCIADO`.
- CA-HU-13-4: Se genera un nuevo préstamo y una nueva tabla de amortización.
- CA-HU-13-5: La operación se registra en auditoría y mantiene la trazabilidad del préstamo original.

### HU-14 — Generar reportes operativos y financieros

**Como** usuario autorizado, **quiero** generar reportes con filtros de fecha, cliente o préstamo, **para** analizar la operación de la financiera.

**Criterios de aceptación**

- CA-HU-14-1: `Reportes.aspx` ofrece las claves `VIGENTE`, `PAGADO`, `EN_MORA`, `SALDOS`, `PAGOS`, `ESTADO_CUENTA`, `METODOS`, `RESUMEN`, `VENCIDAS`, `CLIENTES` y `AMORTIZACION`.
- CA-HU-14-2: Los filtros de fecha se inicializan entre el primer día del mes y la fecha actual.
- CA-HU-14-3: Los reportes con rango de fechas validan que la fecha de inicio no sea posterior a la fecha final.
- CA-HU-14-4: El estado de cuenta requiere número de préstamo o cédula.
- CA-HU-14-5: Los resultados se muestran en grilla y pueden exportarse a Excel según el botón activo.

### HU-15 — Administrar usuarios, claves, roles y estados

**Como** administrador, **quiero** gestionar usuarios, **para** controlar quién puede acceder a cada función del sistema.

**Criterios de aceptación**

- CA-HU-15-1: Solo el rol `ADMINISTRADOR` puede acceder a `Usuarios.aspx`.
- CA-HU-15-2: La creación de usuarios valida que el usuario y la cédula no estén duplicados.
- CA-HU-15-3: La clave se almacena con PBKDF2-SHA256 mediante `SeguridadBLL`.
- CA-HU-15-4: Al editar un usuario, dejar la clave vacía conserva la clave actual.
- CA-HU-15-5: El sistema impide desactivar al usuario que tiene la sesión activa.

### HU-16 — Consultar el tablero con indicadores operativos

**Como** usuario autorizado, **quiero** ver indicadores resumidos al ingresar, **para** conocer rápidamente el estado de la cartera.

**Criterios de aceptación**

- CA-HU-16-1: `Default.aspx` consume `PrestamoBLL.KPIs()`.
- CA-HU-16-2: El tablero muestra `kpiPrestamos`, `kpiCartera`, `kpiMora`, `kpiClientes`, `kpiClientesMora`, `kpiOrigen` y `kpiPagosMes`.
- CA-HU-16-3: Si falla la consulta, se muestra el mensaje de error definido en `Default.aspx.vb`.
- CA-HU-16-4: El tablero respeta la autenticación y el rol del usuario.

### HU-17 — Obtener trazabilidad de operaciones sensibles

**Como** administrador u oficial de crédito, **quiero** consultar la auditoría, **para** verificar quién realizó cambios relevantes.

**Criterios de aceptación**

- CA-HU-17-1: `AuditoriaDAO.Registrar` guarda usuario, acción, tabla, identificador, fecha y detalle.
- CA-HU-17-2: La consulta de auditoría permite filtrar por usuario, tabla y rango de fechas.
- CA-HU-17-3: Las operaciones sensibles incluyen login, clientes, solicitudes, aprobación, formalización, desembolso, pagos, anticipos, cancelación, refinanciación y usuarios.
- CA-HU-17-4: La auditoría es de solo lectura desde la interfaz.

### HU-18 — Extender el sistema con un nuevo método de cálculo

**Como** administrador técnico, **quiero** agregar un nuevo método de amortización, **para** ampliar las opciones disponibles sin modificar la lógica de las páginas.

**Criterios de aceptación**

- CA-HU-18-1: La nueva clase hereda de `MetodoCalculoPrestamo`.
- CA-HU-18-2: La clase se decora con `MetodoCalculoAttribute`.
- CA-HU-18-3: El registro se descubre automáticamente por reflexión, con registro manual de respaldo si hiciera falta.
- CA-HU-18-4: El nuevo método aparece en `ddlMetodo` del simulador y en el catálogo de productos.
- CA-HU-18-5: El método respeta las reglas de redondeo y absorción del saldo final.

## 5. Especificación de casos de uso

| ID | Caso de uso | Actor | Precondición | Flujo principal | Postcondición | RF |
|---|---|---|---|---|---|---|
| UC-01 | Iniciar sesión | Todos | Usuario activo | Ingresar credenciales, validar, crear sesión y redirigir al tablero. | Sesión activa con rol. | RF-24 |
| UC-02 | Gestionar clientes | Administrador, Oficial de crédito | Sesión activa y rol autorizado | Buscar, registrar o editar cliente; validar cédula y ubicación; guardar. | Cliente actualizado. | RF-01, RF-02 |
| UC-03 | Gestionar productos | Administrador | Sesión activa como administrador | Crear o editar producto con tasas, comisiones, gastos y método. | Producto actualizado. | RF-03 |
| UC-04 | Registrar solicitud | Oficial de crédito, Administrador | Cliente y producto activos | Seleccionar cliente y producto, ingresar parámetros y guardar. | Solicitud `SOLICITADA`. | RF-04 |
| UC-05 | Evaluar solicitud | Oficial de crédito, Administrador | Solicitud `SOLICITADA` | Aprobar o rechazar, indicar montos u observación. | Solicitud aprobada o rechazada. | RF-05 |
| UC-06 | Formalizar solicitud | Oficial de crédito, Administrador | Solicitud aprobada | Generar préstamo, neto, amortización y cuotas. | Préstamo `APROBADO`. | RF-06, RF-07 |
| UC-07 | Simular préstamo | Oficial, Administrador, Consulta | Datos de simulación disponibles | Ingresar parámetros, validar, calcular cuotas y comparar métodos. | Resultado de simulación. | RF-08, RF-09 |
| UC-08 | Desembolsar préstamo | Oficial, Administrador | Préstamo `APROBADO` | Registrar fecha, forma de pago y observación. | Préstamo `VIGENTE`. | RF-11 |
| UC-09 | Consultar préstamos | Todos | Préstamos registrados | Filtrar, abrir detalle y revisar cuotas y pagos. | Información consultada. | RF-21 |
| UC-10 | Pagar cuota | Cajero, Administrador | Préstamo vigente con cuota cobrable | Buscar préstamo, seleccionar cuota, calcular mora y registrar pago. | Saldo y cuota actualizados. | RF-12 a RF-15, RF-20 |
| UC-11 | Abonar anticipadamente | Cajero, Administrador | Préstamo vigente | Ver resumen, confirmar monto y registrar anticipo. | Capital reducido. | RF-16 |
| UC-12 | Cancelar anticipadamente | Cajero, Administrador | Préstamo vigente | Calcular liquidación, confirmar y cancelar. | Préstamo `CANCELADA`. | RF-17, RF-18 |
| UC-13 | Refinanciar préstamo | Oficial, Administrador | Préstamo vigente | Calcular saldo, generar nuevo plan y cerrar préstamo original. | Préstamo `REFINANCIADO` y nuevo préstamo. | RF-19 |
| UC-14 | Generar reportes | Todos | Datos en base de datos | Seleccionar reporte, aplicar filtros y generar resultados. | Reporte mostrado o exportado. | RF-22 |
| UC-15 | Gestionar usuarios | Administrador | Sesión de administrador | Crear, editar, activar o desactivar usuario. | Usuario actualizado. | RF-23, RF-24 |
| UC-16 | Consultar tablero | Todos | Sesión activa | Cargar KPIs al abrir `Default.aspx`. | Indicadores visibles. | RF-26 |
| UC-17 | Consultar auditoría | Administrador, Oficial de crédito | Eventos registrados | Filtrar bitácora y revisar detalle. | Trazabilidad consultada. | RF-25 |
| UC-18 | Agregar método de cálculo | Administrador técnico | Acceso a código y base de datos | Crear clase, decorarla, implementar calculate y verificar catálogo. | Nuevo método disponible. | RF-27 |

## 6. Flujos alternos relevantes

| Caso de uso | Flujo alterno | Resultado esperado |
|---|---|---|
| UC-01 | Credenciales inválidas o cuenta inactiva. | Mensaje de error y permanencia en `Login.aspx`. |
| UC-02 | La cédula ya existe. | No se guarda el cliente y se informa el conflicto. |
| UC-04 | Parámetros numéricos inválidos. | `ResultadoOperacion.Exito = False` con mensaje de validación. |
| UC-05 | Se rechaza la solicitud. | Se exige observación y se conserva auditoría. |
| UC-07 | El plazo o monto supera los límites configurados. | `PrestamoBLL.ValidarSimulacion` bloquea el cálculo. |
| UC-08 | El préstamo no está `APROBADO`. | La operación se rechaza sin cambiar el estado. |
| UC-10 | La cuota está vencida. | Se calcula mora antes de registrar el pago. |
| UC-11 | El anticipo supera el saldo capital. | La vista previa no permite registrar el pago. |
| UC-12 | El préstamo tiene cuotas pagadas. | La liquidación considera únicamente el saldo pendiente. |
| UC-13 | El préstamo no está vigente. | La refinanciación se rechaza. |
| UC-15 | Se intenta desactivar el usuario en sesión. | Se muestra `No puede desactivar el usuario con el que inicio sesion.` |
| UC-18 | La clase no implementa los métodos requeridos. | El registro no se completa y el método no aparece en el catálogo. |

## 7. Trazabilidad resumida

| Requisito | Historias | Casos de uso |
|---|---|---|
| RF-01, RF-02 | HU-02 | UC-02 |
| RF-03 | HU-03 | UC-03 |
| RF-04 | HU-04 | UC-04 |
| RF-05, RF-06, RF-07 | HU-05, HU-06 | UC-05, UC-06 |
| RF-08, RF-09 | HU-07 | UC-07 |
| RF-11 | HU-08 | UC-08 |
| RF-12 a RF-15, RF-20 | HU-10 | UC-10 |
| RF-16 | HU-11 | UC-11 |
| RF-17, RF-18 | HU-12 | UC-12 |
| RF-19 | HU-13 | UC-13 |
| RF-21 | HU-09 | UC-09 |
| RF-22 | HU-14 | UC-14 |
| RF-23, RF-24 | HU-01, HU-15 | UC-01, UC-15 |
| RF-25 | HU-17 | UC-17 |
| RF-26 | HU-16 | UC-16 |
| RF-27 | HU-18 | UC-18 |
