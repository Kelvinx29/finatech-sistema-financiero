# Documentacion tecnica - FINATECH

## Alcance implementado

FINATECH es una aplicacion ASP.NET Web Forms en VB.NET organizada por capas:

- Presentacion: paginas `.aspx` y `Site.master`.
- Negocio: clases en `App_Code/Negocio`.
- Datos: clases DAO en `App_Code/Datos` con consultas parametrizadas.
- Entidades y calculos: clases en `App_Code/Entidades` y `App_Code/Calculo`.

La base de datos `empresa_financiera` usa MySQL y contempla usuarios, clientes, ubicaciones de Panama, productos financieros, tasas, solicitudes, prestamos, cuotas, pagos y auditoria.

## Pantallas del sistema

| Pagina | Funcion | Roles autorizados |
| --- | --- | --- |
| `Default.aspx` | Tablero de indicadores (KPI) | Todos los roles |
| `Clientes.aspx` | Listar, crear, editar y activar/desactivar clientes | Administrador, oficial de credito, consulta |
| `Solicitudes.aspx` | Crear solicitudes, evaluar, aprobar (monto y observacion; comision porcentual/gastos del producto), rechazar y formalizar | Administrador, oficial de credito |
| `Prestamos.aspx` | Consulta, detalle, desembolso con fecha, cuotas, refinanciamiento y cancelacion anticipada | Administrador, oficial de credito, cajero, consulta |
| `Pagos.aspx` | Busqueda de prestamo, cobro por cuota, abono anticipado a capital y cancelacion anticipada total | Administrador, cajero, consulta |
| `Simulador.aspx` | Simulacion con tabla de amortizacion y comparativo de los cinco metodos | Administrador, oficial de credito, consulta |
| `Reportes.aspx` | Reportes administrativos (ver seccion de reportes) | Todos los roles |
| `Productos.aspx` | CRUD de productos financieros, rangos de montos/tasas/plazos, comision/gastos fijos y metodo de calculo | Administrador |
| `Usuarios.aspx` | CRUD de usuarios, roles, claves y estados | Administrador |

Todas las paginas protegidas heredan de `PaginaProtegida` y aplican `ExigirRol` en el servidor: sin sesion o sin rol se redirige al login o a la pagina de acceso denegado.

## Usuarios y roles semilla

| Usuario | Clave | Rol |
| --- | --- | --- |
| admin | Admin123! | ADMINISTRADOR |
| oficial | Oficial123! | OFICIAL_CREDITO |
| cajero | Cajero123! | CAJERO |
| consulta | Consulta123! | CONSULTA |

Las claves nuevas se almacenan con PBKDF2-SHA256 (120,000 iteraciones y sal aleatoria de 16 bytes). La semilla conserva hashes SHA-256 de 64 caracteres para no romper el acceso inicial; al iniciar sesion correctamente, el hash heredado se reemplaza de forma transparente por PBKDF2. La columna `clave_hash` es `VARCHAR(255)` desde la migracion v3.

## Seguridad implementada

- **Autorizacion en servidor:** ademas de ocultar botones, cada accion sensible valida el rol en el evento que la ejecuta. Desembolsar, refinanciar, cancelar, crear/editar clientes, registrar pagos, anticipos y administrar productos/usuarios requieren el rol correspondiente; `CONSULTA` no puede ejecutar esas acciones por POST directo.
- **Sesion:** todas las paginas protegidas heredan de `PaginaProtegida`; el `ViewState` se vincula al identificador de sesion (`ViewStateUserKey`) y el login limpia el estado previo antes de guardar el usuario.
- **Cookies:** `HttpOnly` y `SameSite=Lax`; la sesion usa cookies y expira a los 30 minutos. En produccion con HTTPS debe agregarse `requireSSL="true"`.
- **Configuracion:** `debug="true"` para permitir la depuracion con F5 en Visual Studio; en produccion debe cambiarse a `debug="false"`. Ademas: `customErrors="RemoteOnly"`, cookies `HttpOnly`/`SameSite=Lax`, cabeceras `X-Content-Type-Options`, `X-Frame-Options` y `Referrer-Policy`, y bloqueo IIS de carpetas/archivos sensibles.
- **Archivos sensibles:** IIS bloquea `Database`, `_compiled`, la copia `Proyecto_2`, la documentacion y los archivos de configuracion auxiliares mediante `hiddenSegments`.
- **Errores:** login y tablero muestran mensajes genericos; el detalle tecnico ya no se envia al navegador en esos flujos.

Pendiente para produccion: bloqueo por intentos fallidos, rotacion de la clave de sesion, HTTPS obligatorio, cifrado de la cadena de conexion, token CSRF por formulario y eliminacion fisica de las carpetas duplicadas.

## Ubicaciones de Panama

