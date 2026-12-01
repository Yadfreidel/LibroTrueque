# Verificación del proyecto LibroTrueque

Auditoría técnica contra el enunciado y la rúbrica (Tecnologías del Internet I, UCE). Fecha: 1 de diciembre de 2026.

## Cómo se verificó (léelo primero)

En la PC donde se hizo la auditoría **no hay Visual Studio, IIS Express ni SQL Server**. Por eso cada resultado lleva una de estas marcas:

| Marca | Qué significa |
|---|---|
| **[EJECUTADO]** | Se ejecutó de verdad y se vio el resultado. |
| **[COMPILADO]** | El compilador de C# o de ASP.NET lo aceptó sin errores. |
| **[LECTURA]** | No verificado por ejecución; verificado por lectura de código. |

Lo que **sí se pudo ejecutar**, con herramientas que trae Windows:

1. **Compilación completa.** `csc.exe` (.NET Framework 4.8) compiló los 40 archivos `.cs` del `.csproj` con **0 errores y 0 advertencias**. Después, `aspnet_compiler.exe` compiló las 12 páginas `.aspx` y el `Site.Master` contra esa DLL, también con **0 errores**. Esto confirma que cada ID de control, cada evento (`OnClick`, `OnItemCommand`) y cada expresión `<%# %>` existen y cuadran con el código.
2. **Hashes de prueba.** Se recalculó PBKDF2-SHA256 con 10 000 iteraciones, usando la **misma clase .NET** (`Rfc2898DeriveBytes`) y `Clave123!`. Los **5 de 5** hashes del script coinciden.
3. **Páginas reales sin IIS.** Se montó ASP.NET dentro de un proceso (`System.Web.Hosting`) y se enviaron peticiones GET y POST **sin JavaScript**: páginas públicas, redirecciones sin sesión, validación del servidor, inyección en el login, página 404 y error de conexión a la BD.
4. **Capturas.** Edge sin ventana (headless) a 360, 768 y 1200 px. Las páginas públicas usan el HTML real que generó ASP.NET. Las privadas usan una maqueta con el mismo marcado de los `.aspx` y el mismo `site.css`, porque necesitan la BD.

Lo que **no se pudo ejecutar** (requiere SQL Server):
- el script `.sql`;
- cualquier flujo que lea o escriba en la base de datos: agregar libros, el catálogo con datos y los intercambios.

Esos puntos están en la sección 6 con los pasos exactos para comprobarlos.

> Todas las pruebas se hicieron en una **copia** en una carpeta temporal. En el proyecto no quedó `bin/`, `obj/` ni ningún archivo de prueba.

---

## 1. Resumen ejecutivo

**Veredicto: Cumple con observaciones.**
El código cumple todos los requisitos del enunciado y compila. La observación principal es que nada que dependa de la base de datos se ha ejecutado todavía. Eso lo debe comprobar el estudiante en Visual Studio antes de entregar (sección 6).

| Estado (requisitos de la sección 3) | Cantidad |
|---|---|
| ✅ Cumple | 66 |
| ⚠️ Parcial / pendiente | 3 (script sin ejecutar, Id de sesión no se regenera, nombre y matrícula por escribir) |
| ❌ Falta | 0 |

Escenario de punta a punta (sección 5): 2 pasos **[EJECUTADO]** y 8 verificados solo **[LECTURA]**, porque necesitan la BD.

**Corregido en esta auditoría:**

| # | Problema | Corrección | Commit |
|---|---|---|---|
| 1 | `Web.config` tenía `debug="true"` | `debug="false"`, con un comentario y el paso `Ctrl+F5` en el README | `0cab3fc` |
| 2 | Los botones `.boton-pequeno` (Editar, Eliminar) medían 38 px; se piden ≥ 40 px | `min-height: 40px` | `0cab3fc` |
| 3 | El README no tenía fechas de entrega ni lugar para el nombre y la matrícula | Tabla "Datos de entrega" | `0d85bf0` |
| 4 | La guía del cambio en vivo "Autor" no avisaba del `.designer.cs` (fallo típico en vivo) | Aviso de guardar el `.aspx` y cómo regenerar el designer | `0d85bf0` |
| 5 | Faltaba en la guía la pregunta "¿qué pasa si escribo `<script>`?" | Pregunta 21 | `0d85bf0` |

---

