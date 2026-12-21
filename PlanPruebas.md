# Plan de pruebas - FINATECH

Este plan cubre la version 5: TIE y costo total, comision porcentual por
producto, saldo de capital, mora del 2 % mensual, integridad de la tabla de
amortizacion, refinanciamiento sin capitalizar intereses, abono anticipado,
cancelacion anticipada, metodos registrados por atributos/reflexion y
endurecimiento de seguridad (PBKDF2, autorizacion en servidor y archivos
bloqueados). Se ejecuta sobre una base creada con
`Database/empresa_financiera.sql` o actualizada con `Database/migracion_v2.sql`,
`migracion_v3.sql`, `migracion_v4.sql` y `migracion_v5.sql`.

## 1. Preparacion

1. Ejecutar el script de base de datos en MySQL. Para una base existente, ejecutar `Database/migracion_v2.sql`, `migracion_v3.sql`, `migracion_v4.sql` y `migracion_v5.sql`; para agregar un prestamo pendiente de desembolso sin borrar datos, ejecutar `Database/datos_prueba_desembolso.sql`. Para evidencia de los cinco metodos en una copia aislada, ejecutar `Database/datos_prueba_evidencia_metodos.sql`.
2. Abrir la solucion en Visual Studio y ejecutar con IIS Express.
3. Iniciar sesion con distintos roles: `admin`, `oficial`, `cajero`, `consulta`.
4. Verificar que cada rol ve solo las acciones permitidas.

## 2. Clientes

| # | Caso | Pasos | Resultado esperado |
| --- | --- | --- | --- |
| C-01 | Cedula valida con guiones | Registrar cliente con `8-123-4567` | Se guarda y se muestra el nombre completo |
| C-02 | Cedula valida sin guiones | Registrar cliente con `81234567` | Se guarda correctamente |
| C-03 | Cedula con letras | Escribir `PE-1234-5678` | El campo solo acepta digitos y guiones; el servidor rechaza el valor |
| C-04 | Cedula mayor a 15 caracteres | Pegar `1234-5678-9012-3456` | Se recorta o se rechaza; nunca supera 15 caracteres |
| C-05 | Cuatro campos del nombre | Dejar vacio el segundo nombre y segundo apellido | Se guarda; la grilla muestra el nombre completo sin dobles espacios |
| C-06 | Primer nombre obligatorio | Dejar vacio el primer nombre | Mensaje de error y no se guarda |
| C-07 | Segundo nombre invalido | Escribir `A` en segundo nombre | Mensaje: debe tener entre 2 y 30 caracteres |
| C-08 | Solo letras | Escribir `Maria123` en un nombre | Se limpian los digitos mientras se escribe |
| C-09 | Ingresos con notacion cientifica | Intentar escribir `1e5`, `+100` o `-50` en ingresos | Las teclas `e`, `E`, `+` y `-` no ingresan caracteres |
| C-10 | Limite de ingresos | Escribir `1000000000` | Mensaje: debe estar entre 0.00 y 999,999,999.99 |
| C-11 | Edicion | Editar un cliente y cambiar el segundo apellido | Se actualiza y la grilla refleja el cambio |

## 3. Solicitudes y aprobacion