El script `Database/empresa_financiera.sql` carga 14 provincias/comarcas, 83 distritos y 702 corregimientos. La carga reemplaza los datos de prueba incompletos que usaban nombres genericos como `Cabecera`, `Pueblo Nuevo` y `San Jose`.

Fuente usada para la semilla de ubicaciones: `provincias.json` de Yizack, actualizado en 2022 y consultado el 8 de octubre de 2026.

## Validaciones agregadas

Las validaciones se aplican en cliente y servidor. El navegador ayuda al usuario antes de enviar el formulario, pero la capa de negocio vuelve a validar para impedir que datos invalidos lleguen a la base.

### Clientes

- Cedula panamena: solo digitos y guiones, con un maximo de 15 caracteres (ej. `8-123-4567` o `81234567`). No se aceptan letras ni prefijos como `PE`, `E`, `N`, `AV` o `PI`.
- Nombre completo en cuatro campos: primer nombre (obligatorio), segundo nombre (opcional), primer apellido (obligatorio) y segundo apellido (opcional). Cada campo acepta entre 2 y 30 caracteres, solo letras, espacios, guiones o apostrofes.
- Correo: formato de email y maximo 120 caracteres.
- Telefono: opcional, maximo 20 caracteres y formato panameno de 8 digitos (ej. 6001-1001, con prefijo opcional +507).
- Fecha de nacimiento: obligatoria, entre el 01/01/1900 y el 31/12/2007 (edad minima para pedir un prestamo).
- Direccion: maximo 200 caracteres.
- Informacion laboral: maximo 200 caracteres.
- Referencias: maximo 300 caracteres.
- Ingresos: de 0.00 a 999,999,999.99. Se bloquean las teclas `e`, `E`, `+` y `-` para impedir notacion cientifica o signos.
- Provincia, distrito y corregimiento: obligatorios y consistentes entre si.
- Tipo de persona, sexo y estado civil: solo valores del catalogo.

### Simulador

- Monto: de 0.01 a 999,999,999.99.
- Tasa anual: mayor que 0 y hasta 100%.
- Plazo: de 1 a 600 meses (el plazo se expresa en meses, no en cuotas).
- Regla plazo/periodicidad: el plazo debe ser divisible entre los meses que abarca la periodicidad, de modo que la cantidad de cuotas sea un entero exacto. La cantidad de cuotas se calcula como `plazo / meses por periodo`.

### Plazo y periodicidad de pago

El plazo de un prestamo siempre se expresa en **meses**. La periodicidad solo define cada cuantos meses vence una cuota; no multiplica el plazo. Por eso el plazo debe ser estrictamente divisible entre los meses de la periodicidad (`plazo mod meses por periodo = 0`):

| Periodicidad | Meses por cuota | Plazos validos (meses) |
| --- | --- | --- |
| Mensual | 1 | Cualquier entero: 1, 6, 12, 17, 24... |
| Bimestral | 2 | Multiplos de 2: 2, 4, 6, 12... |
| Trimestral | 3 | Multiplos de 3: 3, 6, 9, 12... |
| Semestral | 6 | Multiplos de 6: 6, 12, 18, 24... |
| Anual | 12 | Multiplos de 12: 12, 24, 36, 48... |

Ejemplo: un plazo de 12 meses con periodicidad trimestral genera 4 cuotas, con vencimientos cada 3 meses (mes 3, 6, 9 y 12). Un plazo de 15 meses con periodicidad anual es invalido porque 15 / 12 = 1.25 cuotas (no es un entero exacto); el sistema lo rechaza en el simulador, en el registro de solicitudes, al formalizar y al desembolsar.

La regla se valida en el navegador (`Scripts/financiero.js`), en la capa de negocio (`PrestamoBLL`, `SolicitudBLL`) y en el motor de calculo (`MetodoCalculoPrestamo`), que rechaza cualquier plazo no divisible y deriva `CantidadCuotas = Plazo / MesesPorPeriodo`. En `Solicitudes.aspx` el rango `plazo_minimo`/`plazo_maximo` del producto tambien se valida en frontend y backend, y se muestra dinamicamente debajo del campo plazo.

### Pagos

