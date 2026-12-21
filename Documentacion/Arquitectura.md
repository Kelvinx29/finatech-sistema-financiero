# Arquitectura del sistema — FINATECH

## 1. Propósito

Este documento describe la arquitectura del Sistema de Gestión para Empresas Financieras (FINATECH): tecnologías, capas, componentes, flujos principales, modelo de datos, estrategias de cálculo, seguridad y decisiones de diseño.

La arquitectura está definida por la implementación existente en ASP.NET Web Forms con VB.NET, .NET Framework 4.8 y MySQL.

## 2. Visión general

FINATECH es una aplicación web de escritorio corporativo para la gestión de clientes, solicitudes, préstamos, pagos, simulaciones, reportes y usuarios. La interfaz usa Web Forms con Bootstrap y jQuery; la lógica de negocio se concentra en `App_Code\Negocio`, el acceso a datos en `App_Code\Datos` y los cálculos financieros en `App_Code\Calculo`.

### 2.1 Stack tecnológico

| Nivel | Tecnología | Evidencia |
|---|---|---|
| Presentación | ASP.NET Web Forms, VB.NET, Master Pages, Web Controls. | Archivos `.aspx`, `.aspx.vb`, `Site.master`. |
| Interfaz cliente | Bootstrap 3.4.1, jQuery 3.7.0, ScriptManager/MSAjax. | `packages.config`, `Scripts\financiero.js`. |
| Servidor | .NET Framework 4.8, IIS o IIS Express. | `Web.config`. |
| Negocio | Clases VB.NET en `App_Code\Negocio`. | BLL, seguridad y validación. |
| Cálculo | Estrategias financieras y calculadora TIE. | `App_Code\Calculo`. |
| Datos | MySQL/MariaDB con `MySql.Data.dll`. | `Web.config`, `Bin\MySql.Data.dll`. |
| Persistencia | Scripts SQL y migraciones incrementales. | `Database`. |

## 3. Diagrama de capas

```mermaid
flowchart TB
    U([Usuario]) --> UI

    subgraph Presentacion[Presentación]
        UI[Páginas .aspx y .aspx.vb]
        Master[Site.master]
        Base[PaginaProtegida]
        JS[financiero.js]
    end

    subgraph Negocio[Negocio]
        BLL[ClienteBLL, ProductoBLL, SolicitudBLL]
        BLL2[PrestamoBLL, PagoBLL, UsuarioBLL]
        SEG[SeguridadBLL, ValidacionBLL]
        AUD[Auditoría transversal]
    end

    subgraph Calculo[Cálculo financiero]
        STR[Estrategias de amortización]
        REG[MetodoCalculoPrestamo]
        TIE[CalculadoraTIE]
    end

    subgraph Datos[Datos]
        DAO[DAO por dominio]
        CON[ConexionBD]
    end

    subgraph Dominio[Dominio]
        ENT[Entidades y resultados]
    end

    subgraph Persistencia[Persistencia]
        DB[(MySQL empresa_financiera)]
        SQL[Scripts y migraciones]
    end

    UI --> Master
    UI --> Base
    UI --> JS
    UI --> BLL
    UI --> BLL2
    BLL --> SEG
    BLL2 --> SEG
    BLL --> AUD
    BLL2 --> AUD
    BLL --> DAO
    BLL2 --> DAO
    BLL --> REG
    BLL2 --> REG
    REG --> STR
    REG --> TIE
    DAO --> CON
    DAO --> ENT
    BLL --> ENT
    CON --> DB
    SQL --> DB
```

## 4. Responsabilidades por capa

| Capa | Responsabilidad | No debe hacer |
|---|---|---|
| Presentación | Capturar entradas, mostrar datos, respetar roles y mostrar mensajes. | Ejecutar SQL o calcular reglas financieras complejas. |
| Negocio | Validar reglas, coordinar DAO y cálculos, construir `ResultadoOperacion`, auditar. | Generar HTML ni abrir conexiones directamente. |
| Cálculo | Calcular cuotas, amortizaciones, costos y TIE. | Acceder a base de datos ni depender de controles Web Forms. |
| Datos | Ejecutar consultas parametrizadas y mapear resultados. | Definir reglas de negocio ni decidir permisos. |
| Dominio | Representar entidades y objetos de resultado. | Contener lógica de persistencia. |
| Persistencia | Definir esquema, datos iniciales y migraciones. | Contener lógica de aplicación. |

## 5. Estructura física

