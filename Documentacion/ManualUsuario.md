# Manual de usuario — FINATECH

## 1. Propósito

Este manual explica cómo utilizar el Sistema de Gestión para Empresas Financieras desde la interfaz web. Está dirigido a administradores, oficiales de crédito, cajeros y usuarios con perfil de consulta.

## 2. Acceso al sistema

1. Abra la dirección publicada de la aplicación.
2. En la pantalla de inicio de sesión, ingrese su usuario en `txtUsuario` y su clave en `txtClave`.
3. Haga clic en `btnIngresar`.
4. Si las credenciales son válidas y la cuenta está activa, el sistema lo dirige al tablero principal.

Si los datos son incorrectos o la cuenta está inactiva, aparecerá el mensaje:

`Usuario o clave incorrectos, o la cuenta se encuentra inactiva.`

Si ocurre un problema técnico, aparecerá:

`No fue posible iniciar sesion en este momento. Intente de nuevo o contacte al administrador.`

Para finalizar la sesión, utilice la opción de cierre de sesión disponible en el menú principal.

## 3. Perfiles y permisos

| Opción | Administrador | Oficial de crédito | Cajero | Consulta |
|---|---|---|---|---|
| Tablero principal | Sí | Sí | Sí | Sí |
| Clientes | Consulta y edición | Consulta y edición | No | Solo consulta |
| Productos | Sí | No | No | No |
| Solicitudes | Sí | Sí | No | No |
| Simulador | Sí | Sí | No | Sí |
| Préstamos | Sí | Sí | Sí | Sí |
| Pagos | Sí | Registro y consulta limitada | Sí | Solo consulta |
| Reportes | Sí | Sí | Sí | Sí |
| Usuarios | Sí | No | No | No |

El menú oculta automáticamente las opciones no autorizadas. Además, si un usuario intenta abrir una página sin permiso, el sistema lo redirige al inicio de sesión.

## 4. Tablero principal

Al ingresar, la página `Default.aspx` muestra los indicadores:

| Indicador | Control | Descripción |
|---|---|---|
| Préstamos | `kpiPrestamos` | Cantidad total de préstamos registrados. |
| Cartera | `kpiCartera` | Valor agregado de la cartera. |
| Mora | `kpiMora` | Valor o indicador de cuotas vencidas. |
| Clientes | `kpiClientes` | Cantidad total de clientes. |
| Clientes con mora | `kpiClientesMora` | Clientes con obligaciones vencidas. |
| Origen | `kpiOrigen` | Distribución según origen o producto. |
| Pagos del mes | `kpiPagosMes` | Pagos registrados en el mes vigente. |

Si el tablero no puede cargar, se muestra:

`No fue posible consultar la informacion del tablero. Verifique que el servidor de base de datos este activo o contacte al administrador.`

## 5. Gestión de clientes

La pantalla `Clientes.aspx` permite registrar, buscar, editar y cambiar el estado de los clientes.

### 5.1 Campos principales

- `ddlTipoPersona`: tipo de persona, natural o jurídica.
- `txtCedula`: cédula o identificación.
- `txtNombre`: primer nombre o razón social.
- `txtSegundoNombre`: segundo nombre.
- `txtApellidos`: primer apellido.
- `txtSegundoApellido`: segundo apellido.
- `ddlSexo`: sexo del cliente.
- `ddlEstadoCivil`: estado civil.
- `txtFechaNacimiento`: fecha de nacimiento o constitución.
- `txtEmail`: correo electrónico.
- `txtTelefono`: teléfono de contacto.
- `txtIngresos`: ingresos declarados.
- `ddlProvincia`, `ddlDistrito`, `ddlCorregimiento`: ubicación geográfica.
- `btnGuardar`: guarda el registro.
- `btnLimpiar`: limpia el formulario.

### 5.2 Registrar un cliente

1. Seleccione el tipo de persona.
2. Ingrese la cédula y los nombres o razón social.
3. Complete los datos personales, contacto e ingresos.
4. Seleccione provincia, distrito y corregimiento.
5. Haga clic en `btnGuardar`.

El sistema valida que la cédula no esté repetida. Si el valor ya existe, no guardará el registro y mostrará un mensaje de validación.

### 5.3 Editar un cliente

1. Busque el cliente en la grilla.
2. Seleccione la opción de edición.
3. Modifique los campos necesarios.
4. Haga clic en `btnGuardar`.

El identificador del cliente se conserva internamente en `hfClienteId`.

### 5.4 Consulta de clientes

El perfil Consulta puede ver la grilla y el detalle, pero no ve el panel `pnlRegistro` ni el botón `btnGuardar`.

Si falla la consulta, aparecerá un mensaje con el prefijo:

`No fue posible consultar la base de datos. Detalle: `

## 6. Gestión de productos financieros

La pantalla `Productos.aspx` está disponible solo para el administrador.

Permite crear y mantener productos financieros con:

- Nombre y descripción del producto.
- Tasa de interés.
- Plazo mínimo y máximo.
- Periodicidad de pago.
- Comisión porcentaje y comisión fija.
- Gastos fijos asociados.
- Método de cálculo por defecto.
- Estado activo o inactivo.

Al guardar, el producto queda disponible para registrar solicitudes y simulaciones. Los cambios no modifican préstamos ya formalizados.

## 7. Solicitudes de préstamo

La pantalla `Solicitudes.aspx` permite registrar, aprobar, rechazar y formalizar solicitudes. Solo pueden acceder el administrador y el oficial de crédito.

### 7.1 Registrar una solicitud

1. Seleccione el cliente en `ddlCliente`.
2. Seleccione el producto en `ddlProducto`.
3. Seleccione el método de cálculo en `ddlMetodo`.
4. Ingrese monto, tasa y plazo.
5. Guarde la solicitud.

La solicitud queda en estado `SOLICITADA`.

### 7.2 Evaluar una solicitud

1. Abra la solicitud desde la grilla.
2. Revise cliente, producto, monto y condiciones.
3. Seleccione aprobar o rechazar.
4. Si aprueba, confirme monto aprobado y tasa aprobada.
5. Si rechaza, ingrese una observación.

La solicitud aprobada queda lista para formalización. La rechazada conserva la observación y no puede continuar.

### 7.3 Formalizar una solicitud

1. Seleccione una solicitud aprobada.
2. Ejecute la formalización.
3. El sistema genera el número de préstamo, la tabla de amortización y las cuotas pendientes.

La formalización crea un préstamo en estado `APROBADO`. Después debe desembolsarse desde `Prestamos.aspx`.

Si falla la carga de solicitudes, aparecerá un mensaje con el prefijo:

`No fue posible cargar las solicitudes. Detalle: `

## 8. Simulador de préstamos

La pantalla `Simulador.aspx` permite calcular un préstamo antes de registrar una solicitud.

### 8.1 Controles principales

| Control | Uso |
|---|---|
| `txtMonto` | Monto del préstamo. |
| `txtTasa` | Tasa de interés. |
| `txtPlazo` | Plazo en períodos. |
| `ddlPeriodicidad` | Frecuencia de pago. |
| `ddlMetodo` | Método de amortización. |
| `txtFechaInicio` | Fecha de inicio de la simulación. |
| `btnSimular` | Ejecuta la simulación. |

La fecha de inicio no puede ser posterior a la fecha actual.

### 8.2 Métodos disponibles

| Método | Característica |
|---|---|
| Francés | Cuota constante. |
| Alemán | Capital constante y cuota decreciente. |
| Americano | Intereses durante el plazo y capital al final. |
| Interés simple | Cálculo lineal de intereses. |
| Interés compuesto | Capitalización de intereses por período. |

### 8.3 Resultados

La simulación muestra:

- Tabla de amortización por período.
- Cuota por período.
- Capital e intereses de cada cuota.
- Saldo después de cada pago.
- Total a pagar.
- Costo total financiero.
- TIE calculada sobre el neto desembolsado.

## 9. Préstamos

La pantalla `Prestamos.aspx` permite consultar préstamos y ejecutar acciones según el rol del usuario.

### 9.1 Filtros

- `ddlEstadoFiltro`: filtra por estado del préstamo.
- `txtCedula`: filtra por cédula del cliente.

La grilla muestra número de préstamo, cliente, producto, monto, saldo, estado y fecha de inicio.

### 9.2 Acciones de fila

| Acción | Descripción |
|---|---|
| `Detalle` | Muestra información general, solicitud, cuotas y pagos. |
| `Desembolso` | Permite desembolsar un préstamo aprobado. |
| `Cuotas` | Muestra la tabla de amortización y el estado de cada cuota. |
| `Refinanciar` | Inicia la refinanciación de un préstamo vigente. |

### 9.3 Desembolsar un préstamo

1. Filtre el préstamo en estado `APROBADO`.
2. Seleccione la acción `Desembolso`.
3. Confirme la fecha de desembolso.
4. Seleccione la forma de pago.
5. Ingrese una observación si aplica.
6. Guarde la operación.

Después del desembolso, el préstamo queda en estado `VIGENTE` y sus cuotas pueden cobrarse.

### 9.4 Refinanciar un préstamo

1. Seleccione un préstamo vigente.
2. Ejecute la acción `Refinanciar`.
3. Revise el saldo a refinanciar y las nuevas condiciones.
4. Guarde la operación.

El préstamo original queda en estado `REFINANCIADO` y se genera un nuevo préstamo con su tabla de amortización.

## 10. Pagos

La pantalla `Pagos.aspx` permite registrar pagos de cuotas, anticipos y cancelaciones anticipadas. Las acciones de escritura están disponibles para administrador y cajero; el perfil Consulta solo puede consultar.

### 10.1 Búsqueda de préstamo

1. Ingrese el número de préstamo o la cédula del cliente.
2. El sistema muestra el préstamo encontrado y sus cuotas cobrables.

Si no se ingresa el criterio de búsqueda, aparece:

`Debe ingresar el numero de prestamo.`