| # | Caso | Pasos | Resultado esperado |
| --- | --- | --- | --- |
| S-01 | Registrar solicitud | Cliente, producto, monto, plazo, tasa y tipo de tasa `FIJA` | Se guarda en estado `SOLICITUD` con fecha de solicitud visible |
| S-02 | Tipo de tasa variable | Registrar con tipo `VARIABLE` | La grilla muestra `VARIABLE` |
| S-03 | Evaluar | Pulsar **Evaluar** sobre una solicitud `SOLICITUD` | Pasa a `EN_EVALUACION`; la fecha de decision no se sobrescribe |
| S-04 | Abrir aprobacion | Pulsar **Aprobar** sobre una solicitud `EN_EVALUACION` | Se abre el panel con monto solicitado, comision porcentual calculada, gastos sugeridos y neto calculado |
| S-05 | Monto aprobado mayor al solicitado | Escribir un monto mayor | Mensaje de error y no se aprueba |
| S-06 | Comision automatica y gastos fijos | Aprobar 10,000 con un producto de comision 1.50% y gastos 75 | Comision bloqueada 150.00, neto 9,775.00 y se guardan TIE y costo total |
| S-06a | Recalculo por monto | Cambiar monto aprobado de 10,000 a 8,000 | Comision pasa a 120.00 y neto a 7,805.00 sin recargar |
| S-06b | Gastos editables | Cambiar gastos de 75 a 100 y escribir justificacion | Neto baja a 7,780.00 y la aprobacion se guarda con la observacion |
| S-06c | Gasto sin justificacion | Cambiar gastos y dejar observacion vacia | Mensaje de error: debe justificar los gastos modificados |
| S-06d | Comision manipulada | Enviar otro valor en el campo bloqueado | El servidor recalcula 1.50% y guarda 120.00 |
| S-07 | Producto con cargos excesivos | Intentar guardar un producto cuya comision porcentual sobre el monto maximo mas gastos iguala o supera el monto maximo | `ProductoBLL` rechaza la configuracion |
| S-08 | Aprobacion valida | Confirmar aprobacion | Estado `APROBADO`; el mensaje muestra el neto y la grilla muestra monto aprobado, TIE, costo total, comision y gastos |
| S-09 | Formalizar | Pulsar **Formalizar** sobre una solicitud `APROBADO` | Se crea el prestamo en estado `APROBADO`, sin cuotas y con fecha de desembolso pendiente |
| S-10 | Rechazar | Pulsar **Rechazar** sobre `EN_EVALUACION` o `APROBADO` | Estado `RECHAZADO` y fecha de decision |
| S-11 | Plazo no divisible por la periodicidad | Registrar una solicitud con plazo 15 meses y periodicidad anual | Mensaje de error: el plazo debe ser multiplo de 12 meses; no se guarda |
| S-12 | Plazo divisible por la periodicidad | Registrar una solicitud con plazo 12 meses y periodicidad trimestral | Se guarda; el resumen de aprobacion muestra `Plazo: 12 meses (4 cuotas)` |
| S-13 | Periodicidad mensual | Registrar cualquier plazo entero en meses | Se acepta cualquier valor entre 1 y 600 meses |

## 4. Prestamos y desembolso

| # | Caso | Pasos | Resultado esperado |
| --- | --- | --- | --- |
| P-01 | Filtro por estado | Seleccionar `APROBADO` | Solo se listan prestamos pendientes de desembolso |
| P-02 | Ver detalle | Pulsar **Ver detalle** | Se muestran monto solicitado, monto aprobado, tipo de tasa, comision, gastos, neto, TIE, costo total y capital pendiente; tasa y TIE llevan `%` sin `B/.` |
| P-03 | Desembolsar | Pulsar **Desembolsar** en un prestamo `APROBADO` e indicar la fecha de hoy | El prestamo pasa a `VIGENTE`, se registra la fecha, se guardan neto/TIE/costo/saldo de capital y se generan las cuotas |
| P-04 | Fecha futura | Indicar una fecha posterior a hoy | Mensaje de error y no se desembolsa |
| P-05 | Fecha anterior a la aprobacion | Indicar una fecha previa a la fecha de aprobacion | Mensaje de error y no se desembolsa |
| P-06 | Neto del desembolso | Aprobar 14,500 con un producto de comision 1.50% y gastos 75 | El panel muestra comision 217.50, neto 14,207.50 y el mensaje confirma ese neto |
| P-06b | TIE y costo total | Desembolsar un prestamo con cargos configurados | TIE y costo total coinciden con `CalculadoraTIE` y quedan visibles en la grilla |
| P-10 | Neto persistido | Ver detalle despues del desembolso | El neto mostrado coincide con `prestamos.monto_neto` y con el mensaje de aprobacion |
| P-07 | Doble desembolso | Intentar desembolsar dos veces el mismo prestamo | El segundo intento se rechaza porque el estado ya no es `APROBADO` |
| P-08 | Pago antes del desembolso | Buscar el prestamo `APROBADO` en `Pagos.aspx` | Se muestra aviso y no aparece el formulario de pago |
| P-09 | Plazo en meses y cuotas | Ver el detalle de un prestamo con plazo 12 y periodicidad trimestral | Se muestra `Plazo: 12 meses (4 cuotas)` |