## 2. Rúbrica estimada (solo los criterios de producto)

| Criterio | Pts | Estimado | Por qué |
|---|---|---|---|
| Registro / inicio de sesión | 1.5 | **1.5** | Campos completos, hash con salt, correo único, mensaje genérico, logout que destruye la sesión. Validación del servidor y redirecciones **[EJECUTADO]**; el login contra la BD es **[LECTURA]**. |
| Mis libros (agregar, editar, eliminar) | 2.0 | **2.0** *(sujeto a ejecutar)* | CRUD completo con control de dueño en SQL, bloqueo de intercambiados y eliminación sin error de FK. **[COMPILADO] + [LECTURA]**. |
| Necesito + catálogo con búsqueda | 1.5 | **1.5** *(sujeto a ejecutar)* | Agregar, ver y eliminar propios; catálogo solo de otros y disponibles; búsqueda combinable con LIKE parametrizado; estados vacíos. **[COMPILADO] + [LECTURA]**. |
| Proponer / aceptar / rechazar | 2.0 | **2.0** *(sujeto a ejecutar)* | Validaciones en el servidor, transacción con commit/rollback, teléfono filtrado **en la consulta SQL**. **[COMPILADO] + [LECTURA]**. |
| Diseño, validaciones, consultas parametrizadas | 1.0 | **1.0** | 29 de 29 consultas parametrizadas; validación en cliente y servidor **[EJECUTADO]**; responsive sin scroll horizontal a 360 px **[EJECUTADO]**. |
| **Subtotal producto** | **8.0** | **8.0** | Solo si la sección 6 sale bien en Visual Studio. Un error de conexión o del script el día de la demo restaría puntos aquí y en la demostración. |
| Demostración / explicación / cambio en vivo | 7.0 | — | Depende del estudiante. Hay apoyo en `GUIA_PRESENTACION.md` (sección 9 de este informe). |

---

## 3. Requisitos del enunciado

### 3.0 Estructura, tecnología y compilación (Auditoría 1)

| Requisito | Estado | Evidencia |
|---|---|---|
| ASP.NET Web Forms con C#, `.sln` + `.csproj` coherentes | ✅ [COMPILADO] | `LibroTrueque.sln`, `LibroTrueque/LibroTrueque.csproj` (.NET 4.8). Cada `Content`/`Compile` existe; cada `.aspx` tiene su `.aspx.cs` y `.designer.cs`. |
| Compila sin errores ni advertencias | ✅ [EJECUTADO] | `csc` /warn:4 → código 0; `aspnet_compiler` → código 0 |
| ADO.NET puro, sin EF ni ORM | ✅ [LECTURA] | Solo `SqlConnection`, `SqlCommand`, `SqlDataReader`, `SqlTransaction` en `Data/*.cs`; el `.csproj` no tiene paquetes |
| Cadena de conexión solo en `web.config`, leída con `ConfigurationManager` | ✅ [LECTURA] | `Web.config:7-11`, `Data/Db.cs:13`. La búsqueda de `Data Source`/`Server=` en `*.cs`/`*.aspx` no encuentra nada. |
| Sin código muerto, sin TODO, sin credenciales reales | ✅ [LECTURA] | La búsqueda de `TODO`/`FIXME` no encuentra nada; la cadena usa `Integrated Security` (sin usuario ni clave) |
| `.gitignore` excluye `bin/`, `obj/`, `.vs/`, `*.zip` | ✅ [EJECUTADO] | `.gitignore:2-4,23`; `git ls-files` no lista ninguno |

### 3.1 Base de datos y script (Auditoría 2)

