# Manual técnico — FINATECH

## 1. Propósito

Este manual describe la instalación, configuración, ejecución, publicación, mantenimiento y solución de problemas del Sistema de Gestión para Empresas Financieras. Está dirigido a desarrolladores, administradores de base de datos y personal de despliegue.

## 2. Requisitos previos

| Componente | Versión recomendada | Observación |
|---|---|---|
| Sistema operativo | Windows 10 o Windows Server | Necesario para IIS o IIS Express. |
| Visual Studio | 2019 o 2022 | Debe incluir carga de trabajo ASP.NET y desarrollo web. |
| .NET Framework | 4.8 | Destino de compilación del proyecto. |
| IIS o IIS Express | Compatible con .NET 4.8 | IIS Express es suficiente para desarrollo. |
| MySQL o MariaDB | Compatible con MySQL 5.7 o superior | Se usa la base de datos `empresa_financiera`. |
| Cliente MySQL | `mysql` CLI o phpMyAdmin | Para ejecutar scripts y migraciones. |
| MySql.Data | 6.10.9 | Paquete NuGet y ensamblado en `Bin\MySql.Data.dll`. |
| Bootstrap | 3.4.1 | Gestionado por `AspNet.ScriptManager.bootstrap`. |
| jQuery | 3.7.0 | Gestionado por `AspNet.ScriptManager.jQuery`. |
| EntityFramework | 6.4.4 | Referencia presente en `packages.config`. |

## 3. Estructura relevante del proyecto

| Ruta | Uso técnico |
|---|---|
| Raíz de `Proyecto_2` | Proyecto Web Forms, páginas y configuración. |
| `Web.config` | Cadenas de conexión, compilación, sesión, cookies y errores. |
| `packages.config` | Dependencias NuGet con `targetFramework="net48"`. |
| `Bin\MySql.Data.dll` | Proveedor ADO.NET de MySQL. |
| `App_Code\Entidades` | Clases de dominio y resultados. |
| `App_Code\Negocio` | BLL, seguridad, validación y `PaginaProtegida`. |
| `App_Code\Datos` | DAO y `ConexionBD`. |
| `App_Code\Calculo` | Estrategias de amortización y `CalculadoraTIE`. |
| `Scripts\financiero.js` | Apoyo de interfaz para mensajes y confirmaciones. |
| `Database` | Esquema, datos de prueba y migraciones. |
| `Documentacion` | Documentación funcional, técnica y de usuario. |

## 4. Configuración de base de datos

### 4.1 Cadena de conexión

La aplicación obtiene la conexión operativa desde la cadena `FinancieroDB` declarada en `Web.config`, con proveedor `MySql.Data.MySqlClient`.

Parámetros esperados:

| Parámetro | Descripción |
|---|---|
| `Server` | Servidor MySQL. |
| `Port` | Puerto del servidor, normalmente `3306`. |
| `Database` | Nombre de la base de datos, `empresa_financiera`. |
| `Uid` | Usuario autorizado a la base de datos. |
| `Pwd` | Credencial del usuario. |
| `Charset` | Juego de caracteres, `utf8`. |
| `Allow User Variables` | Debe permanecer activo para las consultas que usan variables de usuario. |

No se reproducen credenciales en esta documentación. La configuración actual contiene valores de desarrollo; en ambientes formales deben reemplazarse por valores seguros mediante transformaciones de configuración, variables de entorno o un mecanismo de secretos.

`DefaultConnection` existe para Plantilla/Identity y para el proveedor de sesión configurado. Las operaciones financieras usan `FinancieroDB`.

### 4.2 Creación de base de datos nueva

Ejecutar el script base y luego las migraciones:

```powershell
mysql -u <usuario> -p < Database\empresa_financiera.sql
mysql -u <usuario> -p empresa_financiera < Database\migracion_v2.sql
```

Las migraciones `v3`, `v4` y `v5` están diseñadas para ejecutarse de forma manual en phpMyAdmin o mediante un cliente MySQL.

**Advertencia:** `Database\empresa_financiera.sql` incluye sentencias `DROP TABLE`. No debe ejecutarse sobre una base de datos real o de producción.

### 4.3 Actualización de una base de datos existente

Aplicar las migraciones en orden:

| Orden | Archivo | Cambio principal |
|---:|---|---|
| 1 | `Database\migracion_v2.sql` | Nombres compuestos, cédula, monto aprobado, tipo de tasa, comisiones y gastos. |
| 2 | `Database\migracion_v3.sql` | Hash de claves ampliado, columnas de cálculo, TIE, costo total y saldo capital. |
| 3 | `Database\migracion_v4.sql` | `comision_porcentaje` en productos y ajuste del producto comercial. |
| 4 | `Database\migracion_v5.sql` | `fecha_cancelacion`, `tipo_pago` y estado `CANCELADA` en cuotas. |

Antes de aplicar `migracion_v3.sql`, realizar una copia de seguridad de la base de datos. El script amplía `usuarios.clave_hash` a `VARCHAR(255)` para almacenar hashes PBKDF2; los hashes heredados se migran cuando el usuario inicia sesión correctamente.