- Numero de prestamo: obligatorio y maximo 20 caracteres.
- El cobro se hace por cuota: el selector solo muestra las cuotas `PENDIENTE` o `VENCIDA` del prestamo, ordenadas de la mas antigua a la mas nueva. El sistema preselecciona la primera y rechaza cobrar una cuota posterior si queda alguna anterior sin pagar.
- Monto de la cuota, interes, capital, fecha de vencimiento, mora y total son campos calculados (`ReadOnly`). El servidor vuelve a leer `monto_cuota`, `interes` y `capital` de la tabla `cuotas` dentro de la transaccion, por lo que no se puede alterar el monto desde el navegador.
- Mora: `0.00` si la fecha de vencimiento es hoy o futura; si ya vencio, `monto_cuota * 2 % * dias_de_atraso / 30`, redondeada a dos decimales. Es mora simple: no se cobra interes sobre intereses ni sobre la mora.
- Otros cargos: monto editable con valor inicial `0.00`; no puede ser negativo ni superar B/. 999,999,999.99. Quedan registrados por separado y no se mezclan con la mora.
- Total a cobrar: `monto_cuota + mora + otros cargos`.
- Observacion: maximo 200 caracteres.
- Solo se cobran prestamos `DESEMBOLSADO`, `VIGENTE` o `EN_MORA`. Los prestamos `PAGADO`, `CANCELADO` o `REFINANCIADO` quedan bloqueados aunque se puedan consultar.
- Al consultar un prestamo se marcan como `VENCIDA` las cuotas con fecha pasada y el prestamo pasa a `EN_MORA` si tiene cuotas vencidas sin pagar.
- Antes de aceptar el primer cobro se valida que la tabla de amortizacion este completa: la cantidad de cuotas debe coincidir con `cantidad_cuotas` y la suma de `monto_cuota` debe coincidir con `total_pagar` (tolerancia de B/. 0.01). Si no coincide, el pago se rechaza para evitar cerrar un prestamo con deuda mal calculada.
- El pago se registra en una sola transaccion (`MySqlTransaction`):
  1. Inserta en `pagos` el total cobrado, el interes y el capital de la cuota, la mora, los otros cargos y el `saldo_posterior` (`saldo_pendiente - monto_cuota`, sin bajar de cero).
  2. Marca la cuota como `PAGADA` y verifica que la actualizacion afecte una sola fila (proteccion contra doble cobro).
  3. Resta el capital de la cuota a `prestamos.saldo_capital`.
   4. Actualiza `prestamos`: resta la cuota base al `saldo_pendiente`; si ya no quedan cuotas pendientes exige que `saldo_capital` quede en cero, deja ambos saldos en `0.00` y el estado `PAGADO`; si quedan cuotas vencidas lo deja `EN_MORA`; en caso contrario `VIGENTE`.

### Abonos anticipados y cancelacion anticipada

- El panel de anticipos aparece para prestamos `DESEMBOLSADO`, `VIGENTE` o `EN_MORA` y solo para roles con permisos de caja.
- La vista previa muestra interes devengado, mora, capital abonado, nuevo capital, nuevas cuotas, nueva cuota y ahorro estimado de intereses. El servidor vuelve a calcular todo antes de registrar.
- El abono anticipado se aplica primero a intereses devengados y luego a capital; la mora no se capitaliza. Si hay cuotas vencidas, la operacion se rechaza y se deben cobrar primero.
- El monto del anticipo debe cubrir los intereses devengados y no puede superar el saldo de capital; para liquidar el prestamo se usa la cancelacion anticipada.
- El anticipo registra un pago con `tipo_pago = 'ANTICIPO'` y `numero_cuota = NULL`. Luego regenera la tabla pendiente con el mismo motor de calculo del prestamo:
  - `REDUCIR_PLAZO`: disminuye la cantidad de cuotas manteniendo aproximadamente la cuota.
  - `REDUCIR_CUOTA`: mantiene la cantidad de cuotas y disminuye la cuota.
- La cancelacion anticipada total liquida `saldo_capital + interes_devengado + intereses de cuotas vencidas`, registra `tipo_pago = 'CANCELACION'`, marca las cuotas pendientes/vencidas como `CANCELADA`, deja ambos saldos en cero, guarda `fecha_cancelacion` y cambia el estado a `CANCELADO`.
- Ambas operaciones ocurren en una sola transaccion y se registran en auditoria.

### Solicitudes


- Cliente y producto: obligatorios.
- Edad minima: el cliente debe tener fecha de nacimiento registrada y ser del 31/12/2007 o anterior.
- Tipo de tasa: `FIJA` o `VARIABLE`.
- Tasa anual: mayor que 0 y hasta 100%.
- Monto solicitado: de 0.01 a 999,999,999.99.
- Plazo: de 1 a 600 meses. Debe ser divisible entre los meses de la periodicidad seleccionada (ver la regla plazo/periodicidad del simulador).
- Observacion: maximo 250 caracteres.
- Aprobacion: el monto aprobado debe ser mayor que cero y no puede superar el monto solicitado. La comision se calcula automaticamente como porcentaje fijo del producto sobre el monto aprobado y se muestra bloqueada; los gastos asociados son editables y requieren justificacion cuando difieren del valor sugerido del producto. La suma de comision y gastos debe ser menor que el monto aprobado.
- Producto: debe estar `ACTIVO`; el monto y el plazo deben estar dentro de sus rangos; la tasa de la solicitud debe coincidir con `tasa_base`. El metodo configurado en el producto se preselecciona como sugerencia, pero puede cambiarse por cualquiera de los cinco metodos del sistema.
- Desembolso: la fecha es obligatoria, no puede ser futura ni anterior a la fecha de aprobacion.