| Requisito | Estado | Evidencia |
|---|---|---|
| Crea la BD y las 4 tablas con los campos del enunciado | ✅ [LECTURA] | `Database/LibroTrueque.sql:33-111`. Columna extra justificada: `Intercambios.FechaRespuesta`. |
| PK `IDENTITY`, FK, `UNIQUE(Correo)`, `CHECK` en EstadoFisico y Estado, `DEFAULT` en Disponible y Fecha | ✅ [LECTURA] | `.sql:51-52, 68-71, 100-108`. Extra: `CHECK (LibroSolicitadoId <> LibroOfrecidoId)`. |
| Orden de creación correcto respecto a las FK | ✅ [LECTURA] | Usuarios → Libros → LibrosNecesitados → Intercambios |
| Re-ejecutable (dos veces seguidas) | ⚠️ [LECTURA] | `IF DB_ID / OBJECT_ID / sys.indexes / IF NOT EXISTS (SELECT 1 FROM Usuarios)`. **No se ejecutó**: no hay SQL Server. |
| Datos: ≥5 usuarios, ≥15 libros, ≥6 necesitados, los 3 estados | ✅ [LECTURA] | 5 usuarios, 18 libros, 8 necesitados, 5 intercambios (3 Pendientes, 1 Aceptado, 1 Rechazado) |
| Libros del intercambio Aceptado con `Disponible = 0` | ✅ [LECTURA] | Intercambio 2 → libros 3 y 7 con `0` (`.sql:153,158`) |
| Los INSERT respetan las FK | ✅ [LECTURA] | Revisado fila por fila: en cada intercambio, el libro ofrecido es del solicitante y el solicitado es de otro usuario |
| Contraseñas sembradas = mismo algoritmo que el login | ✅ [EJECUTADO] | 5 de 5 hashes verificados con `Rfc2898DeriveBytes` (SHA-256, 10 000 iteraciones, 32 bytes) |
| Credenciales en texto claro en el README | ✅ | `README.md`, sección "Usuarios de prueba" (`Clave123!`) |
| Nombre de la BD = `Initial Catalog` del web.config | ✅ [LECTURA] | `LibroTrueque` en los dos sitios |

### 3.2 Registro e inicio de sesión (1.5 pts)

| Requisito | Estado | Evidencia |
|---|---|---|
| Registro con nombre, correo, teléfono, contraseña y confirmación | ✅ [EJECUTADO] | `Account/Registro.aspx:9-55` (el formulario se generó y se envió) |
| Correo duplicado → mensaje claro | ✅ [LECTURA] | `Registro.aspx.cs:61-65` + captura de la violación de UNIQUE (2627/2601) en `UsuarioDAL.cs:45-51` |
| Contraseña con hash + salt (PBKDF2) | ✅ [EJECUTADO] | `Utilidades/Seguridad.cs:27-37, 74-80`; se comprobó con los hashes del script |
| Login parametrizado y verificación del hash | ✅ [LECTURA] | `UsuarioDAL.Login` (`UsuarioDAL.cs:57-82`) |
| Mensaje genérico ante error | ✅ [EJECUTADO] | `Login.aspx.cs:49-53`; `' OR 1=1 --` → "El correo no es válido" |
| Error de BD sin detalles técnicos | ✅ [EJECUTADO] | Login con la BD caída → "No pudimos conectarnos…"; la respuesta no contiene `SqlException` ni traza |
| Crea sesión; logout la destruye | ✅ [LECTURA] | `Login.aspx.cs:56-57`; `Logout.aspx.cs:11-12` (`Session.Clear()` + `Abandon()`) |
| Las páginas privadas redirigen al login sin sesión | ✅ [EJECUTADO] | Las 6 páginas → `302 /Account/Login.aspx` (`Utilidades/PaginaProtegida.cs:14-21`) |
| El menú cambia según haya sesión | ✅ [EJECUTADO] (invitado) / [LECTURA] (con sesión) | `Site.Master.cs:14-16`; la captura de Default muestra el menú de invitado |

### 3.3 Mis libros (2.0 pts)

| Requisito | Estado | Evidencia |
|---|---|---|
| Lista solo mis libros | ✅ [LECTURA] | `LibroDAL.ListarPorUsuario` → `WHERE l.UsuarioId = @UsuarioId` (`LibroDAL.cs:25`) |
| Agregar con título, materia, grado, editorial y estado (lista Nuevo/Bueno/Usado) | ✅ [COMPILADO] | `Libros/LibroForm.aspx:8-47`; `Validador.EstadosFisicos` |
| Editar precarga los datos | ✅ [LECTURA] | `LibroForm.aspx.cs:35-63` (`CargarLibroParaEditar`) |
| Eliminar con confirmación | ✅ [LECTURA] | `MisLibros.aspx:49-52` (`OnClientClick="return confirm(...)"`) |
| UPDATE/DELETE con `AND UsuarioId = @UsuarioId` | ✅ [LECTURA] | `LibroDAL.cs:125` (UPDATE), `:201` (DELETE), `:157` (comprobación previa) |
| Libro intercambiado: no se puede editar ni eliminar | ✅ [LECTURA] | UI: `MisLibros.aspx:48,52`. Servidor: `LibroDAL.cs:125` (`Disponible = 1`), `:169-173`, `LibroForm.aspx.cs:44-48` |
| Eliminar un libro con intercambios no da error de FK | ✅ [LECTURA] | `LibroDAL.Eliminar` (`:145-218`): bloquea si hay pendientes, borra el historial de rechazados y todo va en una transacción |

