# Diagrama de clases — FINATECH

## 1. Propósito

Este documento describe la estructura de clases del Sistema de Gestión para Empresas Financieras. El modelo cubre entidades de dominio, capa de negocio, capa de datos, infraestructura de seguridad y estrategias de cálculo.

La implementación real usa VB.NET dentro de `App_Code`; las clases se agrupan por carpeta lógica y no mediante ensamblados independientes.

## 2. Diagrama de clases principal

```mermaid
classDiagram
direction LR

class PaginaProtegida {
  #OnInit(e) void
  #OnPreInit(e) void
  #TieneRol(roles) Boolean
  #ExigirRol(roles) void
  #UsuarioActual Usuario
  #ViewStateUserKey String
}

class Usuario {
  +Integer Id
  +String Cedula
  +String NombreUsuario
  +String NombreCompleto
  +String Correo
  +String Rol
  +Boolean Activo
  +String ClaveHash
}

class Cliente {
  +Integer Id
  +String Cedula
  +String TipoPersona
  +String PrimerNombre
  +String SegundoNombre
  +String PrimerApellido
  +String SegundoApellido
  +String Sexo
  +String EstadoCivil
  +Date FechaNacimiento
  +String Correo
  +String Telefono
  +Decimal Ingresos
  +Integer ProvinciaId
  +Integer DistritoId
  +Integer CorregimientoId
  +Boolean Activo
}

class ProductoFinanciero {
  +Integer Id
  +String Nombre
  +String Descripcion
  +Decimal Tasa
  +Integer PlazoMinimo
  +Integer PlazoMaximo
  +String Periodicidad
  +Decimal ComisionPorcentaje
  +Decimal ComisionFija
  +Decimal GastosFijos
  +String MetodoCalculo
  +Boolean Activo
}

class Solicitud {
  +Integer Id
  +String NumeroSolicitud
  +Integer ClienteId
  +Integer ProductoId
  +Decimal MontoSolicitado
  +Decimal TasaSolicitada
  +Integer Plazo
  +String Periodicidad
  +String MetodoCalculo
  +String Estado
  +Decimal MontoAprobado
  +Decimal TasaAprobada
  +String Observacion
  +Date FechaRegistro
}

class Prestamo {
  +Integer Id
  +String NumeroPrestamo
  +Integer SolicitudId
  +Integer ClienteId
  +Integer ProductoId
  +Decimal MontoAprobado
  +Decimal NetoDesembolsado
  +Decimal Tasa
  +Integer Plazo
  +String Periodicidad
  +String MetodoCalculo
  +Decimal SaldoCapital
  +Decimal CostoTotal
  +Decimal TasaEfectiva
  +String Estado
  +Date FechaAprobacion
  +Date FechaDesembolso
  +Date FechaCancelacion
}

class Cuota {
  +Integer Id
  +Integer PrestamoId
  +Integer NumeroCuota
  +Date FechaVencimiento
  +Decimal Capital
  +Decimal Interes
  +Decimal CuotaTotal
  +Decimal Saldo
  +String Estado
}

class Pago {
  +Integer Id
  +Integer PrestamoId
  +Integer CuotaId
  +Date FechaPago
  +Decimal Monto
  +Decimal InteresCobrado
  +Decimal CapitalAbonado
  +Decimal MoraCobrada
  +String FormaPago
  +String TipoPago
  +String Observacion
  +Integer UsuarioId
}

class Auditoria {
  +Integer Id
  +Integer UsuarioId
  +String Accion
  +String Tabla
  +Integer RegistroId
  +Date Fecha
  +String Detalle
}

class ResultadoOperacion {
  +Boolean Exito
  +String Mensaje
  +Decimal NuevoSaldo
  +Integer IdRegistro
  +Decimal MontoCobrado
  +Integer NumeroCuota
  +Decimal MontoAbonadoCapital
  +Decimal InteresCobrado
  +Decimal MoraCobrada
  +String TipoPago
  +Integer CuotasRestantes
}

class ResumenCostosFinancieros {
  +Decimal NetoDesembolsado
  +Decimal TotalPagar
  +Decimal CostoTotal
  +Decimal TasaEfectiva
}

class MetodoCalculoOpcion {
  +String Clave
  +String Etiqueta
  +Integer Orden
  +Boolean AptoContratoSiempre
  +Integer PlazoMaximoContrato
  +String MotivoNoAptoContrato
}

class SeguridadBLL {
  +Integer IteracionesPbkdf2
  +Integer LongitudSal
  +Integer LongitudHash
  +String PrefijoPbkdf2
  +HashClave(clave) String
  +VerificarClave(clave, hash) Boolean
  +NecesitaActualizar(hash) Boolean
}

class ValidacionBLL {
  +Requerido(valor, campo) void
  +NumeroPositivo(valor, campo) void
  +EnteroPositivo(valor, campo) void
  +RangoFechas(inicio, fin) void
  +Cedula(valor) void
  +Correo(valor) void
}

class ClienteBLL {
  +Listar() DataTable
  +ObtenerPorId(id) Cliente
  +Insertar(cliente, usuario) ResultadoOperacion
  +Actualizar(cliente, usuario) ResultadoOperacion
  +CambiarEstado(id, activo, usuario) ResultadoOperacion
}

class ProductoBLL {
  +Listar() DataTable
  +ListarActivos() DataTable
  +ObtenerPorId(id) ProductoFinanciero
  +Guardar(producto, usuario) ResultadoOperacion
}

class SolicitudBLL {
  +Listar() DataTable
  +ObtenerDetalle(id) DataTable
  +Registrar(solicitud, usuario) ResultadoOperacion
  +Evaluar(id, aprobada, monto, tasa, observacion, usuario) ResultadoOperacion
  +Formalizar(id, usuario) ResultadoOperacion
}

class PrestamoBLL {
  +ValidarSimulacion(parametros) ResultadoOperacion
  +Listar() DataTable
  +Listar(estado, cedula) DataTable
  +ListarCuotas(prestamoId) DataTable
  +ObtenerDetalle(prestamoId) DataTable
  +Desembolsar(prestamoId, fecha, formaPago, observacion, usuario) ResultadoOperacion
  +Refinanciar(prestamoId, parametros, usuario) ResultadoOperacion
  +KPIs() DataTable
  +FormatoMoneda(valor) String
}

class PagoBLL {
  +ListarCuotasCobrables(prestamoId) DataTable
  +ObtenerCuotaCobrable(prestamoId, cuotaId) Cuota
  +CalcularMora(montoCuota, fechaVencimiento) Decimal
  +ActualizarEstadosVencidos(prestamoId) void
  +Registrar(pago, usuario) ResultadoOperacion
  +ObtenerResumenAnticipo(prestamoId, monto) ResultadoOperacion
  +RegistrarPagoAnticipado(prestamoId, monto, observacion, usuario) ResultadoOperacion
  +ObtenerResumenCancelacion(prestamoId) ResultadoOperacion
  +CancelarAnticipadamente(prestamoId, observacion, usuario) ResultadoOperacion
  +Historial(prestamoId) DataTable
  +BuscarPrestamo(busqueda) DataTable
  +ListarPrestamosDesembolsados() DataTable
}

class UsuarioBLL {
  +Autenticar(usuario, clave) ResultadoOperacion
  +Listar() DataTable
  +ObtenerPorId(id) Usuario
  +Crear(usuario, clave, usuarioActual) ResultadoOperacion
  +Modificar(usuario, clave, usuarioActual) ResultadoOperacion
  +CambiarEstado(id, activo, usuarioActual) ResultadoOperacion
  +DestinoPorRol(rol) String
}

class ConexionBD {
  +String CadenaConexion
  +Abrir() MySqlConnection
  +TraerTabla(sql, parametros) DataTable
  +Ejecutar(sql, parametros) Integer
  +ValorEscalar(sql, parametros) Object
}

class ClienteDAO {
  +Listar() DataTable
  +ExisteCedula(cedula, excluirId) Boolean
  +ListarActivos() DataTable
  +ObtenerPorId(id) Cliente
  +Insertar(cliente) Integer
  +Actualizar(cliente) Boolean
  +CambiarEstado(id, activo) Boolean
}

class ProductoDAO {
  +Listar() DataTable
  +ListarActivos() DataTable
  +ObtenerPorId(id) ProductoFinanciero
  +Insertar(producto) Integer
  +Actualizar(producto) Boolean
  +CambiarEstado(id, activo) Boolean
}

class SolicitudDAO {
  +Listar() DataTable
  +ObtenerPorId(id) Solicitud
  +Insertar(solicitud) Integer
  +ActualizarEvaluacion(solicitud) Boolean
  +ActualizarEstado(id, estado) Boolean
  +ObtenerDetalle(id) DataTable
}

class PrestamoDAO {
  +Listar() DataTable
  +BuscarPorNumero(numero) Prestamo
  +ListarFiltrado(estado, cedula) DataTable
  +ListarCuotas(prestamoId) DataTable
  +ObtenerDetalle(prestamoId) DataTable
  +Insertar(prestamo, cuotas) Integer
  +Desembolsar(prestamoId, fecha, formaPago, observacion) Boolean
  +Refinanciar(prestamoId, prestamoNuevo, cuotas) Integer
  +ActualizarSaldo(prestamoId, saldo) Boolean
  +Cancelar(prestamoId, fecha, observacion) Boolean
}

class PagoDAO {
  +Decimal PorcentajeMoraMensual
  +ListarCuotasCobrables(prestamoId) DataTable
  +CalcularMora(montoCuota, fechaVencimiento, fechaPago) Decimal
  +ActualizarEstadosVencidos(prestamoId) void
  +Registrar(pago) Integer
  +Historial(prestamoId) DataTable
}

class PagoAnticipadoDAO {
  +ObtenerResumenAnticipo(prestamoId, monto) ResultadoOperacion
  +RegistrarPagoAnticipado(prestamoId, monto, observacion, usuarioId) ResultadoOperacion
  +ObtenerResumenCancelacion(prestamoId) ResultadoOperacion
  +CancelarAnticipadamente(prestamoId, observacion, usuarioId) ResultadoOperacion
}

class UsuarioDAO {
  +Autenticar(usuario, claveHash) Usuario
  +Listar() DataTable
  +ObtenerPorId(id) Usuario
  +ObtenerPorUsuario(usuario) Usuario
  +Insertar(usuario) Integer
  +Actualizar(usuario) Boolean
  +CambiarEstado(id, activo) Boolean
  +ActualizarClaveHash(id, hash) Boolean
}

class ReporteDAO {
  +PrestamosPorEstado(estado, inicio, fin) DataTable
  +Saldos(inicio, fin) DataTable
  +Pagos(inicio, fin) DataTable
  +EstadoCuenta(busqueda) DataTable
  +DistribucionMetodos(inicio, fin) DataTable
  +ResumenGeneral(inicio, fin) DataTable
  +CuotasVencidas(inicio, fin) DataTable
  +Clientes(inicio, fin) DataTable
  +Amortizacion(prestamoId) DataTable
}

class AuditoriaDAO {
  +Registrar(usuario, accion, tabla, registroId, detalle) void
  +Listar(filtros) DataTable
}

class UbicacionDAO {
  +Provincias() DataTable
  +Distritos(provinciaId) DataTable
  +Corregimientos(distritoId) DataTable
}

class MetodoCalculoPrestamo {
  <<abstract>>
  +String Clave
  +String Etiqueta
  +CalcularCuotaReferencia(monto, tasa, plazo, periodicidad) Decimal
  +GenerarAmortizacion(parametros) ListaCuotas
  +Crear(clave) MetodoCalculoPrestamo
  +ListarOpcionesMetodo() ListaOpciones
  +MetodoPorDefecto() MetodoCalculoPrestamo
  +EsMetodoValido(clave, plazo) Boolean
}

class MetodoCalculoAttribute {
  +String Clave
  +String Etiqueta
  +Integer Orden
  +Boolean AptoContratoSiempre
  +Integer PlazoMaximoContrato
  +String MotivoNoAptoContrato
}

class MetodoFrances
class MetodoAleman
class MetodoAmericano
class InteresSimple
class InteresCompuesto
class CuotaPrestamo
class CalculadoraTIE

MetodoCalculoPrestamo <|-- MetodoFrances
MetodoCalculoPrestamo <|-- MetodoAleman
MetodoCalculoPrestamo <|-- MetodoAmericano
MetodoCalculoPrestamo <|-- InteresSimple
MetodoCalculoPrestamo <|-- InteresCompuesto

PaginaProtegida <|-- Default
PaginaProtegida <|-- Clientes
PaginaProtegida <|-- Productos
PaginaProtegida <|-- Solicitudes
PaginaProtegida <|-- Prestamos
PaginaProtegida <|-- Pagos
PaginaProtegida <|-- Simulador
PaginaProtegida <|-- Reportes
PaginaProtegida <|-- Usuarios

ClienteBLL ..> ClienteDAO : usa
ClienteBLL ..> ValidacionBLL : usa
ProductoBLL ..> ProductoDAO : usa
SolicitudBLL ..> SolicitudDAO : usa
SolicitudBLL ..> MetodoCalculoPrestamo : usa
PrestamoBLL ..> PrestamoDAO : usa
PrestamoBLL ..> MetodoCalculoPrestamo : usa
PagoBLL ..> PagoDAO : usa
PagoBLL ..> PagoAnticipadoDAO : usa
UsuarioBLL ..> UsuarioDAO : usa
UsuarioBLL ..> SeguridadBLL : usa
ReporteDAO ..> ConexionBD : usa
AuditoriaDAO ..> ConexionBD : usa

ClienteDAO ..> ConexionBD : usa
ProductoDAO ..> ConexionBD : usa
SolicitudDAO ..> ConexionBD : usa
PrestamoDAO ..> ConexionBD : usa
PagoDAO ..> ConexionBD : usa
PagoAnticipadoDAO ..> ConexionBD : usa
UsuarioDAO ..> ConexionBD : usa
UbicacionDAO ..> ConexionBD : usa

Cliente "1" --> "0..*" Solicitud : solicita
Cliente "1" --> "0..*" Prestamo : titulariza
ProductoFinanciero "1" --> "0..*" Solicitud : define
ProductoFinanciero "1" --> "0..*" Prestamo : origina
Solicitud "1" --> "0..1" Prestamo : formaliza
Prestamo "1" --> "0..*" Cuota : amortiza
Prestamo "1" --> "0..*" Pago : recibe
Cuota "1" --> "0..1" Pago : cancela
Usuario "1" --> "0..*" Auditoria : registra
Usuario "1" --> "0..*" Prestamo : opera
MetodoCalculoAttribute "1" --> "1" MetodoCalculoPrestamo : describe
MetodoCalculoPrestamo ..> CuotaPrestamo : genera
CalculadoraTIE ..> ResumenCostosFinancieros : produce
```

