# REVISIÓN DE CALIDAD Y SEGURIDAD (Fase 9)

Leyenda: ✅ verificado ejecutando algo · 🔎 verificado revisando el código · ⏳ falta probar con SQL Server en tu PC

| # | Punto | Estado | Cómo se verificó |
|---|---|---|---|
| 1 | **Consultas parametrizadas** | ✅ | Búsqueda en todo el C# de `string.Format`, `$"` y `"... " +`. En `Data/` hay **cero** concatenaciones: todo el SQL son constantes `@"..."` y cada valor entra con `cmd.Parameters.Add("@X", SqlDbType...)`. Los únicos `+` del proyecto arman mensajes de pantalla o URLs, nunca SQL. El `'%' + @Titulo + '%'` del catálogo se une **dentro** de SQL, con el parámetro. |
| 2 | **Validación en todos los formularios** | ✅ | Registro, Login, Libro, Necesito y Proponer tienen validators de ASP.NET (cliente) **y** `Page.IsValid` + `Validador` en el servidor. La búsqueda limpia el texto (máx. 150) y acepta solo grados de la lista. Se ejecutó Registro.aspx en ASP.NET real y el HTML trae `Page_Validators` con las mismas expresiones regulares (correo, teléfono 809/829/849, mínimo 8 caracteres), `type="email"`, `type="tel"`, `type="password"` y `maxlength`. Las 13 pruebas del `Validador` pasan. |
| 3 | **Autorización** | ✅ / 🔎 | ✅ Se pidieron sin sesión las 6 páginas protegidas (MisLibros, LibroForm, Necesito, Catalogo, MisIntercambios, Proponer) y **todas redirigen a `/Account/Login.aspx`**. 🔎 Cada consulta sobre un recurso propio usa `UsuarioId` **de la sesión**: `LibroDAL.ObtenerPropio/Actualizar/Eliminar` (`WHERE Id=@Id AND UsuarioId=@UsuarioId`), `NecesitadoDAL.Eliminar`, `IntercambioDAL.Aceptar/Rechazar` (el libro solicitado debe ser mío) y `Cancelar` (`SolicitanteId=@UsuarioId`). Cambiar `?id=` en la URL a un libro ajeno muestra "No encontramos ese libro entre los tuyos". |
| 4 | **XSS** | 🔎 | Todo texto del usuario se imprime con `<%#: %>` (codifica), `Literal Mode="Encode"`, `TextBox`/`ListItem` (codifican solos) o `Server.HtmlEncode` (nombre en el menú y alertas). Las únicas salidas `<%# %>` sin codificar imprimen booleanos, Ids numéricos o textos fijos. Además ASP.NET bloquea por defecto envíos con `<script>` (request validation). |
| 5 | **Responsive** | ✅ | Capturas con Edge en iframes de ancho exacto: **360 px** (Inicio, Registro, maqueta de Mis libros/Catálogo/Intercambios): todo en una columna, menú ☰, sin scroll horizontal. **768 px**: se detectó que la tabla de Mis libros se desbordaba → **corregido** (en tablet se muestra como tarjetas en 2 columnas). **1000–1200 px**: menú horizontal, tabla normal y catálogo en 3 columnas. *Nota:* las páginas con datos se revisaron con una maqueta que copia el markup de los Repeater, porque aquí no hay SQL Server. |
| 6 | **Errores** | ✅ / 🔎 | `Web.config` → `<customErrors mode="On" defaultRedirect="~/Error.aspx">` + 404. Se ejecutaron Error.aspx y Error.aspx?codigo=404 ("Página no encontrada"). Las acciones que escriben en la BD tienen `try/catch` con un mensaje amigable; las transacciones hacen `Rollback`. |
| 7 | **Estados vacíos** | 🔎 | Mis libros ("Aún no tienes libros. ¡Agrega el primero!"), Necesito, Catálogo (sin resultados), Recibidas y Enviadas tienen su mensaje y un botón de acción. |
| 8 | **Accesibilidad básica** | ✅ | Cada campo tiene `<label for>` (verificado en el HTML generado), `lang="es"`, botones de 44 px de alto como mínimo, `aria-expanded` en el menú, alertas con `role="alert"` y colores de texto oscuros sobre fondos claros. |
| 9 | **Herramientas de desarrollo** | 🔎 | `Tools/GenerarHash.aspx` responde **404** si la petición no viene de la misma PC (`Request.IsLocal`). Los hashes del script SQL se generaron con la misma clase `Seguridad.cs`. |
| 10 | **Compilación** | ✅ | Todo el C# compila con `csc` (.NET Framework 4.x) y **todas** las páginas `.aspx`/`.Master` se precompilan sin errores con `aspnet_compiler`. Un script comparó los IDs del markup con cada `.designer.cs`: coinciden. |

## Qué queda por probar en tu PC (requiere SQL Server / LocalDB)

- [ ] Ejecutar `Database/LibroTrueque.sql` dos veces seguidas (la segunda debe decir "Ya existían datos").
- [ ] Iniciar sesión con `padre1@correo.com / Clave123!`.
- [ ] Crear, editar y eliminar un libro; cambiar `LibroForm.aspx?id=5` (libro de Juan) → debe rechazarlo.
- [ ] Buscar en el catálogo `'; DROP TABLE Libros;--` → no da error y la tabla sigue existiendo.
- [ ] Flujo de 2 usuarios: A propone → B acepta → ambos ven el teléfono → los libros salen del catálogo.
- [ ] Otro flujo: B rechaza → no aparecen teléfonos y los libros siguen en el catálogo.