### 10.2 Pagar una cuota

1. Busque el préstamo.
2. Seleccione la cuota en `ddlCuota`.
3. Revise el monto, intereses y mora calculada.
4. Haga clic en `btnRegistrar`.

El sistema actualiza la cuota a `PAGADA`, reduce el saldo y registra el pago.

### 10.3 Mora

Cuando una cuota está vencida, el sistema calcula la mora automáticamente:

`monto de la cuota * 2% mensual * días vencidos / 30`

El resultado se redondea a dos decimales.

### 10.4 Pago anticipado

1. Busque un préstamo vigente.
2. Ingrese el monto a abonar.
3. Haga clic en `btnVistaPreviaAnticipo` para revisar saldo, capital abonado, intereses y cuotas restantes.
4. Si el resumen es correcto, haga clic en `btnRegistrarAnticipo`.

El anticipo reduce capital y, por lo tanto, los intereses futuros.

### 10.5 Cancelación anticipada

1. Busque un préstamo vigente.
2. Revise el resumen de cancelación.
3. Haga clic en `btnCancelarAnticipada`.
4. Confirme la operación.

El préstamo pasa a estado `CANCELADA`, se guarda la fecha de cancelación y las cuotas pendientes se marcan como `CANCELADA`.

## 11. Reportes

La pantalla `Reportes.aspx` permite generar reportes operativos y financieros.

### 11.1 Controles generales

- `txtFechaInicio`: fecha inicial del rango.
- `txtFechaFin`: fecha final del rango.
- Selección del tipo de reporte.
- Botones de generación y exportación según el reporte.

Por defecto, el rango corresponde al primer día del mes actual y la fecha actual. La fecha final no puede ser menor que la fecha inicial.

### 11.2 Reportes disponibles

| Clave | Reporte | Uso principal |
|---|---|---|
| `VIGENTE` | Préstamos vigentes | Seguimiento de cartera activa. |
| `PAGADO` | Préstamos pagados | Consulta de obligaciones canceladas totalmente. |
| `EN_MORA` | Préstamos en mora | Identificación de clientes con atraso. |
| `SALDOS` | Saldos | Control de saldos de capital. |
| `PAGOS` | Pagos | Consulta de pagos por rango de fechas. |
| `ESTADO_CUENTA` | Estado de cuenta | Revisión detallada de un préstamo o cliente. |
| `METODOS` | Métodos | Distribución de préstamos por método de cálculo. |
| `RESUMEN` | Resumen general | Indicadores globales del período. |
| `VENCIDAS` | Cuotas vencidas | Control de cobranza. |
| `CLIENTES` | Clientes | Listado de clientes por fecha de registro. |
| `AMORTIZACION` | Amortización | Tabla de cuotas de un préstamo. |

Al abrir la pantalla, se muestra inicialmente el reporte de préstamos vigentes.

## 12. Usuarios

La pantalla `Usuarios.aspx` está disponible solo para el administrador.

### 12.1 Crear usuario

1. Ingrese cédula, nombre de usuario, nombre completo, correo y rol.
2. Ingrese una clave segura.
3. Guarde el registro.

### 12.2 Editar usuario

1. Seleccione el usuario desde la grilla.
2. Modifique los datos necesarios.
3. Deje el campo de clave vacío para conservar la clave actual.
4. Guarde los cambios.

Al cargar un usuario para edición, se muestra:

`Usuario cargado en el formulario para editar. La clave queda vacia para conservar la actual.`

### 12.3 Activar o desactivar usuario

Un usuario desactivado no puede iniciar sesión. El sistema impide desactivar la cuenta con la que se encuentra trabajando:

`No puede desactivar el usuario con el que inicio sesion.`

## 13. Mensajes frecuentes

| Situación | Mensaje o comportamiento |
|---|---|
| Credenciales inválidas | `Usuario o clave incorrectos, o la cuenta se encuentra inactiva.` |
| Error general de login | `No fue posible iniciar sesion en este momento. Intente de nuevo o contacte al administrador.` |
| Error del tablero | `No fue posible consultar la informacion del tablero. Verifique que el servidor de base de datos este activo o contacte al administrador.` |
| Búsqueda de pago vacía | `Debe ingresar el numero de prestamo.` |
| Cliente duplicado | El sistema no guarda el registro e informa el conflicto. |
| Solicitud inválida | El sistema muestra el mensaje de validación correspondiente. |
| Usuario en sesión | `No puede desactivar el usuario con el que inicio sesion.` |

## 14. Recomendaciones de uso

- Verifique siempre los datos del cliente antes de registrar una solicitud.
- Use el simulador para comparar métodos antes de definir condiciones contractuales.
- Revise la tabla de amortización antes de formalizar o desembolsar.
- Confirme la mora antes de registrar el pago de una cuota vencida.
- Use la vista previa del anticipo antes de confirmar el abono.
- Genere reportes con rangos de fecha razonables para evitar consultas extensas.
- No comparta usuario ni clave.
- Cierre sesión al terminar de trabajar.