## 5. Pagos

| # | Caso | Pasos | Resultado esperado |
| --- | --- | --- | --- |
| G-01 | Prestamo vigente | Buscar `PRST-000001` | Se muestran montos, tipo de tasa, fechas y saldo |
| G-02 | Historial con otros cargos | Revisar la grilla de pagos | La columna `Otros cargos` aparece |
| G-03 | Cuotas disponibles | Buscar `PRST-000002` | El selector solo lista cuotas `PENDIENTE` o `VENCIDA`, en orden ascendente, con la cuota #1 preseleccionada |
| G-04 | Campos bloqueados | Intentar escribir en monto de cuota, interes, capital, vencimiento, mora o total | Los campos no permiten edicion (`ReadOnly`) |
| G-05 | Mora automatica | Seleccionar una cuota vencida 30 dias con monto 888.49 y otra futura | La vencida muestra 17.77 (2 % mensual proporcional); la futura muestra `0.00` |
| G-06 | Otros cargos | Escribir `10.00` en otros cargos | El total se recalcula como cuota + mora + otros cargos; un valor negativo se rechaza |
| G-07 | Pago valido | Registrar el pago de la primera cuota | La cuota queda `PAGADA`, se inserta el pago y baja el saldo; la cuota desaparece del selector |
| G-08 | Orden de cuotas | Intentar pagar la cuota #5 dejando la #2 pendiente | El servidor rechaza con el mensaje que indica pagar primero la cuota #2 |
| G-09 | Doble cobro | Reintentar el pago de una cuota ya pagada | Se rechaza y no se genera otro registro en `pagos` |
| G-10 | Transaccion completa | Registrar un pago y revisar `pagos`, `cuotas` y `prestamos` | `monto`, `interes`, `capital`, `mora`, `otros_cargos` y `saldo_posterior` quedan correctos; la cuota queda `PAGADA` y el prestamo actualiza saldo total, `saldo_capital` y estado |
| G-11 | Cierre del prestamo | Crear un prestamo de 2 cuotas y pagar ambas | El saldo total y el capital quedan en `0.00`; el prestamo pasa a `PAGADO` |
| G-12 | De EN_MORA a VIGENTE | Pagar la ultima cuota vencida de un prestamo que aun tiene cuotas futuras | El estado del prestamo vuelve a `VIGENTE` |
| G-13 | Prestamo cancelado | Buscar un prestamo `PAGADO` o `CANCELADO` (por ejemplo `PRST-000003`) | Se oculta el formulario y se explica que no admite mas pagos |
| G-14 | Tabla incompleta | Intentar pagar un prestamo cuya cantidad de cuotas no coincide con `prestamos.cantidad_cuotas` | El cobro se revierte con mensaje de integridad; no se inserta el pago |
| G-15 | Refinanciar | Refinanciar el capital pendiente de un prestamo sin intereses vencidos | Se crea otro prestamo por `saldo_capital`; las cuotas origen quedan `REFINANCIADA` y el prestamo anterior queda `REFINANCIADO`, no `CANCELADO` |

## 6. Anticipos y cancelacion anticipada