### 3.4 Necesito + catálogo (1.5 pts)

| Requisito | Estado | Evidencia |
|---|---|---|
| Agregar, ver y eliminar necesitados propios (título, materia, grado) | ✅ [LECTURA] | `Libros/Necesito.aspx(.cs)`; `NecesitadoDAL.cs:17, 65` filtran por `UsuarioId` |
| Catálogo: otros usuarios, `Disponible = 1` | ✅ [LECTURA] | `LibroDAL.cs:238-239` |
| Muestra el nombre del dueño, nunca teléfono ni correo | ✅ [LECTURA] | El SELECT solo trae `u.Nombre` (`LibroDAL.cs:231`); el dato ni viaja |
| Búsqueda por título (LIKE parametrizado) y grado, combinables; vacía = todo | ✅ [LECTURA] | `LibroDAL.cs:240-241` (`@Titulo = '' OR ...`) |
| Sin resultados → mensaje amigable | ✅ [LECTURA] | `Catalogo.aspx:64-69`, `Catalogo.aspx.cs:49` |
| Extra: marca los que coinciden con mis necesitados; enlace "Buscar en catálogo" | ✅ [LECTURA] | `LibroDAL.cs:232-235`; `Necesito.aspx:61-62` |

### 3.5 Proponer, aceptar y rechazar (2.0 pts)

| Requisito | Estado | Evidencia |
|---|---|---|
| Desde el catálogo se elige cuál de mis libros disponibles ofrezco | ✅ [COMPILADO] | `Catalogo.aspx:55-57` → `Proponer.aspx.cs:42-54` |
| El servidor valida: el solicitado existe, está disponible y no es mío | ✅ [LECTURA] | `IntercambioDAL.cs:27-34` |
| El servidor valida: el ofrecido es mío y está disponible | ✅ [LECTURA] | `IntercambioDAL.cs:37-44` |
| Sin propuesta pendiente duplicada | ✅ [LECTURA] | `IntercambioDAL.cs:47-55` (mismo par de libros; se puede ofrecer **otro** libro por el mismo; decisión documentada) |
| Recibidas y enviadas con ofrecido, pedido, persona, fecha y estado | ✅ [COMPILADO] | `MisIntercambios.aspx:15-107` |
| Solo el dueño del libro solicitado acepta o rechaza, y solo si está Pendiente | ✅ [LECTURA] | `IntercambioDAL.cs:133` (Aceptar), `:208-209` (Rechazar) |
| Aceptar en una transacción con commit/rollback | ✅ [LECTURA] | `IntercambioDAL.cs:123-199` (`BeginTransaction`, `Commit`, `Rollback` en cada salida y en `catch`) |
| Estado → Aceptado; ambos libros → `Disponible = 0`; otras pendientes → Rechazado | ✅ [LECTURA] | `IntercambioDAL.cs:153-189` |
| Rechazar: estado Rechazado, los libros siguen disponibles | ✅ [LECTURA] | `IntercambioDAL.cs:206-209` (no toca `Libros`) |
| Teléfono solo en Aceptados, para ambos; el dato no viaja si no | ✅ [LECTURA] | `CASE WHEN i.Estado = 'Aceptado' THEN u.Telefono ELSE NULL END` en `IntercambioDAL.cs:81` y `:101` |
| Concurrencia: dos aceptaciones simultáneas | ✅ [LECTURA] | `UPDATE ... AND Disponible = 1` y se exige que cambien 2 filas (`:159`); si no, Rollback |

### 3.6 Validaciones de formularios (Auditoría 5)