| Ruta | Contenido |
|---|---|
| Raíz del proyecto | Páginas `.aspx`, code-behind `.aspx.vb`, `Web.config`, `packages.config`. |
| `App_Code\Entidades` | Clases de entidades y resultados. |
| `App_Code\Negocio` | BLL, seguridad, validación y base de páginas protegidas. |
| `App_Code\Datos` | DAO y acceso a MySQL. |
| `App_Code\Calculo` | Estrategias de cálculo y metadata. |
| `Scripts` | JavaScript de apoyo a la interfaz. |
| `Bin` | Ensamblados dependientes, incluido `MySql.Data.dll`. |
| `Database` | Esquema, datos de prueba y migraciones. |
| `Documentacion` | Documentación funcional, técnica y de usuario. |

## 6. Componentes de presentación

| Página | Función | Roles |
|---|---|---|
| `Login.aspx` | Autenticación y creación de sesión. | Público |
| `Default.aspx` | Tablero de indicadores. | Todos los roles autenticados |
| `Clientes.aspx` | Consulta y mantenimiento de clientes. | Administrador, Oficial de crédito, Consulta |
| `Productos.aspx` | Catálogo de productos financieros. | Administrador |
| `Solicitudes.aspx` | Registro, evaluación y formalización de solicitudes. | Administrador, Oficial de crédito |
| `Prestamos.aspx` | Consulta, detalle, desembolso, cuotas y refinanciación. | Todos los roles autenticados |
| `Pagos.aspx` | Cobro, anticipo y cancelación anticipada. | Administrador, Cajero, Consulta |
| `Simulador.aspx` | Simulación y comparación de métodos. | Administrador, Oficial de crédito, Consulta |
| `Reportes.aspx` | Generación de reportes operativos y financieros. | Todos los roles autenticados |
| `Usuarios.aspx` | Administración de usuarios. | Administrador |

`Site.master.vb` controla la visibilidad del menú. Cada página protegida complementa esa validación con `ExigirRol` en el code-behind.

## 7. Flujo de solicitud protegida

```mermaid
sequenceDiagram
    actor U as Usuario
    participant P as Página Web Forms
    participant B as PaginaProtegida
    participant S as Session
    participant N as BLL
    participant D as DAO
    participant DB as MySQL

    U->>P: Solicita URL o ejecuta postback
    P->>B: OnInit y OnPreInit
    B->>S: Lee Session("UsuarioActual")
    alt Sin sesión
        B-->>U: Redirect a Login.aspx
    else Sesión activa
        B->>B: TieneRol y ExigirRol
        P->>N: Llama método de negocio
        N->>N: ValidacionBLL y reglas
        N->>D: Llama DAO
        D->>DB: Consulta o transacción parametrizada
        DB-->>D: Resultado
        D-->>N: DataTable, entidad o escalar
        N-->>P: ResultadoOperacion o datos
        P-->>U: Interfaz actualizada
    end
```

## 8. Modelo de seguridad

### 8.1 Autenticación

- El modo de autenticación de ASP.NET es `None`; la autenticación es propia de la aplicación.
- `Login.aspx.vb` invoca `UsuarioBLL.Autenticar`.
- `SeguridadBLL` usa PBKDF2-SHA256 con 120000 iteraciones, sal de 16 bytes y hash de 32 bytes.
- El formato almacenado es `PBKDF2$iteraciones$sal_base64$hash_base64`.
- Los hashes SHA-256 heredados se verifican y migran automáticamente al iniciar sesión correctamente.
- La sesión activa se guarda en `Session("UsuarioActual")`.

### 8.2 Autorización

- Menú filtrado en `Site.master.vb`.
- Acceso a páginas filtrado con `PaginaProtegida.ExigirRol`.
- Botones de escritura ocultos para roles de solo consulta, por ejemplo en `Pagos.aspx`.
- `Clientes.aspx` oculta `pnlRegistro` y `btnGuardar` para el rol Consulta.
- `Usuarios.aspx` está restringido a `ADMINISTRADOR`.

### 8.3 Protección adicional

- `ViewStateUserKey = Session.SessionID`.
- `httpOnlyCookies="true"` y `sameSite="Lax"`.
- `customErrors mode="RemoteOnly"`.
- Consultas parametrizadas desde DAO.
- Auditoría de operaciones sensibles mediante `AuditoriaDAO.Registrar`.
- Validación de entradas en `ValidacionBLL` y reglas específicas de BLL.

## 9. Modelo de datos lógico