| # | Caso | Pasos | Resultado esperado |
| --- | --- | --- | --- |
| AN-01 | Vista previa | Buscar un prestamo `VIGENTE`, escribir `500.00` y pulsar **Ver preview** | Se muestran interes devengado, capital abonado, nuevo capital, nuevas cuotas y ahorro estimado |
| AN-02 | Anticipo reduce plazo | Registrar `1000.00` con modo **Reducir plazo** | Se inserta `tipo_pago = 'ANTICIPO'`, baja `saldo_capital`, se regeneran menos cuotas y se registra `PAGO_ANTICIPADO` |
| AN-03 | Anticipo reduce cuota | Registrar `1000.00` con modo **Reducir cuota** | Se conserva la cantidad de cuotas pendientes, baja la cuota y baja el total futuro |
| AN-04 | Monto insuficiente | Registrar un monto menor al interes devengado | Se rechaza con el mensaje que indica el minimo; no se inserta pago |
| AN-05 | Monto mayor al capital | Registrar un monto mayor al saldo de capital | Se recomienda usar cancelacion anticipada; no se inserta pago |
| AN-06 | Cuotas vencidas | Registrar anticipo en un prestamo con cuotas `VENCIDA` | Se rechaza; primero deben cobrarse las vencidas |
| AN-07 | Anticipo sin permiso | Entrar como `consulta` e intentar enviar el boton | El servidor rechaza la accion y no modifica datos |
| CA-01 | Preview de cancelacion | Buscar un prestamo activo y revisar el panel | El total coincide con `saldo_capital + interes devengado + mora vencida` |
| CA-02 | Cancelacion total | Pulsar **Cancelar anticipadamente** y confirmar | Se inserta `tipo_pago = 'CANCELACION'`, cuotas `CANCELADA`, saldos en cero, `fecha_cancelacion` y estado `CANCELADO` |
| CA-03 | Cancelacion desde grilla | Pulsar **Cancelar** en `Prestamos.aspx` | Aparece el modal de confirmacion; al confirmar se cancela y la grilla refleja el estado |
| CA-04 | Doble cancelacion | Repetir la cancelacion sobre el mismo prestamo | Se rechaza porque el estado ya es `CANCELADO`; no se inserta otro pago |
| CA-05 | Cancelacion sin permiso | Como `consulta`, enviar un POST de cancelacion | El servidor rechaza la accion y no modifica datos |

## 7. Reportes

| # | Caso | Pasos | Resultado esperado |
| --- | --- | --- | --- |
| R-01 | Listado de clientes | Elegir **Listado de clientes** y generar | Se listan los clientes con nombre completo, contacto, ubicacion e ingresos |
| R-02 | Amortizacion individual | Escribir `PRST-000001` y generar | Se muestran las cuotas con interes, capital, saldo y estado |
| R-03 | Amortizacion inexistente | Escribir `PRST-999999` | Grilla vacia con el mensaje de sin datos |
| R-04 | Estado de cuenta | Escribir la cedula de un cliente y pulsar **Generar** | La consulta se ejecuta bajo demanda; se muestran montos, tipo de tasa y fechas. No se emite ni programa automaticamente |
| R-05 | Pagos por periodo | Indicar un rango de fechas valido | Se listan los pagos del periodo con otros cargos |

## 8. Restricciones y seguridad

