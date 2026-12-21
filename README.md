# FINATECH — Sistema de gestión para empresas financieras

Sistema web para administrar el ciclo completo de crédito de una empresa financiera
panameña: clientes, productos, solicitudes, aprobación, desembolso, tabla de amortización,
cobro de cuotas, mora, abonos anticipados, cancelación anticipada, refinanciamiento,
reportes y auditoría.

> **Proyecto individual** — diseñado, programado y documentado por **Kelvin Atencio** ([@kelvinx29](https://github.com/kelvinx29)).

## Funcionalidades principales

- **Clientes panameños**: registro con cédula, nombre en cuatro campos, ubicación por
  provincia/distrito/corregimiento (catálogo completo de Panamá), datos laborales e ingresos.
- **Productos financieros**: CRUD con rangos de monto, tasa base, plazos, porcentaje de comisión,
  gastos fijos y método de cálculo.
- **Solicitudes de crédito**: creación, evaluación, aprobación con comisión porcentual automática
  y gastos justificados, rechazo y formalización.
- **Simulador**: tabla de amortización y comparación lado a lado de los cinco métodos.
- **Préstamos**: desembolso, detalle con TIE y costo total, cuotas, saldos y estados.
- **Pagos**: cobro por cuota con mora automática (2 % mensual proporcional), otros cargos,
  abonos anticipados a capital (reducir plazo o reducir cuota) y cancelación anticipada total.
- **Refinanciamiento**: sobre capital pendiente, sin capitalizar intereses.
- **Reportes**: cartera, préstamos vigentes/cancelados/en mora, pagos por periodo, estado de
  cuenta por cliente, comparativo por método, cuotas vencidas y tabla de amortización individual.
- **Usuarios y roles**: Administrador, Oficial de crédito, Cajero y Consulta, con autorización en
  servidor en cada acción sensible.
- **Auditoría** de operaciones relevantes.

## Métodos de cálculo implementados

| Método | Característica |
|---|---|
| Sistema francés | Cuota fija; interés sobre saldo |
| Sistema alemán | Abono fijo a capital; cuota decreciente |
| Sistema americano | Solo intereses durante el plazo; capital al final |
| Interés simple | Interés sobre el principal original |
| Interés compuesto | Tasa efectiva del periodo con capitalización |

Los métodos se registran por reflexión mediante `MetodoCalculoAttribute`: agregar un método nuevo
solo requiere crear una clase que herede de `MetodoCalculoPrestamo`.

## Arquitectura

Organización por capas dentro de `App_Code/`:

- **Presentación**: páginas `.aspx` + `Site.master` y `Scripts/financiero.js`.
- **Negocio**: `App_Code/Negocio` (BLL).
- **Datos**: `App_Code/Datos` (DAO con consultas parametrizadas y transacciones MySQL).
- **Entidades**: `App_Code/Entidades`.
- **Cálculo**: `App_Code/Calculo` (motor de amortización y TIE por TIR).

## Tecnologías

| Capa | Tecnología |
|---|---|
| Lenguaje / framework | VB.NET, ASP.NET Web Forms (.NET Framework 4.8) |
| Base de datos | MySQL / MariaDB (`MySql.Data`) |
| Frontend | Bootstrap 3, jQuery, JavaScript propio |
| Seguridad | PBKDF2-SHA256 (120 000 iteraciones), sesiones, roles, cabeceras HTTP |
| IDE | Visual Studio 2022 |

## Estructura del proyecto

```
finatech-sistema-financiero/
├── Account/                  # Plantillas de cuenta (ASP.NET Identity)
├── App_Code/
│   ├── Calculo/              # Motor de amortización y métodos de cálculo
│   ├── Datos/                # DAO (acceso a MySQL)
│   ├── Entidades/            # Modelo de dominio
│   └── Negocio/              # Lógica de negocio
├── App_Start/                # Configuración (bundles, rutas)
├── Content/                  # Bootstrap y estilos (financiero.css, Site.css)
├── Database/                 # Scripts SQL y migraciones v2–v5
├── Documentacion/            # Requerimientos, arquitectura, manuales, diagramas
├── DocumentacionProyecto.md  # Documento técnico principal
├── PlanPruebas.md
├── Scripts/                  # JS (financiero.js, jQuery, Bootstrap)
├── *.aspx / *.aspx.vb        # Páginas del sistema
├── Site.master               # Plantilla maestra
└── Web.config                # Configuración (cadena de conexión de ejemplo)
```

## Páginas del sistema

| Página | Función | Roles |
|---|---|---|
| `Default.aspx` | Tablero de indicadores (KPI) | Todos |
| `Clientes.aspx` | CRUD de clientes | Administrador, oficial, consulta |
| `Solicitudes.aspx` | Crear, evaluar, aprobar, rechazar y formalizar | Administrador, oficial |
| `Prestamos.aspx` | Desembolso, detalle, refinanciamiento, cancelación | Administrador, oficial, cajero, consulta |
| `Pagos.aspx` | Cobro de cuotas, abonos y cancelación anticipada | Administrador, cajero, consulta |
| `Simulador.aspx` | Simulación y comparación de métodos | Administrador, oficial, consulta |
| `Reportes.aspx` | 11 reportes administrativos | Todos |
| `Productos.aspx` | CRUD de productos financieros | Administrador |
| `Usuarios.aspx` | CRUD de usuarios y roles | Administrador |

## Instalación y ejecución

### Requisitos

- Windows con Visual Studio 2022 (carga de trabajo ASP.NET y desarrollo web).
- .NET Framework 4.8.
- MySQL 8 / MariaDB (XAMPP sirve para desarrollo local).

### Pasos

1. **Crear la base de datos** `empresa_financiera` y ejecutar `Database/empresa_financiera.sql`
   (crea tablas, catálogo de ubicaciones de Panamá y datos de demostración).
   - Para actualizar una base existente, ejecutar en orden `migracion_v2.sql` → `migracion_v5.sql`.
   - Para probar el flujo de desembolso: `Database/datos_prueba_desembolso.sql`.
2. **Configurar la conexión** en `Web.config`, cadena `FinancieroDB`:
   ```xml
   <add name="FinancieroDB"
        connectionString="Server=localhost;Port=3306;Database=empresa_financiera;Uid=app_financiera;Pwd=CAMBIAR_PASSWORD;Charset=utf8;Allow User Variables=True;"
        providerName="MySql.Data.MySqlClient" />
   ```
   > Reemplaza `CAMBIAR_PASSWORD` por tu contraseña local. No subas credenciales reales.
3. **Restaurar paquetes NuGet** (Visual Studio lo hace al abrir la solución) y compilar.
4. **Ejecutar** con F5 (IIS Express). La aplicación redirige al login.

### Usuarios semilla

| Usuario | Clave | Rol |
|---|---|---|
| `admin` | `Admin123!` | Administrador |
| `oficial` | `Oficial123!` | Oficial de crédito |
| `cajero` | `Cajero123!` | Cajero |
| `consulta` | `Consulta123!` | Consulta |

> Credenciales de demostración incluidas en el script SQL. Cámbialas antes de usar el sistema en
> un entorno real.

## Seguridad

- Autorización en servidor con `PaginaProtegida.ExigirRol` en cada página y acción sensible.
- Contraseñas con PBKDF2-SHA256 y migración transparente de hashes heredados.
- Consultas parametrizadas en todos los DAO.
- Cookies `HttpOnly` y `SameSite=Lax`, cabeceras `X-Content-Type-Options`, `X-Frame-Options` y
  `Referrer-Policy`, y bloqueo IIS de carpetas sensibles.
- Registro de auditoría de operaciones.

## Documentación

- [`DocumentacionProyecto.md`](DocumentacionProyecto.md) — documento técnico principal.
- [`PlanPruebas.md`](PlanPruebas.md) — plan de pruebas.
- [`Documentacion/`](Documentacion/README.md) — requerimientos, historias de uso, arquitectura,
  modelo ER, diccionario de datos, manual técnico y manual de usuario.

## Capturas

Capturas reales tomadas ejecutando el sistema localmente con IIS Express y MySQL/MariaDB.

| Panel de control | Clientes |
|---|---|
| ![Dashboard](docs/screenshots/finatech-dashboard.png) | ![Clientes](docs/screenshots/finatech-clientes.png) |

| Solicitudes | Préstamos |
|---|---|
| ![Solicitudes](docs/screenshots/finatech-solicitudes.png) | ![Préstamos](docs/screenshots/finatech-prestamos.png) |

| Pagos | Simulador |
|---|---|
| ![Pagos](docs/screenshots/finatech-pagos.png) | ![Simulador](docs/screenshots/finatech-simulador.png) |

| Reportes | Productos |
|---|---|
| ![Reportes](docs/screenshots/finatech-reportes.png) | ![Productos](docs/screenshots/finatech-productos.png) |

| Inicio de sesión |
|---|
| ![Login](docs/screenshots/finatech-login.png) |

## Autor

**Kelvin Atencio** — Estudiante de Licenciatura en Desarrollo y Gestión de Software (UTP).
- GitHub: [@kelvinx29](https://github.com/kelvinx29)
- Correo: kelvinatencio65@gmail.com

## Licencia

MIT — ver [`LICENSE`](LICENSE).
