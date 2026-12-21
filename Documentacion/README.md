# FINATECH - Documentación del proyecto

Esta carpeta contiene la documentación funcional, técnica y de uso del **Sistema de Gestión para Empresas Financieras** implementado en la raíz del proyecto (`..`).

El contenido se elaboró a partir del enunciado académico y del código fuente existente. No sustituye a `../DocumentacionProyecto.md` ni a `../PlanPruebas.md`; es un conjunto complementario de entregables organizado dentro de `Documentacion`.

## Índice de entregables

| Entregable | Archivo | Contenido principal |
| --- | --- | --- |
| Índice general | [README.md](README.md) | Alcance, fuentes, convenciones y mapa de documentación. |
| Requerimientos | [Requerimientos.md](Requerimientos.md) | Requerimientos funcionales y no funcionales, reglas de negocio y trazabilidad. |
| Historias y casos de uso | [HistoriasCasosUso.md](HistoriasCasosUso.md) | Historias por rol, criterios de aceptación y especificación de casos de uso. |
| Diagrama de casos de uso | [Diagramas/CasosUso.md](Diagramas/CasosUso.md) | Diagrama Mermaid, actores, relaciones y permisos por rol. |
| Diagrama de clases | [Diagramas/DiagramaClases.md](Diagramas/DiagramaClases.md) | Entidades, estrategias de cálculo, BLL, DAO y relaciones. |
| Arquitectura | [Arquitectura.md](Arquitectura.md) | Capas, flujos, estados, modelo de datos, fórmulas y decisiones de diseño. |
| Manual técnico | [ManualTecnico.md](ManualTecnico.md) | Requisitos, instalación, base de datos, compilación, despliegue y mantenimiento. |
| Manual de usuario | [ManualUsuario.md](ManualUsuario.md) | Procedimientos por pantalla y por rol. |

## Alcance documentado

El sistema cubre el ciclo completo del crédito:

1. Registro y consulta de clientes panameños.
2. Administración de productos financieros.
3. Solicitudes, evaluación, aprobación, rechazo y formalización.
4. Simulación y comparación de cinco métodos de cálculo.
5. Desembolso, generación de tabla de amortización y cálculo de TIE/costo total.
6. Cobro de cuotas, mora, otros cargos, anticipos y cancelación anticipada.
7. Refinanciamiento, saldos, estados y cuotas vencidas.
8. Reportes administrativos y auditoría de operaciones.
9. Autenticación y autorización por roles.

## Fuentes de información

- Enunciado: `../../enunciado_proyecto_no_2_sistema_de_gesti_n_para_empresas_financieras.md`.
- Configuración: `../Web.config`.
- Presentación: `../Login.aspx`, `../Default.aspx`, `../Clientes.aspx`, `../Productos.aspx`, `../Solicitudes.aspx`, `../Prestamos.aspx`, `../Pagos.aspx`, `../Simulador.aspx`, `../Reportes.aspx`, `../Usuarios.aspx` y `../Site.master`.
- Lógica de negocio: `../App_Code/Negocio`.
- Acceso a datos: `../App_Code/Datos`.
- Entidades: `../App_Code/Entidades/Entidades.vb`.
- Motor de cálculo: `../App_Code/Calculo`.
- Base de datos: `../Database`.
- Script de cliente: `../Scripts/financiero.js`.

## Convenciones

- Los identificadores `RF-`, `RNF-`, `HU-`, `UC-` y `CA-` se reutilizan entre los documentos para mantener trazabilidad.
- Las rutas de código se expresan respecto a la raíz del proyecto `Proyecto_2`.
- Los diagramas usan Mermaid y pueden visualizarse en editores Markdown compatibles.
- Los formularios y mensajes se documentan con los nombres y textos visibles en la implementación.
- No se incluyen credenciales de acceso en texto plano; la configuración de conexión debe gestionarse en el entorno de despliegue.

## Estado de la documentación

La documentación describe la implementación presente en el repositorio, incluyendo:

- Registro por PBKDF2-SHA256 con migración transparente de hashes heredados.
- Autorización en servidor mediante `PaginaProtegida.ExigirRol`.
- Comisión porcentual por producto y gastos asociados con justificación.
- TIE calculada por TIR sobre el neto desembolsado.
- Pago por cuota, anticipo con modos de recálculo y cancelación anticipada.
- Refinanciamiento sobre capital pendiente sin capitalizar intereses.
- Migraciones de base de datos `v2` a `v5`.