```mermaid
erDiagram
    CLIENTES ||--o{ SOLICITUDES : presenta
    CLIENTES ||--o{ PRESTAMOS : titulariza
    PRODUCTOS_FINANCIEROS ||--o{ SOLICITUDES : define
    PRODUCTOS_FINANCIEROS ||--o{ PRESTAMOS : origina
    SOLICITUDES ||--o| PRESTAMOS : formaliza
    PRESTAMOS ||--o{ CUOTAS : amortiza
    PRESTAMOS ||--o{ PAGOS : recibe
    CUOTAS ||--o{ PAGOS : cancela
    USUARIOS ||--o{ AUDITORIA : registra
    USUARIOS ||--o{ PRESTAMOS : opera
    PROVINCIAS ||--o{ DISTRITOS : contiene
    DISTRITOS ||--o{ CORREGIMIENTOS : contiene
    CORREGIMIENTOS ||--o{ CLIENTES : ubica
```

Las tablas principales son `usuarios`, `clientes`, `productos_financieros`, `solicitudes`, `prestamos`, `cuotas`, `pagos`, `auditoria` y las tablas de ubicación geográfica.

El esquema final se obtiene aplicando `Database\empresa_financiera.sql` y las migraciones `migracion_v2.sql` a `migracion_v5.sql`. Para detalles de columnas y tipos, consultar `Documentacion\DiccionarioDatos.md`, `Documentacion\ModeloLogico.md` y `Documentacion\ModeloER.md`.

## 10. Estados del proceso crediticio

```mermaid
stateDiagram-v2
    [*] --> SOLICITADA
    SOLICITADA --> APROBADA: aprobar
    SOLICITADA --> RECHAZADA: rechazar
    APROBADA --> FORMALIZADA: formalizar
    FORMALIZADA --> APROBADO: crear préstamo
    APROBADO --> VIGENTE: desembolsar
    VIGENTE --> PAGADO: saldo cancelado
    VIGENTE --> CANCELADA: cancelación anticipada
    VIGENTE --> REFINANCIADO: refinanciar
    REFINANCIADO --> [*]: préstamo original cerrado
    PAGADO --> [*]
    CANCELADA --> [*]
    RECHAZADA --> [*]
```

La tabla `cuotas` usa estados `PENDIENTE`, `PAGADA`, `VENCIDA`, `REFINANCIADA` y `CANCELADA`. La tabla `pagos` usa `tipo_pago` con valores `CUOTA`, `ANTICIPO` y `CANCELACION`.

## 11. Estrategia de cálculo financiero

### 11.1 Estructura

```mermaid
classDiagram
direction LR
class MetodoCalculoPrestamo {
  <<abstract>>
  +Crear(clave) MetodoCalculoPrestamo
  +ListarOpcionesMetodo() ListaOpciones
  +CalcularCuotaReferencia(monto, tasa, plazo, periodicidad) Decimal
  +GenerarAmortizacion(parametros) ListaCuotas
}
class MetodoCalculoAttribute
class MetodoFrances
class MetodoAleman
class MetodoAmericano
class InteresSimple
class InteresCompuesto
class CalculadoraTIE

MetodoCalculoPrestamo <|-- MetodoFrances
MetodoCalculoPrestamo <|-- MetodoAleman
MetodoCalculoPrestamo <|-- MetodoAmericano
MetodoCalculoPrestamo <|-- InteresSimple
MetodoCalculoPrestamo <|-- InteresCompuesto
MetodoCalculoAttribute --> MetodoCalculoPrestamo : metadata
CalculadoraTIE ..> MetodoCalculoPrestamo : usa flujo de caja
```

`MetodoCalculoAttribute` define `Clave`, `Etiqueta`, `Orden`, `AptoContratoSiempre`, `PlazoMaximoContrato` y `MotivoNoAptoContrato`. La metadata es informativa para catálogos y validaciones de adecuación; `MetodoCalculoPrestamo.EsMetodoValido` es la validación usada en los flujos operativos.

### 11.2 Reglas comunes

- Redondeo monetario: `Math.Round(valor, 2, MidpointRounding.AwayFromZero)`.
- Interés de cuota: saldo capital vigente multiplicado por la tasa del período.
- Capital de cuota: cuota menos interés, ajustado en la última cuota.
- Saldo: saldo anterior menos capital pagado, con piso `0.00`.
- Última cuota: absorbe cualquier residuo para cerrar el saldo en `0.00`.
- Neto desembolsado: `monto aprobado - comisión - gastos asociados`.
- TIE: TIR del flujo de caja, calculada por bisección.

## 12. Flujo de formalización y desembolso