### Productos financieros

- Nombre: obligatorio, de 3 a 80 caracteres.
- Monto maximo: mayor que cero; monto minimo no puede superarlo.
- Tasa base: mayor que 0 y hasta 100%.
- Plazo minimo y maximo: de 1 a 600 meses y el maximo no puede ser menor que el minimo.
- Porcentaje de comision: de 0 a 100, con dos decimales. La comision aplicable es `monto_maximo × porcentaje / 100` y, sumada a los gastos fijos, debe ser menor que el monto maximo del producto. `comision_fija` se conserva como dato historico y no se usa en aprobaciones nuevas.
- Metodo de calculo: uno de los cinco metodos del sistema. La configuracion del producto mantiene su regla de aptitud, pero en solicitudes, aprobaciones, desembolsos y refinanciamientos se valida solo que el metodo pertenezca a la lista permitida.

### Usuarios

- Usuario: de 3 a 30 caracteres (letras, numeros, punto, guion o guion bajo).
- Nombre completo: obligatorio, de 3 a 120 caracteres y solo letras, espacios, guiones o apostrofes.
- Correo: opcional, formato valido y maximo 120 caracteres.
- Clave: minimo 6 caracteres; obligatoria al crear y opcional al editar (vacia conserva la actual).

### Restriccion de caracteres por campo

Los campos de texto se limitan al tipo de dato que representan, en el navegador y en el servidor:

- Nombres y apellidos: solo letras (con acentos y enie), espacios, guiones o apostrofes. Se aplica a los cuatro campos del nombre. El navegador limpia el valor mientras se escribe y el servidor rechaza el dato en `ValidacionBLL`.
- Montos, tasas e ingresos: solo digitos y un punto decimal, con maximo dos decimales. Se bloquean las teclas `e`, `E`, `+` y `-` y se limpia el texto pegado para impedir notacion cientifica.
- Plazos: solo digitos enteros.
- Otros cargos: digitos y un punto decimal, con maximo dos decimales.
- Cedula: solo digitos y guiones, con maximo 15 caracteres; el formato se confirma con la validacion de cedula panamena.
- Telefono: digitos, guiones, espacio y prefijo opcional +507 solo al inicio.
- Numero de prestamo: letras mayusculas, digitos y guiones (formato PRST-000001, marcado en vivo).
- Usuario: letras, digitos, punto, guion o guion bajo (validado tambien en el servidor).
- Correo: solo caracteres de email; el formato se confirma en cliente y servidor.

Ademas, los botones de envio se deshabilitan al enviar el formulario para evitar registros duplicados por doble clic, y al fallar la validacion el foco se coloca en el primer campo marcado como invalido.

## Ciclo de vida de una solicitud

Transiciones permitidas (validadas en `SolicitudDAO` dentro de transaccion):

```text
SOLICITUD -> EN_EVALUACION -> APROBADO | RECHAZADO
APROBADO  -> RECHAZADO | FORMALIZADO
```

La aprobacion se registra desde un panel que solicita monto aprobado, gastos asociados y observacion. La comision se recalcula en vivo desde el porcentaje del producto y permanece bloqueada; el neto a desembolsar se muestra antes de confirmar. Si los gastos se modifican, la observacion se exige como justificacion. Al aprobar se calculan y guardan la comision, los gastos, el neto, la TIE y el costo total del credito, y el mensaje de confirmacion vuelve a mostrar el neto. Al formalizar se crea el prestamo en estado `APROBADO` con numero `PRST-######`, conservando las fechas de solicitud y aprobacion, y recalculando TIE, costo total y neto con los cargos ya aprobados. La tabla de amortizacion no se genera en este paso.

## Desembolso

Desde `Prestamos.aspx` un prestamo `APROBADO` se desembolsa con la accion **Desembolsar**:

1. Se indica la fecha de desembolso (no futura y no anterior a la aprobacion).
2. El sistema valida que el metodo de calculo sea uno de los cinco permitidos y genera la tabla de amortizacion completa desde esa fecha.
3. Se calculan la TIE y el costo total sobre el neto realmente entregado.
4. El prestamo pasa a `VIGENTE`, registra `fecha_desembolso`, `monto_neto`, `tasa_efectiva`, `costo_total` y `saldo_capital = monto_aprobado`; queda habilitado para recibir pagos.

La comision y los gastos asociados se descuentan del monto aprobado al desembolsar y **no forman parte de la amortizacion**. La comision se deriva del porcentaje configurado en el producto:

```text
Comision = REDONDEAR(monto aprobado × porcentaje de comision / 100, 2)
```

El neto entregado al cliente es:

```text
Neto desembolsado = monto aprobado - comision - gastos asociados
```