Ejemplo para `v2`:

```powershell
mysql -u <usuario> -p empresa_financiera < Database\migracion_v2.sql
```

### 4.4 Datos de prueba

| Script | Uso |
|---|---|
| `Database\datos_prueba_desembolso.sql` | Crea una solicitud aprobada con observación y un préstamo de prueba para validar desembolso. |
| `Database\datos_prueba_evidencia_metodos.sql` | Inserta 5 préstamos con 12 cuotas cada uno para evidencia de cálculo. |

Ejemplo:

```powershell
mysql -u <usuario> -p empresa_financiera < Database\datos_prueba_desembolso.sql
```

## 5. Configuración de la aplicación

### 5.1 Parámetros de `Web.config`

| Elemento | Valor observado | Recomendación |
|---|---|---|
| `compilation` | `debug="true" targetFramework="4.8"` | Cambiar `debug` a `false` en producción. |
| `httpRuntime` | `targetFramework="4.8" enableVersionHeader="false"` | Correcto. |
| `customErrors` | `mode="RemoteOnly"` | Correcto para producción; configurar página de error propia. |
| `httpCookies` | `httpOnlyCookies="true" sameSite="Lax"` | Correcto. |
| `sessionState` | `mode="InProc"` `timeout="30"` | Para granjas o reinicios frecuentes, evaluar proveedor externo. |
| `authentication` | `mode="None"` | La aplicación usa autenticación propia por sesión. |
| `hiddenSegments` | Incluye `App_Code`, `App_Data`, `Bin`, `Database`, `Documentacion` | Mantener para evitar descarga directa de archivos. |

### 5.2 Usuario de base de datos

El usuario de aplicación debe tener permisos de `SELECT`, `INSERT`, `UPDATE` y `DELETE` sobre las tablas de `empresa_financiera`. No necesita permisos de `DROP` o `CREATE` durante la operación normal.

Para ejecutar migraciones se requiere un usuario con permisos de `ALTER` y, según el script, `CREATE` o `DROP`.

## 6. Restauración y compilación

### 6.1 Restaurar paquetes

En Visual Studio:

1. Abrir la solución que contiene `Proyecto_2`.
2. Seleccionar **Restore NuGet Packages**.
3. Verificar que `Bin\MySql.Data.dll` exista.
4. Compilar la solución con la configuración deseada.

Si se usa línea de comandos con NuGet disponible:

```powershell
nuget restore <rutaDeLaSolucion>.sln
```

### 6.2 Compilación previa con aspnet_compiler

La ruta de `aspnet_compiler` para .NET Framework 4.8 en Windows suele ser:

```powershell
C:\Windows\Microsoft.NET\Framework\v4.0.30319\aspnet_compiler.exe
```

Compilación previa:

```powershell
C:\Windows\Microsoft.NET\Framework\v4.0.30319\aspnet_compiler.exe -v / -p <raizDelProyecto> <rutaDeSalida>
```

Ejemplo con rutas genéricas:

```powershell
C:\Windows\Microsoft.NET\Framework\v4.0.30319\aspnet_compiler.exe -v / -p C:\Users\USUARIO\source\repos\Entrega2\Proyecto_2 C:\Publish\Finatech
```

Si el sistema es de 64 bits y el compilador no está en esa ruta, verificar también `C:\Windows\Microsoft.NET\Framework64\v4.0.30319`.

## 7. Publicación e IIS

1. Compilar el proyecto en modo Release.
2. Publicar a una carpeta destino o directamente a IIS.
3. Crear un sitio o aplicación virtual en IIS.
4. Asignar un Application Pool con .NET Framework 4.8.
5. Configurar la cadena `FinancieroDB` para el servidor de destino.
6. Confirmar que el usuario del Application Pool pueda leer la carpeta publicada.
7. Mantener `Database`, `Documentacion`, `App_Code`, `App_Data` y `Bin` fuera de las rutas públicas de descarga.
8. Configurar HTTPS en producción.
9. Verificar que `customErrors` no muestra detalles sensibles a usuarios remotos.
10. Acceder a `Login.aspx` con un usuario activo.

## 8. Verificación posterior a la instalación

| Prueba | Acción | Resultado esperado |
|---|---|---|
| Conexión a base de datos | Iniciar sesión y abrir `Default.aspx`. | KPIs cargados sin mensaje de error. |
| Autenticación | Probar credenciales válidas e inválidas. | Usuario válido redirigido; inválido ve mensaje de error. |
| Roles | Acceder a `Usuarios.aspx` con distintos roles. | Solo administrador puede entrar. |
| Catálogos | Abrir `Clientes.aspx` y `Productos.aspx`. | Listas y cascadas cargadas. |
| Simulación | Generar una simulación con método Francés. | Cuotas, costos y TIE calculados. |
| Desembolso | Usar datos de prueba de desembolso. | Préstamo pasa a `VIGENTE`. |
| Pagos | Registrar pago de cuota. | Saldo reducido y cuota pagada. |
| Reportes | Generar reporte `VIGENTE`. | Grilla con resultados. |
| Auditoría | Realizar una operación sensible. | Evento registrado. |