```mermaid
sequenceDiagram
    actor O as Oficial de crédito
    participant S as Solicitudes.aspx
    participant SB as SolicitudBLL
    participant PB as PrestamoBLL
    participant MC as MetodoCalculoPrestamo
    participant PD as PrestamoDAO
    participant A as AuditoriaDAO
    participant DB as MySQL

    O->>S: Formaliza solicitud aprobada
    S->>SB: Formalizar(id, usuario)
    SB->>PB: Valida solicitud y parámetros
    PB->>MC: GenerarAmortizacion
    MC-->>PB: Cuotas
    PB->>PD: Insertar préstamo y cuotas
    PD->>DB: Transacción
    DB-->>PD: Confirmación
    SB->>A: Registrar acción FORMALIZAR
    SB-->>S: ResultadoOperacion
    O->>S: Desembolsa préstamo
    S->>PB: Desembolsar(id, fecha, formaPago, observacion)
    PB->>PD: Actualizar estado y fecha
    PD->>DB: Transacción
    PB->>A: Registrar acción DESEMBOLSAR
    PB-->>S: ResultadoOperacion
```

## 13. Flujo de cobro

```mermaid
sequenceDiagram
    actor C as Cajero
    participant PG as Pagos.aspx
    participant B as PagoBLL
    participant D as PagoDAO
    participant A as AuditoriaDAO
    participant DB as MySQL

    C->>PG: Busca préstamo
    PG->>B: BuscarPrestamo y ListarCuotasCobrables
    C->>PG: Selecciona cuota y registra pago
    PG->>B: ActualizarEstadosVencidos
    B->>D: Actualiza cuotas vencidas
    PG->>B: Registrar pago
    B->>D: Calcula mora y distribuye capital, intereses y mora
    D->>DB: Transacción de pago y actualización de saldo
    B->>A: Registrar acción PAGO
    B-->>PG: ResultadoOperacion con nuevo saldo
```

La mora se calcula con `montoCuota * 0.02 * dias / 30`, donde `0.02` corresponde a `PorcentajeMoraMensual = 0.02D` en `PagoDAO`.

## 14. Reportes

`Reportes.aspx.vb` despacha la generación según una clave de reporte:

| Clave | Reporte |
|---|---|
| `VIGENTE` | Préstamos vigentes. |
| `PAGADO` | Préstamos pagados. |
| `EN_MORA` | Préstamos con cuotas vencidas. |
| `SALDOS` | Saldos de cartera. |
| `PAGOS` | Pagos por rango de fechas. |
| `ESTADO_CUENTA` | Estado de cuenta por préstamo o cédula. |
| `METODOS` | Distribución por método de cálculo. |
| `RESUMEN` | Resumen general. |
| `VENCIDAS` | Cuotas vencidas. |
| `CLIENTES` | Clientes por rango de fechas. |
| `AMORTIZACION` | Tabla de amortización de un préstamo. |

Las consultas se concentran en `ReporteDAO` y se muestran en grillas con opción de exportación según el botón activo.

## 15. Decisiones de diseño

| Decisión | Justificación |
|---|---|
| Web Forms code-behind | Continuidad con la plataforma existente y ciclo de vida de controles. |
| DAO con SQL parametrizado | Simplicidad, control explícito de transacciones y protección contra inyección. |
| BLL con `ResultadoOperacion` | Uniformidad de mensajes, saldos y datos derivados de operaciones sensibles. |
| Estrategias de cálculo | Permite agregar métodos sin modificar páginas ni BLL. |
| Metadata por atributos | Las opciones del catálogo se derivan de la implementación. |
| Auditoría transversal | Trazabilidad de operaciones críticas sin acoplarla a la presentación. |
| Migraciones incrementales | Evolución del esquema sin reconstruir bases existentes. |
| Login propio con PBKDF2 | Control del formato de hash y compatibilidad con hashes heredados. |

## 16. Trazabilidad arquitectónica

| Requisito | Componentes relacionados |
|---|---|
| RF-01 a RF-03 | `ClienteBLL`, `ProductoBLL`, DAO correspondientes, `ValidacionBLL`. |
| RF-04 a RF-07 | `SolicitudBLL`, `PrestamoBLL`, estrategias de cálculo, `AuditoriaDAO`. |
| RF-08 a RF-09 | `Simulador.aspx`, `PrestamoBLL.ValidarSimulacion`, `CalculadoraTIE`. |
| RF-11 | `PrestamoBLL.Desembolsar`, `PrestamoDAO`. |
| RF-12 a RF-18 | `PagoBLL`, `PagoDAO`, `PagoAnticipadoDAO`. |
| RF-19 | `PrestamoBLL.Refinanciar`, `PrestamoDAO.Refinanciar`. |
| RF-21 | `Prestamos.aspx`, `PrestamoBLL`. |
| RF-22 | `Reportes.aspx`, `ReporteDAO`. |
| RF-23 a RF-25 | `UsuarioBLL`, `SeguridadBLL`, `AuditoriaDAO`, `PaginaProtegida`. |
| RF-26 | `Default.aspx`, `PrestamoBLL.KPIs`. |
| RF-27 | `App_Code\Calculo`, `MetodoCalculoAttribute`, registro por reflexión. |