La TIE se obtiene por TIR sobre el flujo real: el cliente recibe el neto y paga las cuotas de la tabla de amortizacion. Luego se anualiza segun la periodicidad. Este criterio coincide con el articulo 30 de la Ley 42 de 2001, modificado por el articulo 6 de la Ley 33 de 2002. El costo total es:

```text
Costo total = total_pagar + comision + gastos asociados - monto aprobado
```

El detalle del prestamo muestra monto solicitado, monto aprobado, tipo de tasa, comision, gastos, neto desembolsado, TIE, costo total, saldo total pendiente, capital pendiente y las fechas de solicitud, aprobacion y desembolso. La tabla de cuotas muestra el saldo antes y despues de cada pago. Las tasas se muestran con `%` y sin prefijo `B/.`.

## Refinanciamiento

Desde `Prestamos.aspx` un prestamo `VIGENTE` o `EN_MORA` con capital pendiente puede refinanciarse. El nuevo capital es **solo `saldo_capital`**: no incluye intereses futuros ni intereses vencidos, y no se capitaliza ningun interes. Si existen intereses vencidos sin pagar, la refinanciacion se rechaza y primero deben cobrarse.

El nuevo prestamo conserva tasa, metodo y periodicidad, usa un plazo en meses equivalente a las cuotas pendientes y genera su tabla de amortizacion completa. Se calculan y guardan TIE y costo total. Las cuotas del prestamo original se marcan `REFINANCIADA` y el prestamo pasa a `REFINANCIADO` con ambos saldos en cero. La operacion ocurre en una sola transaccion y se registra en la auditoria.

## Cancelacion anticipada

Desde `Pagos.aspx` o desde la accion **Cancelar** de `Prestamos.aspx` se puede liquidar totalmente un prestamo desembolsado, vigente o en mora. El total a cobrar es `saldo_capital + interes devengado hasta la fecha + mora de cuotas vencidas`. No se cobran intereses futuros. La operacion inserta un pago `CANCELACION`, marca las cuotas pendientes como `CANCELADA`, deja los saldos en cero, guarda `fecha_cancelacion` y cambia el estado a `CANCELADO`. La accion pide confirmacion y vuelve a validar rol y estado en servidor.

## Metodos de calculo

Los metodos heredan de `MetodoCalculoPrestamo` y se registran solos mediante `MetodoCalculoAttribute`. El registro se construye por reflexion al iniciar la aplicacion, por lo que agregar un sexto metodo solo requiere crear una clase que herede de la base y decorarla con el atributo: no hay que editar listas, `Select Case` ni combos. `MetodoCalculoPrestamo` expone `ListarMetodos`, `ListarOpcionesMetodo`, `ObtenerEtiqueta`, `MetodoPorDefecto`, `EsMetodoValido`, `Crear`, `EsAptoParaContrato` y `MotivoNoAptoParaContrato`. Los combos de `Productos.aspx`, `Solicitudes.aspx` y `Simulador.aspx` se enlazan desde el registro.

En el ciclo de solicitudes, aprobacion, formalizacion, desembolso y refinanciamiento se usa `EsMetodoValido`. El metodo elegido se conserva en la solicitud, se usa para la TIE y se aplica al generar la amortizacion. `EsAptoParaContrato` sigue usandose unicamente al configurar productos y explica el motivo cuando un metodo no es apto para un contrato.

### Sistema frances

Formula de cuota fija:

```text
C = P * i / (1 - (1 + i)^-n)
```

- `C`: cuota periodica.
- `P`: monto o principal.
- `i`: tasa por periodo.
- `n`: cantidad de cuotas.

El interes se calcula sobre el saldo; el capital es `cuota - interes`.

### Sistema aleman

Formula de capital constante:

```text
A = P / n
I_k = S_k * i
C_k = A + I_k
```

- `A`: abono fijo a capital.
- `I_k`: interes de la cuota.
- `S_k`: saldo antes de pagar la cuota.
- `C_k`: cuota del periodo.

### Sistema americano

Durante el plazo se pagan intereses y el capital se cancela al final:

```text
I = P * i
Ultima cuota = P + I
```

### Interes simple

```text
I = P * i
C = P / n + I
```

El interes se calcula sobre el principal original.

### Interes compuesto

```text
i = (1 + tasa_anual)^(1 / periodos_por_anio) - 1
C = P * i / (1 - (1 + i)^-n)
```

La tasa efectiva del periodo considera capitalizacion.

## Reportes disponibles

La pagina `Reportes.aspx` permite consultar:

- Prestamos vigentes.
- Prestamos cancelados.
- Prestamos en mora.
- Pagos realizados por periodo (con otros cargos).
- Saldos pendientes.
- Estado de cuenta por cliente (con monto solicitado/aprobado, tipo de tasa y fechas).
- Comparativo de prestamos por metodo de calculo.
- Resumen de cartera (cartera crediticia agrupada por producto y estado).
- Cuotas vencidas.
- Listado de clientes (datos de contacto, ubicacion, ingresos y estado).
- Tabla de amortizacion individual por numero de prestamo.