## 3. Entidades de dominio

| Clase | Responsabilidad | Correspondencia principal |
|---|---|---|
| `Usuario` | Identidad, rol, estado y credencial de acceso. | tabla `usuarios` |
| `Cliente` | Datos personales, ubicación e ingresos del cliente. | tabla `clientes` |
| `ProductoFinanciero` | Parámetros configurables del producto. | tabla `productos_financieros` |
| `Solicitud` | Requerimiento crediticio y su evaluación. | tabla `solicitudes` |
| `Prestamo` | Obligación formalizada, saldos y estado. | tabla `prestamos` |
| `Cuota` | Vencimiento, distribución de capital e intereses. | tabla `cuotas` |
| `Pago` | Movimiento de cobro, anticipo o cancelación. | tabla `pagos` |
| `Auditoria` | Trazabilidad de operaciones sensibles. | tabla `auditoria` |

`Cuota` y `Auditoria` se modelan como conceptos del dominio y se materializan en `DataTable` y DAO; no están declaradas como clases en `App_Code\Entidades\Entidades.vb`.

## 4. Capa de negocio

| Clase | Responsabilidad | Resultados típicos |
|---|---|---|
| `PaginaProtegida` | Autenticación de página, roles y protección de `ViewState`. | Redirección o acceso autorizado. |
| `SeguridadBLL` | Generación y verificación de claves PBKDF2-SHA256. | Hash seguro y verificación heredada. |
| `ValidacionBLL` | Validaciones reutilizables de campos y rangos. | Excepciones de validación. |
| `ClienteBLL` | Reglas de clientes y auditoría. | `ResultadoOperacion`. |
| `ProductoBLL` | Reglas del catálogo de productos. | `ResultadoOperacion`. |
| `SolicitudBLL` | Evaluación, aprobación y formalización. | Solicitud y préstamo generado. |
| `PrestamoBLL` | Consultas, desembolso, refinanciación y KPIs. | `DataTable` y `ResultadoOperacion`. |
| `PagoBLL` | Cobro, mora, anticipo y cancelación. | `ResultadoOperacion`. |
| `UsuarioBLL` | Autenticación y administración de usuarios. | `ResultadoOperacion`. |