| # | Caso | Pasos | Resultado esperado |
| --- | --- | --- | --- |
| V-01 | Teclas no numericas | En cualquier monto, tasa o ingreso pulsar `e`, `E`, `+`, `-` | No se ingresa el caracter |
| V-02 | Pegado con caracteres invalidos | Pegar `1e5` en un monto | Se limpia a `15` o al valor numerico resultante |
| V-03 | Rol de consulta | Entrar como `consulta` | No ve botones de aprobar, desembolsar, pagar, registrar ni modificar clientes |
| V-04 | Acceso directo | Intentar abrir `Prestamos.aspx` sin sesion | Redirige al login |
| V-05 | Doble clic | Pulsar dos veces un boton de envio | Se procesa una sola vez |
| V-06 | POST directo sin permiso | Como `consulta`, enviar un POST manipulado a desembolso o a guardar cliente | El servidor rechaza la accion y no modifica datos |
| V-07 | Password PBKDF2 | Crear un usuario y revisar `usuarios.clave_hash` | El valor empieza con `PBKDF2$120000$` y no es texto plano |
| V-08 | Hash heredado | Iniciar sesion con un usuario semilla SHA-256 | Entra correctamente y su hash se reemplaza por PBKDF2 |
| V-09 | Archivos sensibles | Solicitar `/Database/empresa_financiera.sql` y `/DocumentacionProyecto.md` | IIS responde 404, no entrega el archivo |
| V-10 | Errores genericos | Provocar un fallo de conexion en login o tablero | No se muestra `ex.Message` ni la cadena de conexion |

## 9. Migracion

| # | Caso | Pasos | Resultado esperado |
| --- | --- | --- | --- |
| M-01 | Base nueva | Ejecutar `empresa_financiera.sql` | Se crean todas las columnas de v3/v4/v5 y la semilla con porcentaje de comision, TIE, costo total, saldo de capital, `tipo_pago`, `fecha_cancelacion`, el estado `CANCELADA` y tablas de cuotas completas |
| M-02 | Base existente | Ejecutar `migracion_v2.sql`, `migracion_v3.sql`, `migracion_v4.sql` y `migracion_v5.sql` sobre un respaldo | Se agregan columnas y se rellenan `comision_porcentaje`, `monto_neto`, `costo_total` y `saldo_capital` sin perder datos; aparecen `pagos.tipo_pago` y `prestamos.fecha_cancelacion` |
| M-03 | Repetir migracion | Ejecutar `migracion_v5.sql` dos veces | No hay errores ni se duplican columnas; `COLUMN_TYPE` de `cuotas.estado` incluye `CANCELADA` una sola vez |
| M-06 | Sin borrado | Revisar `migracion_v4.sql` y `migracion_v5.sql` antes de ejecutarlos | No contienen `DROP TABLE`, `DELETE`, `TRUNCATE` ni `DROP COLUMN` |
| M-04 | Nombres compuestos | Revisar clientes migrados | El primer apellido queda separado del segundo sin perder texto |
| M-05 | Tabla historica incompleta | Revisar un prestamo anterior con cuotas faltantes | La migracion no inventa cuotas; el cobro se bloquea hasta regenerar la tabla |

## 10. Evidencia de metodos y extensibilidad

| # | Caso | Pasos | Resultado esperado |
| --- | --- | --- | --- |
| E-01 | Semilla de evidencia | Ejecutar `Database/datos_prueba_evidencia_metodos.sql` en una copia aislada | Se insertan cinco prestamos de prueba sin borrar datos |
| E-02 | Comparacion manual | Ejecutar `Simulador.aspx` con P=10,000.00, tasa=12 %, plazo=12 meses, inicio 15/01/2026 y comparar | Cada cuota coincide con la columna manual de `Documentacion/EvidenciaMetodosCalculo.md`; diferencia <= 0.01 y PASS |
| E-03 | Consistencia de capital | Sumar la columna capital de cada tabla | Σ capital = 10,000.00 y saldo final = 0.00 |
| E-04 | TIE y costo total | Revisar TIE y costo total de los cinco prestamos | Coinciden con `CalculadoraTIE` y con la evidencia documentada |
| X-01 | Sexto metodo | Agregar temporalmente una clase con `MetodoCalculoAttribute` y recargar | Aparece en `Productos.aspx`, `Solicitudes.aspx` y `Simulador.aspx` sin editar esas paginas |
| X-02 | Metodo no apto para contrato | Marcar `AptoContrato = False` en el atributo de prueba | El producto rechaza el metodo y muestra `MotivoNoAptoContrato` |