La tabla de amortizacion tambien puede simularse en `Simulador.aspx`, que ofrece el boton **Comparar metodos** para calcular los cinco metodos con los mismos datos y verlos lado a lado (cuota, total de intereses, total a pagar, primera y ultima cuota).

## Auditoria

Cada operacion relevante se registra en `auditoria_operaciones` con `AuditoriaDAO.Registrar`: inicio y fallo de sesion, creacion/edicion/cambio de estado de clientes, solicitudes (crear, evaluar, aprobar con monto, porcentaje de comision, comision, gastos, neto y TIE, rechazar y formalizar), desembolsos, productos, usuarios, pagos, abonos anticipados (`PAGO_ANTICIPADO`), recalculos de amortizacion, cancelaciones anticipadas (`CANCELACION_ANTICIPADA` y `CANCELAR`) y refinanciamientos. El usuario de la sesion queda asociado a cada registro.

## Criterio legal y formulas

- **Ley 42 de 2001:** el articulo 3 define la comision de cierre como la comision cobrada por la empresa financiera para cubrir gastos del otorgamiento del credito. Los articulos 23 y 25 exigen informar, antes de la operacion y en el contrato, monto total de la obligacion, intereses y metodo de calculo, Tasa de Interes Efectiva Aplicada, comisiones y gastos cobrados o retenidos por la empresa, los destinados a terceros, la suma neta recibida por el deudor, el numero y cuantia de los pagos y los demas cargos. El articulo 32 exige la TIE en publicidad, cotizaciones y contratos, y el articulo 51 prohibe tergiversar u ocultar el costo real. Fuente: `https://mici.gob.pa/wp-content/uploads/2021/09/01-01-l-42-23-julio-2001.pdf`.
- **Ley 33 de 2002:** el articulo 6 modifico el articulo 30 de la Ley 42 y definio la Tasa de Interes Efectiva como el costo anualizado del dinero que incluye intereses y cualquier suma requerida por la empresa financiera, calculada como TIR de los flujos del prestamo hasta hacer cero el valor presente neto. Fuente: `https://docs.panama.justia.com/federales/leyes/33-de-2002-jul-4-2002.pdf`.
- **Decreto 213 de 2010:** reglamento de la Ley 42; su articulo 11 refuerza la informacion clara de los gastos necesarios para otorgar el credito y la devolucion o abono de cargos que no correspondan. Fuente: `https://www.sijusa.com/wp-content/uploads/2022/05/DE_213_2010.pdf`.
- **Ley 45 de 2007:** los articulos 35 y 36 reconocen el derecho a informacion clara y veraz y exigen indicar de forma expresa y visible, en operaciones pagaderas en abonos, monto total de la deuda, plazo, tasa efectiva, metodo de calculo y comisiones. El articulo 72 exige detallar en el contrato las cantidades que inciden en la operacion, como gastos de investigacion de credito y tramitacion de solicitud. Fuente: `https://www.acodeco.gob.pa/wp-content/uploads/2026/09/Ley45-31Oct2007.pdf`.
- **Superintendencia de Bancos de Panama:** el Acuerdo 1-2011, modificado por el Acuerdo 06-2026, es referencia tecnica para la transparencia de comisiones, cargos y tablas de amortizacion. FINATECH no es un banco y no esta bajo supervision de la SBP; se usa solo como buena practica. Fuente: `https://www.superbancos.gob.pa/documentos/leyes_y_regulaciones/acuerdos/2026/Acuerdo_06-2026.pdf`.

## Cumplimiento legal implementado

Las reglas financieras se alinearon con la Ley 42 de 2001 (modificada por la Ley 33 de 2002 y reglamentada por el Decreto 213 de 2010), la Ley 45 de 2007, el Decreto 46 de 2009 y el tope general del articulo 1450 del Codigo Civil:

- **TIE:** se calcula por TIR sobre el neto desembolsado y se anualiza segun la periodicidad; no se usa la tasa nominal como si fuera efectiva.
- **Costo total:** suma intereses, comision y gastos, sin incluir el capital.
- **Comisiones y gastos:** la comision es un porcentaje fijo del producto aplicado al monto aprobado; los gastos son editables con justificacion obligatoria cuando se modifican. Ambos se informan antes de aprobar y se descuentan del desembolso.
- **Mora:** 2 % mensual proporcional a los dias de atraso, sin capitalizacion ni interes sobre intereses.
- **Refinanciamiento:** opera solo sobre capital pendiente; rechaza intereses vencidos y no capitaliza intereses.
- **Cierre del prestamo:** exige tabla de amortizacion completa, cuotas coincidentes con el total y `saldo_capital` en cero.
- **Metodos contractuales:** el registro por atributos/reflexion expone los cinco metodos del sistema en solicitudes, prestamos y simulador; se agrega uno nuevo creando una clase anotada, sin tocar las pantallas.
- **Cancelacion anticipada:** liquida capital, interes devengado y mora vencida; no cobra intereses futuros y deja el prestamo `CANCELADO` con `fecha_cancelacion`.