## 9. Mantenimiento

### 9.1 Agregar un método de cálculo

1. Crear una clase en `App_Code\Calculo` que herede de `MetodoCalculoPrestamo`.
2. Decorarla con `MetodoCalculoAttribute`, indicando `Clave`, `Etiqueta`, `Orden` y metadata de aptitud.
3. Implementar los métodos de cálculo y generación de amortización.
4. Mantener el redondeo a dos decimales con `MidpointRounding.AwayFromZero`.
5. Ajustar la última cuota para absorber residuo.
6. Verificar que aparezca en `ddlMetodo` del simulador y en el catálogo de productos.
7. Agregar evidencia de cálculo si el método se usa en contratos.

### 9.2 Agregar un reporte

1. Agregar una clave nueva en `Reportes.aspx`.
2. Implementar la consulta en `ReporteDAO`.
3. Agregar el caso al despacho del botón de generación en `Reportes.aspx.vb`.
4. Definir filtros requeridos y encabezados exportables.
5. Verificar el reporte con roles autorizados.

### 9.3 Agregar un rol

1. Actualizar el catálogo de roles en base de datos y `UsuarioBLL.DestinoPorRol`.
2. Actualizar la visibilidad en `Site.master.vb`.
3. Agregar `ExigirRol` en las páginas correspondientes.
4. Revisar botones de escritura y vistas de solo consulta.
5. Actualizar la documentación funcional y de usuario.

### 9.4 Crear una migración nueva

1. Realizar copia de seguridad.
2. Crear un script numerado `migracion_vN.sql`.
3. Usar verificaciones condicionales para hacerlo idempotente cuando sea posible.
4. Probar en una copia de la base de datos.
5. Aplicar en desarrollo, pruebas y producción en ese orden.
6. Actualizar `DiccionarioDatos.md`, `ModeloLogico.md` y `ModeloER.md`.

## 10. Seguridad operativa

- No almacenar credenciales en documentación, correos ni repositorios públicos.
- Cambiar credenciales de desarrollo antes de publicar.
- Usar HTTPS.
- Mantener `httpOnlyCookies`, `sameSite`, `customErrors` y `hiddenSegments`.
- No habilitar `debug` en producción.
- Restringir el acceso físico a `Database` y `Documentacion`.
- Aplicar el principio de menor privilegio al usuario de base de datos.
- Revisar periódicamente la bitácora de auditoría.
- No exponer mensajes de excepción detallados a usuarios remotos.

## 11. Solución de problemas

| Síntoma | Causa probable | Acción |
|---|---|---|
| Error al iniciar sesión por base de datos | `FinancieroDB` incorrecta o MySQL detenido. | Verificar servicio MySQL, permisos y cadena de conexión. |
| `Unable to connect to any of the specified MySQL hosts` | Servidor, puerto o firewall incorrecto. | Probar conexión con cliente MySQL y revisar red. |
| `Table 'empresa_financiera.xxx' doesn't exist` | Migraciones incompletas. | Aplicar `v2` a `v5` en orden. |
| Error de columna desconocida en claves | Base anterior sin migración `v3`. | Aplicar `migracion_v3.sql` y verificar `clave_hash`. |
| No aparece un método en el simulador | Clase sin atributo o registro fallido. | Revisar `MetodoCalculoAttribute` y el registro por reflexión. |
| La cuota no se marca como pagada | Validación de cuota cobrable fallida o transacción incompleta. | Revisar estado de cuota y logs de `PagoDAO`. |
| La mora no coincide | Fecha de vencimiento o fecha de pago incorrectas. | Verificar `CalcularMora` y estados actualizados. |
| No se muestran KPIs | Error en `PrestamoBLL.KPIs()`. | Verificar base de datos y mensaje mostrado en `Default.aspx`. |
| Página redirige siempre a Login | Sesión caída o rol no autorizado. | Revisar `Session("UsuarioActual")` y `ExigirRol`. |
| Error de compilación por MySql.Data | Falta ensamblado o paquete. | Restaurar NuGet y confirmar `Bin\MySql.Data.dll`. |
| Cambios de configuración sin efecto | Application Pool no reciclado. | Reciclar la aplicación en IIS. |

## 12. Notas de implementación

- `MetodoCalculoPrestamo.EsMetodoValido` es la validación operativa usada en solicitudes, formalización, desembolso y refinanciación.
- Los atributos de aptitud de los métodos son metadata orientativa para catálogos y no bloquean por sí solos los flujos.
- El texto de ayuda de `Usuarios.aspx` menciona SHA-256, pero la implementación vigente usa PBKDF2-SHA256 con verificación compatible para hashes heredados.
- Las consultas de DAO son parametrizadas; no concatenar entradas del usuario directamente en SQL.
- La sesión se identifica con `Session.SessionID` como `ViewStateUserKey`.
- Las operaciones sensibles se registran con `AuditoriaDAO.Registrar`.