| Formulario | Cliente | Servidor | Estado |
|---|---|---|---|
| Registro | Required ×5, Regex de correo, teléfono y contraseña (≥ 8), CompareValidator, `MaxLength` = BD | `Page.IsValid` + `Validador` (`Registro.aspx.cs:22-55`) | ✅ [EJECUTADO] |
| Login | Required ×2, Regex de correo | `Page.IsValid` + `EsCorreoValido` | ✅ [EJECUTADO] |
| Libro | Required ×5 (las listas con `InitialValue=""`), `MaxLength` = BD | `ValidarLibro` (lista blanca de grado y estado) | ✅ [COMPILADO] + [LECTURA] |
| Necesitado | Required ×3 | `Necesito.aspx.cs:46-60` | ✅ [COMPILADO] + [LECTURA] |
| Proponer | Required | `int.TryParse` + todas las reglas en `IntercambioDAL.Proponer` | ✅ [LECTURA] |
| Búsqueda | `MaxLength=150` | Recorta a 150 y el grado debe estar en la lista (`Catalogo.aspx.cs:30-36`) | ✅ [LECTURA] |

Pruebas **[EJECUTADO]** con POST directos (sin JavaScript) a `Registro.aspx`:

| Caso enviado | Resultado del servidor | ¿Conserva lo escrito? |
|---|---|---|
| Todo vacío | 5 mensajes: "Escribe tu nombre.", "Escribe tu correo.", "Escribe tu teléfono.", "Escribe una contraseña.", "Repite la contraseña." | — |
| `ana@correo` | "El correo no es válido (ejemplo: nombre@correo.com)." | Sí (nombre, correo, teléfono) |
| Contraseñas distintas | "Las contraseñas no coinciden." | Sí |
| `abc` como contraseña | "La contraseña debe tener al menos 8 caracteres." | Sí |
| Teléfono `12345` | "Usa un teléfono dominicano: 809, 829 u 849 y 7 dígitos…" | Sí |
| Nombre de 101 caracteres (se salta `MaxLength`) | Alerta: "Escribe tu nombre (máximo 100 caracteres)." | Sí |
| `<script>alert(1)</script>` en el nombre | ASP.NET lo bloquea (validación de solicitudes) → página de error amigable | ⚠️ El mensaje es genérico, pero es seguro |

### 3.7 Diseño y responsive (Auditoría 6)

| Requisito | Estado | Evidencia |
|---|---|---|
| `<meta name="viewport" content="width=device-width, initial-scale=1">` | ✅ [EJECUTADO] | `Site.Master:7`; presente en el HTML generado |
| Mobile-first con `@media` y flex/grid; sin scroll horizontal a 360 px | ✅ [EJECUTADO] | `site.css:39` (`overflow-x: hidden`), `:353`, `:372`; capturas a 360 sin desborde |
| Tablas legibles en el móvil | ✅ [EJECUTADO] (maqueta) | En móvil `.tabla-responsive` se apila como tarjetas con `data-label` y en ≥ 992 px vuelve a ser tabla |
| Botones y campos ≥ 40 px | ✅ (corregido) | `site.css:129` (44 px), `:151` (40 px), `:201` (campos 44 px) |
| Menú usable en el móvil | ✅ [EJECUTADO] | Botón ☰ visible a 360 px (`Scripts/site.js`) |
| Consistencia, estados vacíos, badges, alertas | ✅ [EJECUTADO] (maqueta) | Una sola master y un solo CSS; badges de estado; alertas éxito/error/aviso |

### 3.8 Seguridad (Auditoría 7)

| Requisito | Estado | Evidencia |
|---|---|---|
| Autorización por dueño en toda operación sensible | ✅ [LECTURA] | `UsuarioId` siempre sale de la sesión (`PaginaProtegida.cs:24-27`); cada UPDATE/DELETE/SELECT sensible filtra por él |
| XSS: salida codificada | ✅ [LECTURA] | `<%#: %>` en los Repeaters, `Literal Mode="Encode"`, `HtmlEncode` en las alertas (`Site.Master.cs:21,59`). Los 3 `<%# %>` sin `:` solo imprimen texto fijo (`MisLibros.aspx:37-38`, `Catalogo.aspx:39`). Ningún `Response.Write` ni `PassThrough`. |
| `customErrors` amigable, sin trazas; `debug="false"` | ✅ [EJECUTADO] (corregido debug) | `Web.config:36`; un 404 y un error van a `Error.aspx` |
| Páginas de desarrollo protegidas | ✅ [LECTURA] | `Tools/GenerarHash.aspx.cs:16-17` → 404 si no es localhost; documentada en el README |
| Cookie de sesión `HttpOnly` | ✅ [LECTURA] | `Web.config` `<httpCookies httpOnlyCookies="true" />` |
| Regenerar el Id de sesión al iniciar sesión | ⚠️ [LECTURA] | No se hace (riesgo de "fijación de sesión"). Es poco relevante para el alcance académico; no se cambió para no complicar el código. |