Pendiente para una entrega productiva: contrato formal con firma, estado de cuenta periodico automatico, bloqueo por intentos fallidos, token CSRF por formulario, cifrado de la cadena de conexion y HTTPS obligatorio. Estos puntos no se declaran implementados en esta entrega.

## Entregables de documentacion

El paquete `Documentacion/` contiene los entregables academicos en Markdown con diagramas Mermaid:

- `README.md`: indice general.
- `Requerimientos.md`: requerimientos funcionales y no funcionales.
- `HistoriasCasosUso.md`: historias, actores y criterios de aceptacion.
- `Diagramas/CasosUso.md` y `Diagramas/DiagramaClases.md`.
- `Arquitectura.md`: capas, flujos, seguridad y extensibilidad.
- `ModeloER.md`, `ModeloLogico.md` y `DiccionarioDatos.md`.
- `EvidenciaMetodosCalculo.md`: valores manuales vs sistema para los cinco metodos.
- `ManualTecnico.md` y `ManualUsuario.md`.

## Matriz de cumplimiento

| Requisito | Estado |
| --- | --- |
| Autenticacion y roles | Implementado con `ExigirRol` en todas las paginas protegidas |
| Passwords sin texto plano | Implementado con PBKDF2-SHA256, sal por usuario y migracion transparente de hashes SHA-256 heredados |
| Autorizacion en acciones sensibles | Implementada en servidor para desembolso, refinanciamiento, clientes y pagos; no depende de ocultar botones |
| Endurecimiento web | Implementado: errores remotos genericos, cookies HttpOnly/SameSite, cabeceras y bloqueo de archivos sensibles; `debug=true` solo para desarrollo |
| Registro de clientes panamenos | Implementado: crear, editar y activar/desactivar con nombre en cuatro campos y cedula de hasta 15 caracteres |
| Provincia, distrito y corregimiento | Implementado con catalogo completo |
| Productos financieros y tasas | Implementado: CRUD completo en `Productos.aspx`, con porcentaje de comision, gastos fijos y metodo de calculo por producto |
| Solicitudes de prestamo | Implementado: crear, evaluar, aprobar con comision porcentual automatica, gastos editables justificados, rechazar y formalizar en `Solicitudes.aspx` |
| Desembolso del prestamo | Implementado en `Prestamos.aspx` con fecha, neto recalculado, TIE, costo total, saldo de capital y generacion de la amortizacion |
| TIE y costo total | Implementados con TIR y anualizacion en `CalculadoraTIE`, guardados en solicitudes y prestamos |
| Comisiones y gastos | Comision porcentual por producto y gastos con justificacion al aprobar; ambos se descuentan del neto desembolsado |
| Simulador de prestamos | Implementado con tabla de amortizacion y comparativo de los cinco metodos |
| Cinco metodos obligatorios | Implementados (frances, aleman, americano, interes simple, interes compuesto) y registrados por atributos/reflexion |
| Extensibilidad de metodos | Implementada: una nueva clase anotada con `MetodoCalculoAttribute` aparece en combos y pasa a ser apta segun metadata |
| Tabla de amortizacion | Implementada en simulador, en el desembolso, en el detalle de prestamos y en el recalculo de anticipos |
| Registro de pagos | Implementado en `Pagos.aspx` por cuota, con selector de cuotas cobrables y montos bloqueados |
| Abono anticipado a capital | Implementado en `Pagos.aspx`: vista previa, intereses devengados primero, sin capitalizar mora, modos reducir plazo/cuota y pago `ANTICIPO` |
| Cancelacion anticipada | Implementada en `Pagos.aspx` y `Prestamos.aspx`: liquida capital, interes devengado y mora; cuotas `CANCELADA`, estado `CANCELADO` y `fecha_cancelacion` |
| Mora y otros cargos | Implementados por separado: mora automatica del 2 % mensual proporcional y total a cobrar calculado |
| Transaccion de pago | Implementada con `MySqlTransaction`: pago, cuota `PAGADA`, saldo total, saldo de capital y estado del prestamo |
| Integridad de la amortizacion | Implementada: se rechaza el cobro si faltan cuotas o si la suma no coincide con `total_pagar` |
| Orden de pago de cuotas | Implementado: solo cuotas `PENDIENTE`/`VENCIDA`, orden ascendente y validacion en servidor |
| Bloqueo de prestamos cancelados | Implementado: no se cobran prestamos `PAGADO`, `CANCELADO` ni `REFINANCIADO` |
| Estados de prestamo | Implementados con transiciones validadas (`SOLICITUD`, `EN_EVALUACION`, `APROBADO`, `RECHAZADO`, `DESEMBOLSADO`, `VIGENTE`, `EN_MORA`, `CANCELADO`, `PAGADO`, `REFINANCIADO`) |
| Reportes administrativos | Implementados en `Reportes.aspx` (11 opciones incluyendo listado de clientes y amortizacion individual) |
| Auditoria | Implementada en `auditoria_operaciones` para login, clientes, solicitudes, productos, usuarios, pagos, anticipos, cancelaciones y refinanciamientos |
| Gestion de usuarios | Implementado: CRUD, roles y estados en `Usuarios.aspx` |
| Refinanciamiento | Implementado en `Prestamos.aspx`: solo capital pendiente, sin intereses ni capitalizacion |
| Restricciones legales por metodo | Ajustadas: los cinco metodos pueden usarse en solicitudes y contratos; la validacion se limita a la lista permitida |
| Consultas parametrizadas | Implementado en DAO |
| Separacion por capas | Implementado (Presentacion / Negocio / Datos / Entidades) |
| Comentarios de codigo | Implementado: encabezado descriptivo en todos los archivos `.vb` |

