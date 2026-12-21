# Requerimientos del sistema FINATECH

## 1. Propósito

Este documento define los requerimientos funcionales y no funcionales del Sistema de Gestión para Empresas Financieras, derivados del enunciado académico y de la implementación ASP.NET Web Forms en VB.NET. Cada requerimiento incluye una referencia a la pantalla, clase o script donde se materializa.

## 2. Alcance

El sistema permite administrar clientes, productos financieros, solicitudes, préstamos, pagos, reportes y usuarios. Soporta cinco métodos de cálculo y amortización, controla estados del crédito, calcula TIE y costo total, registra auditoría y aplica autorización por roles.

## 3. Actores

| Actor | Descripción |
| --- | --- |
| Administrador | Gestiona usuarios, productos, operaciones sensibles y consulta información general. |
| Oficial de crédito | Registra clientes, solicitudes, evaluaciones, aprobaciones, formalizaciones, desembolsos y refinanciamientos. |
| Cajero | Busca préstamos, cobra cuotas, registra anticipos y cancelaciones anticipadas. |
| Consulta | Solo consulta pantallas autorizadas; no ejecuta acciones de escritura. |
| Sistema | Calcula amortizaciones, valida reglas, actualiza saldos, estados y auditoría. |

## 4. Requerimientos funcionales

| ID | Requerimiento | Trazabilidad |
| --- | --- | --- |
| RF-01 | Registrar, modificar, consultar y desactivar clientes con datos de identificación panameños. | `Clientes.aspx`, `ClienteBLL`, `ClienteDAO`, `ValidacionBLL`, `UbicacionDAO`. |
| RF-02 | Gestionar provincias, distritos y corregimientos en cascada. | `Clientes.aspx.vb`, `UbicacionDAO`, `Database/empresa_financiera.sql`. |
| RF-03 | Administrar productos financieros con rangos de monto y plazo, tasa base, comisión fija, comisión porcentual, gastos fijos y método de cálculo. | `Productos.aspx`, `ProductoBLL`, `ProductoDAO`. |
| RF-04 | Registrar solicitudes de préstamo seleccionando cliente, producto, monto, plazo, tasa, periodicidad y método. | `Solicitudes.aspx`, `SolicitudBLL`, `SolicitudDAO`. |
| RF-05 | Evaluar, aprobar, rechazar y formalizar solicitudes respetando transiciones de estado. | `Solicitudes.aspx.vb`, `SolicitudDAO.TransicionValida`. |
| RF-06 | Validar monto aprobado, observación, comisión porcentual y gastos asociados durante la aprobación. | `SolicitudBLL`, `Solicitudes.aspx.vb`, `ProductoFinanciero.ComisionPorcentaje`. |
| RF-07 | Calcular y mostrar TIE y costo total antes de la formalización. | `CalculadoraTIE`, `Solicitudes.aspx.vb`, `ResumenCostosFinancieros`. |
| RF-08 | Simular préstamos y mostrar cuota estimada, intereses, total a pagar y tabla de amortización. | `Simulador.aspx`, `Simulador.aspx.vb`. |
| RF-09 | Comparar los cinco métodos de cálculo con los mismos parámetros. | `Simulador.aspx.vb.btnComparar_Click`, `MetodoCalculoPrestamo.ListarMetodos`. |
| RF-10 | Generar tablas de amortización automáticamente con número de cuota, vencimiento, cuota, interés, capital y saldo. | `MetodoCalculoPrestamo.GenerarAmortizacion`, `CuotaPrestamo`. |
| RF-11 | Desembolsar un préstamo aprobado, registrando fecha, neto, TIE, costo total, saldo de capital y cuotas. | `Prestamos.aspx`, `PrestamoBLL.Desembolsar`, `PrestamoDAO.Desembolsar`. |
| RF-12 | Buscar préstamos desembolsados por número y listar cuotas cobrables. | `Pagos.aspx.vb.CargarPrestamo`, `PagoDAO.ListarCuotasCobrables`. |
| RF-13 | Registrar pagos por cuota con interés, capital, mora, otros cargos, saldo posterior y usuario. | `Pagos.aspx`, `PagoBLL.Registrar`, `PagoDAO.RegistrarPago`. |
| RF-14 | Calcular mora simple del 2 % mensual proporcional a días de atraso, sin capitalización. | `PagoDAO.CalcularMora`, `PagoDAO.PorcentajeMoraMensual`. |
| RF-15 | Garantizar que las cuotas se paguen en orden cronológico y bloquear cobros duplicados. | `PagoDAO.RegistrarPago`, `ddlCuota`, `MostrarDetalleCuota`. |
| RF-16 | Validar integridad de la tabla de amortización antes de aceptar el primer cobro. | `PagoDAO.RegistrarPago`. |
| RF-17 | Registrar pagos anticipados con vista previa, cálculo de intereses devengados, ahorro estimado y recálculo de cuotas. | `Pagos.aspx`, `PagoBLL.ObtenerResumenAnticipo`, `PagoAnticipadoDAO.RegistrarPagoAnticipado`. |
| RF-18 | Registrar cancelación anticipada, marcar cuotas como `CANCELADA`, cerrar saldos y fecha de cancelación. | `PagoBLL.CancelarAnticipadamente`, `PagoAnticipadoDAO.RegistrarCancelacionAnticipada`, `migracion_v5.sql`. |
| RF-19 | Refinanciar préstamos vigentes o en mora sobre capital pendiente, sin capitalizar intereses. | `Prestamos.aspx.vb`, `PrestamoBLL.Refinanciar`, `PrestamoDAO.Refinanciar`. |
| RF-20 | Identificar cuotas vencidas y actualizar el estado del préstamo a `EN_MORA` o `VIGENTE`. | `PagoDAO.ActualizarEstadosVencidos`, `ReporteDAO.CuotasVencidas`. |
| RF-21 | Consultar saldo pendiente, saldo de capital, estado de cuenta e historial de pagos. | `Prestamos.aspx`, `Pagos.aspx`, `ReporteDAO.EstadoCuentaCliente`, `PagoDAO.ListarPorPrestamo`. |
| RF-22 | Generar los reportes exigidos: clientes, vigentes, cancelados, mora, pagos por periodo, saldos, estado de cuenta, amortización, cartera, comparativo por método y cuotas vencidas. | `Reportes.aspx`, `Reportes.aspx.vb`, `ReporteDAO`. |
| RF-23 | Gestionar usuarios con roles `ADMINISTRADOR`, `OFICIAL_CREDITO`, `CAJERO` y `CONSULTA`, estados y claves. | `Usuarios.aspx`, `UsuarioBLL`, `UsuarioDAO`, `SeguridadBLL`. |
| RF-24 | Autenticar usuarios y controlar acceso por sesión y rol en cada pantalla protegida. | `Login.aspx.vb`, `PaginaProtegida`, `Site.master.vb`. |
| RF-25 | Registrar auditoría de operaciones importantes. | `AuditoriaDAO`, `auditoria_operaciones`, `Login.aspx.vb`, BLL y DAO. |
| RF-26 | Mostrar indicadores del tablero: préstamos vigentes, cartera pendiente, mora, clientes activos, clientes en mora, cartera por origen y pagos del mes. | `Default.aspx.vb`, `PrestamoBLL.KPIs`. |
| RF-27 | Permitir la extensión del motor de cálculo mediante nuevas clases derivadas y atributos de metadatos. | `MetodoCalculoPrestamo`, `MetodoCalculoAttribute`, `App_Code/Calculo`. |

