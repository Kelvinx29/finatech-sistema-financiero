# Diagrama de casos de uso — FINATECH

## 1. Propósito

Este documento presenta el modelo de casos de uso del Sistema de Gestión para Empresas Financieras. La notación se representa con diagramas Mermaid para facilitar su versión y revisión, y se complementa con una matriz de permisos y una descripción resumida de cada caso de uso.

## 2. Actores del sistema

| Actor | Tipo | Descripción |
|---|---|---|
| Administrador | Humano | Accede a toda la operación, administración de catálogos, usuarios y auditoría. |
| Oficial de crédito | Humano | Gestiona clientes, solicitudes, formalización, desembolsos, simulación y refinanciación. |
| Cajero | Humano | Registra pagos, anticipos y cancelaciones anticipadas. |
| Consulta | Humano | Consulta clientes, préstamos, pagos, simulaciones y reportes sin permisos de escritura. |
| Sistema | Interno | Ejecuta validaciones, cálculos, actualización de estados, auditoría y control de sesión. |

## 3. Diagrama general de casos de uso

```mermaid
flowchart LR
    Administrador(("Administrador"))
    Oficial(("Oficial de crédito"))
    Cajero(("Cajero"))
    Consulta(("Consulta"))
    Sistema(("Sistema"))

    UC01(("UC-01 Iniciar sesión"))
    UC02(("UC-02 Gestionar clientes"))
    UC03(("UC-03 Gestionar productos"))
    UC04(("UC-04 Registrar solicitud"))
    UC05(("UC-05 Evaluar solicitud"))
    UC06(("UC-06 Formalizar solicitud"))
    UC07(("UC-07 Simular préstamo"))
    UC08(("UC-08 Desembolsar préstamo"))
    UC09(("UC-09 Consultar préstamos"))
    UC10(("UC-10 Pagar cuota"))
    UC11(("UC-11 Abonar anticipadamente"))
    UC12(("UC-12 Cancelar anticipadamente"))
    UC13(("UC-13 Refinanciar préstamo"))
    UC14(("UC-14 Generar reportes"))
    UC15(("UC-15 Gestionar usuarios"))
    UC16(("UC-16 Consultar tablero"))
    UC17(("UC-17 Consultar auditoría"))
    UC18(("UC-18 Agregar método de cálculo"))

    Administrador --> UC01
    Administrador --> UC02
    Administrador --> UC03
    Administrador --> UC04
    Administrador --> UC05
    Administrador --> UC06
    Administrador --> UC07
    Administrador --> UC08
    Administrador --> UC09
    Administrador --> UC10
    Administrador --> UC11
    Administrador --> UC12
    Administrador --> UC13
    Administrador --> UC14
    Administrador --> UC15
    Administrador --> UC16
    Administrador --> UC17
    Administrador --> UC18

    Oficial --> UC01
    Oficial --> UC02
    Oficial --> UC04
    Oficial --> UC05
    Oficial --> UC06
    Oficial --> UC07
    Oficial --> UC08
    Oficial --> UC09
    Oficial --> UC13
    Oficial --> UC14
    Oficial --> UC16
    Oficial --> UC17

    Cajero --> UC01
    Cajero --> UC09
    Cajero --> UC10
    Cajero --> UC11
    Cajero --> UC12
    Cajero --> UC14
    Cajero --> UC16

    Consulta --> UC01
    Consulta --> UC02
    Consulta --> UC07
    Consulta --> UC09
    Consulta --> UC10
    Consulta --> UC14
    Consulta --> UC16

    UC01 --> Sistema
    UC02 --> Sistema
    UC03 --> Sistema
    UC04 --> Sistema
    UC05 --> Sistema
    UC06 --> Sistema
    UC07 --> Sistema
    UC08 --> Sistema
    UC09 --> Sistema
    UC10 --> Sistema
    UC11 --> Sistema
    UC12 --> Sistema
    UC13 --> Sistema
    UC14 --> Sistema
    UC15 --> Sistema
    UC16 --> Sistema
    UC17 --> Sistema
    UC18 --> Sistema
```

## 4. Matriz de permisos

| Caso de uso | Administrador | Oficial de crédito | Cajero | Consulta |
|---|---:|---:|---:|---:|
| UC-01 Iniciar sesión | Sí | Sí | Sí | Sí |
| UC-02 Gestionar clientes | Sí | Sí | No | Solo consulta |
| UC-03 Gestionar productos | Sí | No | No | No |
| UC-04 Registrar solicitud | Sí | Sí | No | No |
| UC-05 Evaluar solicitud | Sí | Sí | No | No |
| UC-06 Formalizar solicitud | Sí | Sí | No | No |
| UC-07 Simular préstamo | Sí | Sí | No | Sí |
| UC-08 Desembolsar préstamo | Sí | Sí | No | No |
| UC-09 Consultar préstamos | Sí | Sí | Sí | Sí |
| UC-10 Pagar cuota | Sí | No | Sí | Solo consulta |
| UC-11 Abonar anticipadamente | Sí | No | Sí | Solo consulta |
| UC-12 Cancelar anticipadamente | Sí | No | Sí | Solo consulta |
| UC-13 Refinanciar préstamo | Sí | Sí | No | No |
| UC-14 Generar reportes | Sí | Sí | Sí | Sí |
| UC-15 Gestionar usuarios | Sí | No | No | No |
| UC-16 Consultar tablero | Sí | Sí | Sí | Sí |
| UC-17 Consultar auditoría | Sí | Sí | No | No |
| UC-18 Agregar método de cálculo | Sí | No | No | No |