### 3.9 Entregables (Auditoría 8)

| Requisito | Estado | Evidencia |
|---|---|---|
| `.zip` con la solución, el `.sql` y el README; sin `bin/obj/.vs/packages` | ✅ [EJECUTADO] | `LibroTrueque.zip` regenerado tras las correcciones (ver la sección 6) |
| README con requisitos, BD, cadena de conexión, ejecución y usuarios de prueba | ✅ | `README.md`. Siguiendo los pasos mentalmente: unos 5–10 minutos con VS ya instalado. |
| Fechas de entrega y presentación; nombre y matrícula | ⚠️ | Añadidos al README (`0d85bf0`). **El estudiante debe escribir su nombre y matrícula.** |

---

## 4. Consultas SQL y parametrización (Auditoría 4)

La búsqueda de `string.Format`, `$"`, `AddWithValue`, `CommandText`, `SqlDataSource`, `FilterExpression` y de `+` junto a SQL en `*.cs`, `*.aspx` y `*.Master` dio **0 resultados**. Las 29 sentencias usan `@parámetro` + `Parameters.Add(nombre, SqlDbType, tamaño)` y están dentro de `using`.

| # | Archivo:línea | Método | Sentencia | Parametrizada |
|---|---|---|---|---|
| 1 | `UsuarioDAL.cs:14` | CorreoExiste | SELECT COUNT | sí |
| 2 | `UsuarioDAL.cs:28` | Registrar | INSERT + SCOPE_IDENTITY | sí |
| 3 | `UsuarioDAL.cs:59` | Login | SELECT por correo | sí |
| 4 | `LibroDAL.cs:18` | ListarPorUsuario | SELECT | sí |
| 5 | `LibroDAL.cs:50` | ListarDisponiblesPropios | SELECT | sí |
| 6 | `LibroDAL.cs:74` | ObtenerPropio | SELECT | sí |
| 7 | `LibroDAL.cs:103` | Agregar | INSERT + SCOPE_IDENTITY | sí |
| 8 | `LibroDAL.cs:121` | Actualizar | UPDATE … AND UsuarioId | sí |
| 9 | `LibroDAL.cs:157` | Eliminar | SELECT Disponible | sí |
| 10 | `LibroDAL.cs:177` | Eliminar | SELECT COUNT pendientes | sí |
| 11 | `LibroDAL.cs:192` | Eliminar | DELETE historial | sí |
| 12 | `LibroDAL.cs:200` | Eliminar | DELETE … AND UsuarioId | sí |
| 13 | `LibroDAL.cs:229` | BuscarCatalogo | SELECT con LIKE `'%' + @Titulo + '%'` | sí |
| 14 | `LibroDAL.cs:269` | ObtenerDeCatalogo | SELECT | sí |
| 15 | `NecesitadoDAL.cs:14` | Listar | SELECT | sí |
| 16 | `NecesitadoDAL.cs:46` | Agregar | INSERT | sí |
| 17 | `NecesitadoDAL.cs:65` | Eliminar | DELETE … AND UsuarioId | sí |
| 18 | `IntercambioDAL.cs:28` | Proponer | SELECT COUNT (solicitado) | sí |
| 19 | `IntercambioDAL.cs:38` | Proponer | SELECT COUNT (ofrecido) | sí |
| 20 | `IntercambioDAL.cs:47` | Proponer | SELECT COUNT (duplicado) | sí |
| 21 | `IntercambioDAL.cs:58` | Proponer | INSERT | sí |
| 22 | `IntercambioDAL.cs:77` | ListarRecibidas | SELECT con CASE del teléfono | sí |
| 23 | `IntercambioDAL.cs:97` | ListarEnviadas | SELECT con CASE del teléfono | sí |
| 24 | `IntercambioDAL.cs:129` | Aceptar | SELECT (transacción) | sí |
| 25 | `IntercambioDAL.cs:153` | Aceptar | UPDATE Libros (transacción) | sí |
| 26 | `IntercambioDAL.cs:167` | Aceptar | UPDATE estado (transacción) | sí |
| 27 | `IntercambioDAL.cs:180` | Aceptar | UPDATE otras pendientes (transacción) | sí |
| 28 | `IntercambioDAL.cs:206` | Rechazar | UPDATE | sí |
| 29 | `IntercambioDAL.cs:224` | Cancelar | DELETE | sí |