## 5. Requerimientos no funcionales

| ID | Requerimiento | Trazabilidad / criterio |
| --- | --- | --- |
| RNF-01 | Arquitectura organizada en capas de presentación, negocio, datos y entidades. | Carpetas raíz, `App_Code/Negocio`, `App_Code/Datos`, `App_Code/Entidades`. |
| RNF-02 | Desarrollo orientado a objetos con abstracción para el motor de cálculo. | `MetodoCalculoPrestamo` y sus cinco implementaciones. |
| RNF-03 | Base de datos relacional MySQL/MariaDB con integridad referencial. | `Database/empresa_financiera.sql`, claves foráneas InnoDB. |
| RNF-04 | Consultas parametrizadas en la capa de datos. | DAO en `App_Code/Datos`. |
| RNF-05 | Validación de datos en cliente y servidor. | `Scripts/financiero.js`, `ValidacionBLL`, BLL y code-behind. |
| RNF-06 | Manejo de errores y mensajes comprensibles para el usuario. | Bloques `Try/Catch`, `MostrarAlerta`, `ResultadoOperacion.Mensaje`. |
| RNF-07 | Control de acceso según roles, verificado en servidor incluso si los botones están ocultos. | `PaginaProtegida.ExigirRol`, `TieneRol`, eventos de acción. |
| RNF-08 | Contraseñas almacenadas con PBKDF2-SHA256, sal por usuario e iteraciones configuradas. | `SeguridadBLL`, `migracion_v3.sql`. |
| RNF-09 | Protección de sesión y formularios mediante `ViewStateUserKey` vinculado a la sesión. | `PaginaProtegida.OnInit`. |
| RNF-10 | Operaciones financieras críticas ejecutadas en transacciones. | `PagoDAO.RegistrarPago`, `PagoAnticipadoDAO`, `SolicitudDAO`, `PrestamoDAO`. |
| RNF-11 | Registro de operaciones relevantes con usuario, entidad, acción, detalle y fecha. | `AuditoriaDAO.Registrar`. |
| RNF-12 | Diseño responsivo y compatible con Bootstrap 3.4.1. | `Site.master`, hojas de estilo y `packages.config`. |
| RNF-13 | Separación entre presentación, lógica de negocio y acceso a datos. | Capas descritas en [Arquitectura.md](Arquitectura.md). |
| RNF-14 | Migraciones idempotentes para actualizar bases existentes sin destruir datos. | `Database/migracion_v2.sql` a `migracion_v5.sql`. |
| RNF-15 | El script completo de base de datos solo debe usarse en entornos de desarrollo o entrega académica. | Advertencia en `empresa_financiera.sql` por uso de `DROP TABLE`. |
| RNF-16 | En producción se debe usar HTTPS, `debug=false` y cadena de conexión protegida. | `Web.config`, [ManualTecnico.md](ManualTecnico.md). |