## 5. Capa de datos

Todos los DAO usan `ConexionBD`, que lee la cadena `FinancieroDB` desde `Web.config`. Las operaciones se ejecutan con parámetros para evitar concatenación directa de valores del usuario.

| Clase | Operaciones representativas |
|---|---|
| `ConexionBD` | `Abrir`, `TraerTabla`, `Ejecutar`, `ValorEscalar`. |
| `ClienteDAO` | `Listar`, `ExisteCedula`, `ListarActivos`, `ObtenerPorId`, `Insertar`, `Actualizar`, `CambiarEstado`. |
| `ProductoDAO` | `Listar`, `ListarActivos`, `ObtenerPorId`, `Insertar`, `Actualizar`. |
| `SolicitudDAO` | `Listar`, `Insertar`, `ActualizarEvaluacion`, `ActualizarEstado`, `ObtenerDetalle`. |
| `PrestamoDAO` | `Listar`, `BuscarPorNumero`, `ListarFiltrado`, `ListarCuotas`, `ObtenerDetalle`, `Insertar`, `Desembolsar`, `Refinanciar`, `Cancelar`. |
| `PagoDAO` | `ListarCuotasCobrables`, `CalcularMora`, `ActualizarEstadosVencidos`, `Registrar`, `Historial`. |
| `PagoAnticipadoDAO` | `ObtenerResumenAnticipo`, `RegistrarPagoAnticipado`, `ObtenerResumenCancelacion`, `CancelarAnticipadamente`. |
| `UsuarioDAO` | `ObtenerPorUsuario`, `Insertar`, `Actualizar`, `CambiarEstado`, `ActualizarClaveHash`. |
| `ReporteDAO` | Consultas de reportes por estado, saldos, pagos, vencidas y amortización. |
| `AuditoriaDAO` | `Registrar`, `Listar`. |
| `UbicacionDAO` | Cascada provincia, distrito y corregimiento. |