**Prueba de inyección:**
- **Login con `' OR 1=1 --`** **[EJECUTADO]**: el validador de correo lo rechaza antes de llegar a SQL. Y aunque llegara, viaja como el *valor* de `@Correo`: SQL Server lo compara como texto, no lo ejecuta.
- **Buscador con `'; DROP TABLE Libros;--`** **[LECTURA]**: se envía en `@Titulo` (`NVarChar(150)`), así que la consulta busca títulos que contengan ese texto literal y devuelve 0 filas. El `'%'` se une **dentro de SQL**, nunca en C#.

---

## 5. Escenario de punta a punta

| Paso | Esperado | Real | Estado |
|---|---|---|---|
| 1a. Registros inválidos (correo mal formado, contraseñas distintas) | Rechazados con un mensaje junto al campo | Así fue, sin JS (sección 3.6) | ✅ [EJECUTADO] |
| 1b. Correo repetido | "Ya existe una cuenta con ese correo" | `CorreoExiste` + UNIQUE | ⚠️ [LECTURA] |
| 1c. Registrar a Ana y Beto | Cuenta creada, sesión iniciada, va a Mis libros | `Registro.aspx.cs:85-89` | ⚠️ [LECTURA] |
| 2. Ana agrega 2 libros y 1 necesitado, edita y elimina con confirmación; Beto agrega 2 | Todo funciona; confirm() antes de eliminar | Código revisado | [LECTURA] |
| 3. Ana busca por título, grado y ambos | Ve los de Beto, no los suyos | `UsuarioId <> @UsuarioId` | [LECTURA] |
| 4. Ana propone A por B; repite; propone sobre un libro suyo | 1.ª OK; 2.ª "Ya enviaste esta misma propuesta"; 3.ª "Ese libro no está disponible" | `IntercambioDAL.cs:47-55`, `Proponer.aspx.cs:27-32` | [LECTURA] |
| 5. Beto ve la recibida sin teléfono y rechaza | Rechazado; los libros siguen en el catálogo | CASE WHEN; Rechazar no toca Libros | [LECTURA] |
| 6. Ana propone otra vez; Beto acepta | Ambos ven el teléfono; A y B quedan "Intercambiado" y salen del catálogo; otras pendientes se rechazan | Transacción `Aceptar` | [LECTURA] |
| 7. Ana acepta por URL una propuesta ajena / edita un libro de Beto | Falla con un mensaje | `ls.UsuarioId = @UsuarioId`; `ObtenerPropio` → "No encontramos ese libro entre los tuyos." | [LECTURA] |
| 8. Logout y abrir una página privada | Redirige al login | 6 de 6 páginas → 302 a Login (sin sesión) | ✅ [EJECUTADO] |

> Aceptar no tiene URL propia: es un botón con postback y `CommandArgument`. Si alguien altera el Id, `IntercambioDAL.Aceptar` igual exige que el libro solicitado sea del usuario de la sesión.

---

## 6. Correcciones y pendientes

### Correcciones hechas
Están en la tabla de la sección 1 (commits `0cab3fc` y `0d85bf0`). Después se volvió a compilar todo (0 errores) y se repitieron las pruebas sin JS con los mismos resultados.

### Pendiente: solo se puede comprobar con Visual Studio + SQL Server