## 6. Reglas de negocio principales

### 6.1 Parámetros de simulación y solicitud

| Regla | Valor |
| --- | --- |
| Monto | Mayor que `0.00` y hasta `999,999,999.99`. |
| Tasa anual | Mayor que `0` y hasta `100`. |
| Plazo | De `1` a `600` meses. |
| Periodicidades | `MENSUAL`, `BIMESTRAL`, `TRIMESTRAL`, `SEMESTRAL`, `ANUAL`. |
| Meses por periodicidad | 1, 2, 3, 6 y 12 respectivamente. |
| Divisibilidad | El plazo en meses debe ser múltiplo de los meses de la periodicidad. |
| Cantidad de cuotas | `Plazo / Meses por periodicidad`. |
| Tipos de tasa | `FIJA` o `VARIABLE`. |

### 6.2 Cargos y neto desembolsado

```text
Comision = REDONDEAR(MontoAprobado * PorcentajeComision / 100, 2)
NetoDesembolsado = MontoAprobado - Comision - GastosAsociados
CostoTotal = TotalPagar + Comision + GastosAsociados - MontoAprobado
```

La TIE se calcula por TIR sobre el flujo real: salida inicial igual al neto desembolsado y entradas iguales a las cuotas. La tasa periódica se anualiza según `PeriodosPorAnio`. Implementación: `CalculadoraTIE.Calcular`.

### 6.3 Mora

```text
Mora = 0 si FechaPago <= FechaVencimiento
Mora = REDONDEAR(MontoCuota * 0.02 * DiasAtraso / 30, 2)
```

La mora es simple y no genera intereses sobre intereses.

### 6.4 Estados de solicitud

```text
SOLICITUD -> EN_EVALUACION -> APROBADO | RECHAZADO
APROBADO -> RECHAZADO | FORMALIZADO
```

### 6.5 Estados de préstamo

```text
APROBADO -> DESEMBOLSADO -> VIGENTE -> EN_MORA -> VIGENTE
VIGENTE | EN_MORA -> PAGADO | REFINANCIADO | CANCELADO
```

`CANCELADA` es un estado de cuota agregado en `migracion_v5.sql`; el préstamo usa `CANCELADO`.

### 6.6 Métodos de cálculo

El catálogo contiene cinco métodos: `MetodoFrances`, `MetodoAleman`, `MetodoAmericano`, `InteresSimple` e `InteresCompuesto`. Los metadatos de `MetodoCalculoAttribute` informan la aptitud contractual sugerida, pero los flujos de solicitud, formalización, desembolso y refinanciamiento validan pertenencia al catálogo mediante `EsMetodoValido`.

## 7. Matriz de trazabilidad

| Requerimiento | Pantalla | Capa de negocio | Capa de datos |
| --- | --- | --- | --- |
| RF-01, RF-02 | `Clientes.aspx` | `ClienteBLL`, `ValidacionBLL` | `ClienteDAO`, `UbicacionDAO` |
| RF-03 | `Productos.aspx` | `ProductoBLL` | `ProductoDAO` |
| RF-04 a RF-07 | `Solicitudes.aspx` | `SolicitudBLL`, `CalculadoraTIE` | `SolicitudDAO` |
| RF-08 a RF-10 | `Simulador.aspx` | `MetodoCalculoPrestamo`, `PrestamoBLL` | No requiere persistencia |
| RF-11, RF-19 | `Prestamos.aspx` | `PrestamoBLL` | `PrestamoDAO` |
| RF-12 a RF-18 | `Pagos.aspx` | `PagoBLL`, `SeguridadBLL` | `PagoDAO`, `PagoAnticipadoDAO` |
| RF-20, RF-21 | `Pagos.aspx`, `Prestamos.aspx` | `PagoBLL`, `PrestamoBLL` | `PagoDAO`, `ReporteDAO` |
| RF-22 | `Reportes.aspx` | `Reportes.aspx.vb` | `ReporteDAO` |
| RF-23 a RF-25 | `Login.aspx`, `Usuarios.aspx` | `UsuarioBLL`, `SeguridadBLL`, `PaginaProtegida` | `UsuarioDAO`, `AuditoriaDAO` |
| RF-26 | `Default.aspx` | `PrestamoBLL` | `PrestamoDAO` |
| RF-27 | `Simulador.aspx`, `Productos.aspx` | `MetodoCalculoPrestamo` | `productos_financieros.metodo_calculo` |