La visibilidad del menú se implementa en `Site.master.vb`. La autorización de cada página se refuerza con `PaginaProtegida.ExigirRol`.

## 5. Diagrama del ciclo crediticio

```mermaid
flowchart TD
    A([Inicio]) --> B[UC-04 Registrar solicitud]
    B --> C[UC-05 Evaluar solicitud]
    C -->|Aprobar| D[UC-06 Formalizar solicitud]
    C -->|Rechazar| E([Solicitud rechazada])
    D --> F[UC-08 Desembolsar préstamo]
    F --> G[UC-09 Consultar préstamos]
    G --> H[UC-10 Pagar cuota]
    H --> I{Saldo cancelado}
    I -->|No| J[UC-11 Abonar anticipadamente]
    J --> H
    I -->|Sí| K([Préstamo pagado])
    G --> L[UC-13 Refinanciar préstamo]
    L --> D
    G --> M[UC-12 Cancelar anticipadamente]
    M --> N([Préstamo cancelado])
    B --> O[UC-07 Simular préstamo]
    O --> B
```

## 6. Diagrama de autenticación y autorización

```mermaid
sequenceDiagram
    actor U as Usuario
    participant L as Login.aspx
    participant B as UsuarioBLL
    participant D as UsuarioDAO
    participant S as Session
    participant P as Página protegida
    U->>L: Ingresa usuario y clave
    L->>B: Autenticar(usuario, clave)
    B->>D: ObtenerPorUsuario(usuario)
    D-->>B: Usuario activo
    B->>B: Verificar PBKDF2 o SHA-256 heredado
    B-->>L: ResultadoOperacion
    L->>S: Session("UsuarioActual")
    L-->>U: Redirección a Default.aspx
    U->>P: Solicita página
    P->>S: Lee UsuarioActual
    P->>P: TieneRol y ExigirRol
    P-->>U: Página autorizada o redirección a Login.aspx
```

## 7. Descripción resumida de casos de uso

### UC-01 Iniciar sesión

- **Actor:** todos los roles.
- **Precondición:** usuario registrado y activo.
- **Flujo principal:** ingresar credenciales, validar, crear sesión y redirigir al tablero.
- **Flujo alterno:** credenciales inválidas, cuenta inactiva o error técnico.
- **Postcondición:** sesión activa con rol vigente.

### UC-02 Gestionar clientes

- **Actor:** administrador y oficial de crédito; consulta en modo lectura.
- **Precondición:** sesión activa.
- **Flujo principal:** buscar, registrar, editar o cambiar estado del cliente.
- **Flujo alterno:** cédula duplicada, datos obligatorios incompletos o error de base de datos.
- **Postcondición:** datos del cliente actualizados.

### UC-03 Gestionar productos

- **Actor:** administrador.
- **Precondición:** sesión de administrador.
- **Flujo principal:** crear o editar producto con tasas, plazos, comisiones, gastos y método.
- **Flujo alterno:** parámetros inválidos.
- **Postcondición:** catálogo actualizado.

### UC-04 Registrar solicitud

- **Actor:** oficial de crédito y administrador.
- **Precondición:** cliente y producto activos.
- **Flujo principal:** seleccionar cliente y producto, ingresar montos y plazo, guardar.
- **Flujo alterno:** validación de `PrestamoBLL.ValidarSimulacion` fallida.
- **Postcondición:** solicitud en estado `SOLICITADA`.

### UC-05 Evaluar solicitud

- **Actor:** oficial de crédito y administrador.
- **Precondición:** solicitud `SOLICITADA`.
- **Flujo principal:** aprobar con monto y tasa, o rechazar con observación.
- **Flujo alterno:** solicitud en estado inválido.
- **Postcondición:** solicitud aprobada o rechazada con auditoría.

### UC-06 Formalizar solicitud

- **Actor:** oficial de crédito y administrador.
- **Precondición:** solicitud aprobada.
- **Flujo principal:** generar número de préstamo, calcular neto, amortización y cuotas.
- **Flujo alterno:** falla al generar la tabla de amortización.
- **Postcondición:** préstamo `APROBADO` con cuotas pendientes.

### UC-07 Simular préstamo