## Notas operativas

El script SQL `Database/empresa_financiera.sql` recrea las tablas para evitar inconsistencias con la semilla anterior. Debe ejecutarse en un ambiente de desarrollo o entrega academica, no sobre una base productiva con datos reales sin respaldo previo.

Para actualizar una base existente sin perder datos se usa `Database/migracion_v2.sql`. El script verifica cada columna antes de crearla, reparte nombres y apellidos compuestos, completa el monto aprobado de solicitudes y prestamos y rellena las fechas faltantes. Es seguro ejecutarlo mas de una vez.

Despues de `migracion_v2.sql` debe ejecutarse `Database/migracion_v3.sql`, que agrega `comision_fija`, `gastos_fijos` y `metodo_calculo` a productos; `tasa_efectiva` y `costo_total` a solicitudes; `monto_neto`, `tasa_efectiva`, `costo_total` y `saldo_capital` a prestamos; el estado `REFINANCIADA` a cuotas; y amplia `usuarios.clave_hash` a `VARCHAR(255)` para PBKDF2. Tambien recalcula `saldo_capital` a partir de las cuotas pendientes y muestra una verificacion al final. Es idempotente y debe ejecutarse manualmente en phpMyAdmin.

`Database/migracion_v4.sql` agrega `comision_porcentaje` a productos con valor por defecto `0.00`; `Database/migracion_v5.sql` agrega `prestamos.fecha_cancelacion`, `pagos.tipo_pago` y el estado `CANCELADA` en `cuotas`. v4 y v5 son idempotentes y no contienen `DROP TABLE`, `DELETE`, `TRUNCATE` ni `DROP COLUMN`.

**Pasos manuales de base de datos:**

1. Hacer respaldo de `empresa_financiera` desde phpMyAdmin (Exportar).
2. Abrir la pestana **SQL**, seleccionar la base `empresa_financiera` y ejecutar en orden `migracion_v2.sql`, `migracion_v3.sql`, `migracion_v4.sql` y `migracion_v5.sql`.
3. Revisar la consulta de verificacion de `migracion_v3.sql`: cada prestamo activo debe tener cuotas registradas iguales a `cantidad_cuotas` y `suma_cuotas` igual a `total_pagar`.
4. Revisar la verificacion de `migracion_v5.sql`: `columnas_fecha_cancelacion = 1`, `columnas_tipo_pago = 1` y `COLUMN_TYPE` de `cuotas.estado` debe incluir `CANCELADA`.
5. Configurar en `Productos.aspx` el porcentaje de comision, los gastos fijos y el metodo de cada producto. Los productos existentes quedan en cero y `MetodoFrances` hasta que se editen.
6. Los prestamos historicos no tienen TIE retroactiva (se muestran como `-`); la TIE se calcula para aprobaciones y desembolsos nuevos.
7. Para evidencia de metodos sobre una copia aislada, ejecutar `Database/datos_prueba_evidencia_metodos.sql` y comparar con `Documentacion/EvidenciaMetodosCalculo.md`.

Para una base de demostracion se recomienda volver a ejecutar `Database/empresa_financiera.sql`, que ya trae las 12 cuotas de `PRST-000001`, las 6 de `PRST-000002`, las 6 de `PRST-000003` y los valores de TIE/costo de la semilla. **Ese script borra y recrea las tablas**, por lo que no debe usarse sobre datos reales.

Si la base existente no tiene un prestamo pendiente de desembolso, se puede ejecutar `Database/datos_prueba_desembolso.sql`. Ese script agrega (solo si no existe) una solicitud aprobada y su prestamo `APROBADO` con comision y gastos, sin borrar ni modificar los datos actuales. Es idempotente y esta pensado para probar el flujo de desembolso desde `Prestamos.aspx`.