1. **Script dos veces:** abre `Database/LibroTrueque.sql` en el Explorador de objetos de SQL Server (`(localdb)\MSSQLLocalDB`) → Ejecutar. Debe decir "Datos de prueba insertados." y mostrar 4 tablas con datos. Ejecútalo **otra vez**: debe decir "Ya existían datos…" sin errores.
2. **Arrancar:** abre `LibroTrueque.sln` → `Ctrl+F5`. Debe abrirse la página de inicio.
3. **Login de prueba:** `padre1@correo.com` / `Clave123!` → entra a Mis libros con 4 libros (uno "Intercambiado").
4. **Pertenencia:** con María, escribe en la URL `Libros/LibroForm.aspx?id=5` → debe volver a Mis libros con "No encontramos ese libro entre los tuyos."
5. **Inyección:** en el catálogo busca `'; DROP TABLE Libros;--` → "No encontramos libros…"; el catálogo sigue funcionando.
6. **Aceptar:** con María, en Mis intercambios, acepta la propuesta de Juan (Matemática 4 ⇄ Matemática 3). Debe ver el teléfono 829-555-2345. Entra como `padre2` y en Enviadas debe ver 809-555-1234. "Matemática 3" ya no sale en el catálogo de otros.
7. **Rechazar:** con `padre1`, rechaza la propuesta de Ana → no aparece ningún teléfono y "Inglés Básico 1" sigue en el catálogo.
8. **Registro nuevo:** crea a Ana y a Beto y repite el escenario de la sección 5.
9. **Celular:** en Edge/Chrome, F12 → modo dispositivo → 360 px. Recorre Mis libros, Catálogo y Mis intercambios.
10. Escribe tu **nombre y matrícula** en el `README.md` y vuelve a generar el `.zip`.

Si algo falla, cambia en `Web.config` `customErrors mode="On"` por `"Off"` para ver el error real (no olvides volverlo a `On`).

---

## 7. Riesgos para la presentación

| Parte | Por qué cuesta | Cómo estudiarla |
|---|---|---|
| `IntercambioDAL.Aceptar` (transacción) | Son 4 pasos, varios `return` con `Rollback` y la regla de "deben cambiar 2 filas" | Dibuja los 4 pasos en papel. Explica qué pasa si el paso 2 cambia 1 fila (otro ya aceptó). Practica la respuesta a la pregunta 6 de la guía. |
| `Seguridad.cs` (PBKDF2 + salt) | Conceptos de criptografía | Memoriza la frase: "guardo `salt:hash`; para verificar, recalculo con el mismo salt y comparo". No hace falta explicar el bucle de tiempo constante salvo que pregunten. |
| `LibroDAL.BuscarCatalogo` (`@Titulo = '' OR ...` y la columna `Coincide`) | El truco del filtro opcional y el `EXISTS` | Explica que el filtro vacío "se apaga solo" y que `'%' + @Titulo + '%'` se arma dentro de SQL. |
| `CASE WHEN` del teléfono | Es el requisito clave del enunciado | Muestra la consulta y di: "si no está aceptado, el teléfono ni sale de la base de datos". |
| Ciclo de vida Web Forms (`IsPostBack`, `Page.IsValid`, `.designer.cs`) | Preguntas típicas del profesor | Preguntas 10, 11 y 13 de la guía; practica el cambio "Autor" una vez en Visual Studio (está probado: compila). |

**Prueba de explicabilidad (5 fragmentos):** login (`UsuarioDAL.Login`), guardar libro (`LibroForm.btnGuardar_Click` + `ValidarLibro`), búsqueda (`BuscarCatalogo`), aceptar (`IntercambioDAL.Aceptar`) y validación (`Validador.cs`). Los cinco tienen comentarios en español que dicen *qué* hacen y *por qué*. Usan solo clases vistas en clase, sin LINQ, sin lambdas y sin librerías externas. No hizo falta simplificar nada.

**Simulación del cambio en vivo:** se aplicó el cambio 7 de la guía ("Autor" de punta a punta: modelo → 5 SELECT → INSERT/UPDATE → parámetro → formulario → lista y catálogo) en una **copia**. Compiló con `csc` y `aspnet_compiler` sin errores. El proyecto real no se tocó. Así se encontró que faltaba el aviso del `.designer.cs`, que ya se agregó a la guía.

---

## Las 5 cosas que debes repasar antes del 16 de diciembre

1. **Ejecuta la sección 6 completa en tu PC** (script dos veces, login, aceptar y rechazar). Es lo único que no se pudo probar aquí, y la demostración vale 3 puntos.
2. **La transacción de `Aceptar`:** qué hace cada uno de los 4 pasos y por qué existe el `Rollback`.
3. **Consultas con parámetros:** por qué `' OR 1=1 --` no funciona y dónde se une el `%` del LIKE.
4. **El teléfono:** el `CASE WHEN` en `ListarRecibidas` y `ListarEnviadas` (el dato no viaja si no está Aceptado).
5. **Practica un cambio en vivo** (el "Autor" o el "filtrar por materia") en Visual Studio, guardando el `.aspx` para que se actualice el `.designer.cs`.