- **Actor:** oficial, administrador y consulta.
- **Precondición:** parámetros ingresados.
- **Flujo principal:** validar, calcular cuotas, costos y TIE.
- **Flujo alterno:** montos, tasa, plazo o fecha inválidos.
- **Postcondición:** resultados de simulación visibles.

### UC-08 Desembolsar préstamo

- **Actor:** oficial de crédito y administrador.
- **Precondición:** préstamo `APROBADO`.
- **Flujo principal:** registrar fecha de desembolso, forma de pago y observación.
- **Flujo alterno:** préstamo en estado distinto a `APROBADO`.
- **Postcondición:** préstamo `VIGENTE`.

### UC-09 Consultar préstamos

- **Actor:** todos los roles autorizados.
- **Precondición:** existen préstamos registrados.
- **Flujo principal:** filtrar por estado o cédula, abrir detalle y revisar cuotas.
- **Flujo alterno:** no hay resultados.
- **Postcondición:** información consultada sin cambios.

### UC-10 Pagar cuota

- **Actor:** cajero y administrador; consulta en modo lectura.
- **Precondición:** préstamo vigente con cuota cobrable.
- **Flujo principal:** buscar préstamo, seleccionar cuota, calcular mora y registrar pago.
- **Flujo alterno:** cuota ya pagada, monto inválido o préstamo sin cuotas cobrables.
- **Postcondición:** saldo reducido y cuota pagada.

### UC-11 Abonar anticipadamente

- **Actor:** cajero y administrador.
- **Precondición:** préstamo vigente con saldo capital.
- **Flujo principal:** ver resumen, confirmar monto y registrar anticipo.
- **Flujo alterno:** anticipo mayor al saldo.
- **Postcondición:** saldo de capital reducido.

### UC-12 Cancelar anticipadamente

- **Actor:** cajero y administrador.
- **Precondición:** préstamo vigente.
- **Flujo principal:** calcular liquidación, confirmar y registrar cancelación.
- **Flujo alterno:** el préstamo ya está cancelado o pagado.
- **Postcondición:** préstamo `CANCELADA` y cuotas pendientes canceladas.

### UC-13 Refinanciar préstamo

- **Actor:** oficial de crédito y administrador.
- **Precondición:** préstamo vigente.
- **Flujo principal:** calcular saldo, registrar nuevo préstamo, generar nuevo plan y cerrar el original.
- **Flujo alterno:** préstamo no vigente o validación fallida.
- **Postcondición:** préstamo original `REFINANCIADO` y nuevo préstamo generado.

### UC-14 Generar reportes

- **Actor:** todos los roles autorizados.
- **Precondición:** datos disponibles en base de datos.
- **Flujo principal:** elegir reporte, aplicar filtros y generar resultado.
- **Flujo alterno:** rango de fechas inválido o filtros incompletos.
- **Postcondición:** reporte mostrado o exportado.

### UC-15 Gestionar usuarios

- **Actor:** administrador.
- **Precondición:** sesión de administrador.
- **Flujo principal:** crear, editar, activar o desactivar usuario.
- **Flujo alterno:** usuario duplicado, clave inválida o desactivación del usuario en sesión.
- **Postcondición:** usuario actualizado con clave PBKDF2.

### UC-16 Consultar tablero

- **Actor:** todos los roles autorizados.
- **Precondición:** sesión activa.
- **Flujo principal:** cargar KPIs al abrir `Default.aspx`.
- **Flujo alterno:** error al consultar la base de datos.
- **Postcondición:** indicadores desplegados o mensaje de error.

### UC-17 Consultar auditoría

- **Actor:** administrador y oficial de crédito.
- **Precondición:** eventos registrados.
- **Flujo principal:** filtrar bitácora y revisar detalle.
- **Flujo alterno:** no hay registros para los filtros.
- **Postcondición:** trazabilidad consultada.

### UC-18 Agregar método de cálculo

- **Actor:** administrador técnico.
- **Precondición:** acceso al código fuente.
- **Flujo principal:** crear clase derivada, decorarla, implementar métodos y verificar catálogo.
- **Flujo alterno:** implementación incompleta.
- **Postcondición:** nuevo método disponible en simulador y productos.

## 8. Trazabilidad con requisitos

| Caso de uso | Requisitos relacionados |
|---|---|
| UC-01 | RF-24, RNF-01 |
| UC-02 | RF-01, RF-02 |
| UC-03 | RF-03 |
| UC-04 | RF-04 |
| UC-05 | RF-05 |
| UC-06 | RF-06, RF-07 |
| UC-07 | RF-08, RF-09 |
| UC-08 | RF-11 |
| UC-09 | RF-21 |
| UC-10 | RF-12, RF-13, RF-14, RF-15, RF-20 |
| UC-11 | RF-16 |
| UC-12 | RF-17, RF-18 |
| UC-13 | RF-19 |
| UC-14 | RF-22 |
| UC-15 | RF-23, RF-24 |
| UC-16 | RF-26 |
| UC-17 | RF-25 |
| UC-18 | RF-27 |