## 6. Estrategias de cálculo

`MetodoCalculoPrestamo` define la interfaz común para los métodos de amortización. Cada implementación concreta calcula cuotas y genera su tabla de amortización.

| Método | Clave | Característica principal |
|---|---|---|
| `MetodoFrances` | `FRANCES` | Cuota constante; intereses altos al inicio y capital creciente. |
| `MetodoAleman` | `ALEMAN` | Capital constante; cuota decreciente. |
| `MetodoAmericano` | `AMERICANO` | Paga intereses durante el plazo y capital al vencimiento. |
| `InteresSimple` | `INTERES_SIMPLE` | Interés lineal sobre capital, tasa y tiempo. |
| `InteresCompuesto` | `INTERES_COMPUESTO` | Capitaliza intereses en cada período. |

`MetodoCalculoAttribute` aporta metadata para el catálogo: `Clave`, `Etiqueta`, `Orden`, `AptoContratoSiempre`, `PlazoMaximoContrato` y `MotivoNoAptoContrato`. El registro se obtiene por reflexión con registro manual de respaldo.

`CalculadoraTIE` toma el flujo de caja del préstamo y calcula la tasa efectiva interna por bisección, usando el neto desembolsado como salida inicial.

## 7. Reglas de diseño

- Las páginas no acceden directamente a DAO; delegan en la capa de negocio.
- Las operaciones sensibles devuelven `ResultadoOperacion` con mensaje y datos de saldo.
- La lógica de redondeo usa dos decimales con `MidpointRounding.AwayFromZero`.
- La última cuota absorbe el residuo para dejar saldo final `0.00`.
- La mora usa `PorcentajeMoraMensual = 0.02D` y se prorratea a 30 días.
- La autorización se aplica dos veces: menú en `Site.master.vb` y página mediante `ExigirRol`.
- La sesión se protege con `ViewStateUserKey = Session.SessionID`.
- La auditoría se registra desde la capa de negocio con el usuario activo.
