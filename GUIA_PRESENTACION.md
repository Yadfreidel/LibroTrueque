# Guía de presentación – LibroTrueque

Rúbrica de presentación (7 pts): demostración 3 · explicar tu código 2 · pregunta/cambio en vivo 2.

**Antes de entrar:** ejecuta el script SQL **en limpio** (con las líneas DROP del inicio) para tener los datos de prueba originales. Abre la app en el navegador y deja Visual Studio abierto con `Data/LibroDAL.cs` e `IntercambioDAL.cs` a mano. Ten una ventana normal y una **ventana de incógnito** para tener dos usuarios a la vez.

---

## 1. Guion de demostración (5 minutos)

| Min | Qué haces | Qué dices |
|---|---|---|
| 0:00 | Muestra la página de Inicio. Reduce la ventana (o F12 → modo celular): aparece el menú ☰. | "LibroTrueque permite a los padres intercambiar libros escolares. Está hecho en ASP.NET Web Forms con C#, SQL Server y ADO.NET. Es responsive: en el celular el menú se colapsa." |
| 0:30 | **Registrarse**: presiona "Crear mi cuenta" sin llenar nada → salen errores. Escribe un correo malo y un teléfono `305...` → errores. Luego llénalo bien (ej. `prueba@correo.com`, `809-555-0000`, `Clave123!`). | "Valido en el cliente con los validators de ASP.NET y **otra vez en el servidor**, con `Page.IsValid` y mi clase `Validador`. La contraseña se guarda como hash PBKDF2 con salt, nunca en texto." |
| 1:00 | **Cerrar sesión**. Escribe en la URL `/Libros/MisLibros.aspx` → te manda al login. Inicia sesión con un correo bueno y una clave mala → "Correo o contraseña incorrectos". | "Las páginas privadas heredan de `PaginaProtegida`: si no hay sesión, redirige al login. El mensaje es genérico para no revelar qué correos existen." |
| 1:30 | Entra como **padre1@correo.com / Clave123!** (María). **Mis libros**: agrega un libro, edítalo, elimínalo (sale el `confirm`). Intenta eliminar "Matemática 3" (tiene propuestas) → mensaje claro. | "CRUD completo. Cada consulta filtra por `UsuarioId` de la sesión. No dejo borrar un libro con propuestas pendientes ni editar uno intercambiado." |
| 2:00 | Cambia la URL a `LibroForm.aspx?id=5` (es de Juan) → "No encontramos ese libro entre los tuyos". | "Aunque alguien cambie el Id en la URL, el `WHERE Id=@Id AND UsuarioId=@UsuarioId` lo impide." |
| 2:20 | **Necesito**: muestra la lista, agrega uno, presiona "Buscar en catálogo" en "Matemática 4". | "El enlace abre el catálogo ya filtrado." |
| 2:40 | **Catálogo**: la tarjeta con "✔ Coincide con lo que necesitas". Busca por grado, luego combinado. Escribe `'; DROP TABLE Libros;--` y busca → no pasa nada. | "Solo salen libros de otros padres y disponibles. La búsqueda usa `SqlParameter`, por eso la inyección SQL no funciona." |
| 3:10 | Presiona **Proponer intercambio** en "Matemática 6" (de Carlos), elige tu libro y envía. Muestra "Mis intercambios → Enviadas". | "En el servidor reviso que el libro pedido no sea mío, que el ofrecido sí sea mío y que no haya una propuesta igual pendiente." |
| 3:40 | En **incógnito** entra como **padre4@correo.com** (Carlos) → Mis intercambios → Recibidas → **Aceptar**. Aparece el recuadro verde con el teléfono de María. | "Aceptar corre en una **transacción SQL**: marca la propuesta, pone los dos libros como no disponibles y rechaza las otras propuestas de esos libros. Si algo falla, hace Rollback." |
| 4:20 | Vuelve a la ventana de María → Mis intercambios: ve el teléfono de Carlos. Mis libros: su libro dice "Intercambiado". Catálogo: "Matemática 6" ya no aparece. | "Ambos ven el teléfono. El teléfono solo sale de la BD cuando el estado es Aceptado." |
| 4:40 | Como María, en Recibidas, **Rechaza** la propuesta de Juan → sin teléfono, y su libro sigue en el catálogo. | "Rechazar solo cambia el estado; los libros siguen disponibles." |

---

## 2. Mapa del código (dónde está cada cosa)

| Función | Pantalla (markup + código) | Lógica clave |
|---|---|---|
| Conexión | `LibroTrueque/Web.config` (línea 9) | [Data/Db.cs:11](LibroTrueque/Data/Db.cs#L11) `GetConnection()` |
| Registro | [Account/Registro.aspx](LibroTrueque/Account/Registro.aspx) · [Registro.aspx.cs:19](LibroTrueque/Account/Registro.aspx.cs#L19) `btnRegistrar_Click` | [UsuarioDAL.cs:25](LibroTrueque/Data/UsuarioDAL.cs#L25) `Registrar` · [Seguridad.cs:27](LibroTrueque/Utilidades/Seguridad.cs#L27) `HashearContrasena` |
| Login | [Login.aspx.cs:21](LibroTrueque/Account/Login.aspx.cs#L21) `btnEntrar_Click` | [UsuarioDAL.cs:57](LibroTrueque/Data/UsuarioDAL.cs#L57) `Login` · [Seguridad.cs:40](LibroTrueque/Utilidades/Seguridad.cs#L40) `VerificarContrasena` |
| Logout | [Logout.aspx.cs:9](LibroTrueque/Account/Logout.aspx.cs#L9) | `Session.Abandon()` |
| Proteger páginas | — | [PaginaProtegida.cs:14](LibroTrueque/Utilidades/PaginaProtegida.cs#L14) `OnInit` |
| Menú según sesión | [Site.Master](LibroTrueque/Site.Master) | [Site.Master.cs:11](LibroTrueque/Site.Master.cs#L11) `Page_Load` |
| Mis libros (ver/eliminar) | [MisLibros.aspx](LibroTrueque/Libros/MisLibros.aspx) · [MisLibros.aspx.cs:30](LibroTrueque/Libros/MisLibros.aspx.cs#L30) | [LibroDAL.cs:16](LibroTrueque/Data/LibroDAL.cs#L16) `ListarPorUsuario` · [LibroDAL.cs:145](LibroTrueque/Data/LibroDAL.cs#L145) `Eliminar` |
| Agregar/editar libro | [LibroForm.aspx](LibroTrueque/Libros/LibroForm.aspx) · [LibroForm.aspx.cs:65](LibroTrueque/Libros/LibroForm.aspx.cs#L65) `btnGuardar_Click` | [LibroDAL.cs:101](LibroTrueque/Data/LibroDAL.cs#L101) `Agregar` · [:119](LibroTrueque/Data/LibroDAL.cs#L119) `Actualizar` · [:72](LibroTrueque/Data/LibroDAL.cs#L72) `ObtenerPropio` |
| Necesito | [Necesito.aspx](LibroTrueque/Libros/Necesito.aspx) · [Necesito.aspx.cs:34](LibroTrueque/Libros/Necesito.aspx.cs#L34) | [NecesitadoDAL.cs](LibroTrueque/Data/NecesitadoDAL.cs) `Listar` / `Agregar` / `Eliminar` |
| Catálogo y búsqueda | [Catalogo.aspx](LibroTrueque/Libros/Catalogo.aspx) · [Catalogo.aspx.cs:22](LibroTrueque/Libros/Catalogo.aspx.cs#L22) | [LibroDAL.cs:227](LibroTrueque/Data/LibroDAL.cs#L227) `BuscarCatalogo` |
| Proponer | [Proponer.aspx](LibroTrueque/Intercambios/Proponer.aspx) · [Proponer.aspx.cs:57](LibroTrueque/Intercambios/Proponer.aspx.cs#L57) | [IntercambioDAL.cs:20](LibroTrueque/Data/IntercambioDAL.cs#L20) `Proponer` |
| Recibidas/Enviadas | [MisIntercambios.aspx](LibroTrueque/Intercambios/MisIntercambios.aspx) · [.cs:20](LibroTrueque/Intercambios/MisIntercambios.aspx.cs#L20) | [IntercambioDAL.cs:75](LibroTrueque/Data/IntercambioDAL.cs#L75) `ListarRecibidas` · [:95](LibroTrueque/Data/IntercambioDAL.cs#L95) `ListarEnviadas` |
| Aceptar (transacción) | [MisIntercambios.aspx.cs:42](LibroTrueque/Intercambios/MisIntercambios.aspx.cs#L42) | [IntercambioDAL.cs:118](LibroTrueque/Data/IntercambioDAL.cs#L118) `Aceptar` |
| Rechazar / Cancelar | ídem | [IntercambioDAL.cs:204](LibroTrueque/Data/IntercambioDAL.cs#L204) `Rechazar` · [:222](LibroTrueque/Data/IntercambioDAL.cs#L222) `Cancelar` |
| Validaciones servidor | — | [Validador.cs](LibroTrueque/Utilidades/Validador.cs) |
| Responsive | — | [site.css](LibroTrueque/Content/site.css) (`@media` en líneas 353 y 372) · [site.js](LibroTrueque/Scripts/site.js) |
| Base de datos | — | [Database/LibroTrueque.sql](Database/LibroTrueque.sql) |

**Cómo fluye una petición (para explicar la arquitectura):** página `.aspx` (HTML + controles) → su `.aspx.cs` (eventos: `Page_Load`, `btn..._Click`) → clase `...DAL` en `Data/` (SQL con parámetros) → SQL Server. Los datos vuelven como objetos de `Models/` y se muestran con un `Repeater`.

---

## 3. Explicaciones en palabras simples

**Cadena de conexión en `Web.config`.** Es la "dirección" de la base de datos: servidor (`(localdb)\MSSQLLocalDB`), base (`LibroTrueque`) y forma de entrar (`Integrated Security=True` = con mi usuario de Windows). Está en `Web.config` y no en el código para poder cambiar de servidor sin recompilar. En C# la leo con `ConfigurationManager.ConnectionStrings["LibroTrueque"].ConnectionString`, dentro de `Db.GetConnection()`.

**`SqlParameter` y la inyección SQL.** Si armara el SQL pegando texto (`"... WHERE Titulo = '" + texto + "'"`), alguien podría escribir `'; DROP TABLE Libros;--` y ese texto se volvería parte del comando. Con parámetros escribo `WHERE Titulo LIKE '%' + @Titulo + '%'` y envío el valor aparte con `cmd.Parameters.Add("@Titulo", SqlDbType.NVarChar, 150).Value = texto`. SQL Server lo trata siempre como **dato**, nunca como código.

**Hash de la contraseña.** No guardo la clave. Genero 16 bytes aleatorios (**salt**), aplico PBKDF2 con SHA-256 **10 000 veces** a clave + salt y guardo `salt:hash` en Base64. Para el login tomo el salt guardado, recalculo el hash con lo que escribió el usuario y comparo. El hash no se puede revertir, y el salt hace que dos claves iguales den hashes distintos.

**La sesión.** Al iniciar sesión guardo `Session["UsuarioId"]` y `Session["Nombre"]`. La sesión vive en el **servidor**; el navegador solo tiene una cookie con un identificador. Por eso, cuando necesito saber quién es el usuario, siempre uso `Session["UsuarioId"]` y nunca un valor que venga del formulario o de la URL. Logout hace `Session.Abandon()`.

**Cómo se protege cada página.** Las páginas privadas heredan de `PaginaProtegida` en vez de `Page`. En `OnInit` (antes de todo lo demás) reviso si existe `Session["UsuarioId"]`; si no, `Response.Redirect("~/Account/Login.aspx")`. Además, cada consulta filtra por dueño (`AND UsuarioId = @UsuarioId`), así que tampoco se puede tocar algo ajeno cambiando un Id.

**La transacción al aceptar.** Aceptar son 4 pasos que deben ocurrir **todos o ninguno**: (1) verificar que la propuesta es mía y sigue Pendiente; (2) poner `Disponible = 0` en los dos libros, solo si **ambos** siguen disponibles (deben cambiar 2 filas); (3) marcar la propuesta `Aceptado`; (4) rechazar las demás propuestas pendientes de esos libros. Uso `con.BeginTransaction()`, paso la transacción a cada `SqlCommand`, y al final `tx.Commit()`. Si un paso falla, `tx.Rollback()` deshace todo.

**Cómo se hace responsive el CSS.** Es *mobile-first*: los estilos base son para celular (una columna, menú oculto con botón ☰, la tabla se ve como tarjetas usando `data-label`). Con `@media (min-width: 768px)` paso a 2 columnas, y con `@media (min-width: 992px)` el menú queda horizontal, la tabla vuelve a ser tabla y el catálogo usa 3 columnas. La etiqueta `<meta name="viewport">` hace que el celular no "achique" la página.

---

## 4. Preguntas probables del profesor

1. **¿Qué es ADO.NET?** — Las clases de .NET para hablar con bases de datos: `SqlConnection` (conexión), `SqlCommand` (comando SQL), `SqlParameter` (valores), `SqlDataReader` (leer filas) y `SqlTransaction`.
2. **¿Diferencia entre `ExecuteReader`, `ExecuteScalar` y `ExecuteNonQuery`?** — `ExecuteReader` devuelve filas (SELECT de listas); `ExecuteScalar` devuelve un solo valor (COUNT, el Id nuevo); `ExecuteNonQuery` devuelve cuántas filas cambió (INSERT/UPDATE/DELETE). Yo uso ese número para saber si se actualizó algo.
3. **¿Qué hace `using`?** — Garantiza que se llame a `Dispose()` al salir del bloque, aunque haya un error: la conexión se cierra y vuelve al pool.
4. **¿Por qué no concatenar SQL?** — Por la inyección SQL: el texto del usuario se volvería código. También evita errores con comillas (`O'Neill`).
5. **¿Por qué validar también en el servidor?** — La validación JavaScript se puede saltar (desactivando JS o enviando la petición a mano). La del servidor es la que realmente protege.
6. **¿Qué pasa si dos personas aceptan a la vez?** — Los `UPDATE` incluyen la condición (`Estado='Pendiente'`, `Disponible=1`) y reviso cuántas filas cambiaron. SQL Server bloquea las filas que se actualizan; el segundo encuentra los libros ya en 0, cambia 0 filas y su transacción hace Rollback con el mensaje "Uno de los libros ya fue intercambiado".
7. **¿Dónde está la cadena de conexión y cómo la lees?** — En `Web.config`, `<connectionStrings>`, y la leo con `ConfigurationManager` en `Db.cs`.
8. **¿Cómo evitas que veas el teléfono antes de aceptar?** — En la consulta: `CASE WHEN i.Estado='Aceptado' THEN u.Telefono ELSE NULL END`. Si no está aceptado, el dato ni siquiera sale de la BD.
9. **¿Qué es un hash y qué es el salt?** — El hash es una huella irreversible de la clave; el salt es un valor aleatorio por usuario que hace distintos los hashes de claves iguales y evita tablas precalculadas.
10. **¿Qué es `Page.IsValid`?** — Es `true` solo si todos los validators de la página pasaron. Se revisa en el servidor al inicio de cada botón.
11. **¿Qué es `IsPostBack`?** — Indica si la página se cargó por un clic en un botón (postback) o por primera vez. Cargo listas solo con `!IsPostBack` para no borrar lo que el usuario escribió.
12. **¿Qué es la MasterPage?** — Una plantilla común (cabecera, menú, alertas, pie). Cada página solo llena su `ContentPlaceHolder`.
13. **¿Qué es el `.designer.cs`?** — Lo genera Visual Studio: declara cada control con `runat="server"` y `ID` para poder usarlo desde el `.aspx.cs`.
14. **¿Cómo muestras listas?** — Con un `Repeater`: le asigno `DataSource` (una `List<Libro>`), llamo `DataBind()` y en el `ItemTemplate` uso `<%#: Eval("Titulo") %>`.
15. **¿Qué significa el `:` en `<%#: %>`?** — Codifica el texto en HTML; si alguien escribe `<script>` se muestra como texto y no se ejecuta (protección XSS).
16. **¿Por qué no se puede eliminar un libro con propuestas pendientes?** — Porque otro padre está esperando respuesta, y además la llave foránea de `Intercambios` no lo permitiría. Prefiero un mensaje claro a un error.
17. **¿Qué restricciones tiene la BD?** — PK IDENTITY, FK entre tablas, `UNIQUE` en Correo, `CHECK` en EstadoFisico y Estado, `DEFAULT` en Disponible, Estado y Fecha, y un `CHECK` para que no se ofrezca el mismo libro que se pide.
18. **¿Por qué el correo es UNIQUE si ya revisas en C#?** — Por si dos personas se registran con el mismo correo al mismo tiempo: la BD es la última barrera. Atrapo el error 2627/2601 y muestro un mensaje amigable.
19. **¿Qué pasa si la BD está caída?** — Los botones tienen `try/catch` y muestran "No pudimos… intenta de nuevo". Cualquier otro error va a `Error.aspx` (`customErrors`), sin mostrar detalles técnicos.
20. **¿Por qué `SCOPE_IDENTITY()`?** — Devuelve el Id que SQL Server acaba de generar en mi INSERT, dentro de mi mismo comando (no el de otra persona).
21. **¿Qué pasa si escribo `<script>` en un campo?** — ASP.NET trae "validación de solicitudes": rechaza el envío antes de llegar a mi código y se muestra la página de error amigable. Y si algún texto con `<` llegara a la BD, igual se mostraría como texto gracias a `<%#: %>` y `HtmlEncode`.

---

## 5. Diez cambios pequeños que te pueden pedir en vivo

> En Visual Studio, al agregar un control en el `.aspx`, el `.designer.cs` se actualiza solo al guardar. Si no se actualiza, agrega a mano la línea `protected global::System.Web.UI.WebControls.TextBox txtAutor;` (con el tipo y el ID correctos).

### 1) Cambiar el color principal
`Content/site.css` → al inicio, en `:root`, cambia `--color-primario: #1f5fbf;` (por ejemplo, a `#7b2cbf`) y `--color-primario-oscuro`. Guarda y presiona `Ctrl+F5` en el navegador.

### 2) Ordenar el catálogo por los más nuevos
`Data/LibroDAL.cs` → `BuscarCatalogo` → cambia `ORDER BY Coincide DESC, l.Titulo` por `ORDER BY l.Id DESC` (el Id más alto es el más reciente).

### 3) Mostrar la fecha de respuesta en Mis intercambios
`Intercambios/MisIntercambios.aspx` → dentro de la tarjeta, debajo del `<p>` con la fecha, agrega:
```aspx
<asp:PlaceHolder runat="server" Visible='<%# Eval("FechaRespuesta") != null %>'>
    <p class="texto-suave">Respondida el <%#: Eval("FechaRespuesta", "{0:dd/MM/yyyy}") %></p>
</asp:PlaceHolder>
```
(La propiedad `FechaRespuesta` ya se carga en `IntercambioDAL.Listar`.)

### 4) Mostrar también el correo al aceptar
1. `Models/Intercambio.cs`: agrega `public string CorreoOtroPadre { get; set; }`.
2. `Data/IntercambioDAL.cs`: en **las dos** consultas (`ListarRecibidas` y `ListarEnviadas`), después de la línea del teléfono, agrega
   `, CASE WHEN i.Estado = 'Aceptado' THEN u.Correo ELSE NULL END AS CorreoOtroPadre`
3. En el método `Listar`, agrega:
   `i.CorreoOtroPadre = dr["CorreoOtroPadre"] == DBNull.Value ? null : (string)dr["CorreoOtroPadre"];`
4. `MisIntercambios.aspx`: dentro de los dos `<div class="contacto">` agrega
   `<br />Correo: <a href="mailto:<%#: Eval("CorreoOtroPadre") %>"><%#: Eval("CorreoOtroPadre") %></a>`

### 5) Agregar validación de longitud (ej. título de al menos 3 letras)
1. `Libros/LibroForm.aspx`, debajo de `rfvTitulo`:
```aspx
<asp:RegularExpressionValidator ID="revTitulo" runat="server" ControlToValidate="txtTitulo"
    ValidationExpression="^[\s\S]{3,150}$" ErrorMessage="El título debe tener al menos 3 caracteres."
    Display="Dynamic" CssClass="error-validacion" ValidationGroup="Libro" />
```
2. Servidor, `LibroForm.aspx.cs` → `ValidarLibro`, al inicio:
   `if (libro.Titulo.Length < 3) return "El título debe tener al menos 3 caracteres.";`

### 6) Filtrar el catálogo por materia
1. `Catalogo.aspx`, dentro de `<div class="filtros">`, agrega un campo:
```aspx
<div class="campo">
    <asp:Label runat="server" AssociatedControlID="ddlMateria" Text="Materia" />
    <asp:DropDownList ID="ddlMateria" runat="server" />
</div>
```
   y en `site.css` cambia `.filtros` a `grid-template-columns: 2fr 1fr 1fr auto;` (dentro del `@media 768px`).
2. `Catalogo.aspx.cs` → `Page_Load`: `Formularios.LlenarLista(ddlMateria, Validador.Materias, "Todas las materias");`, lee `string materia = Request.QueryString["materia"] ?? ""; if (!Validador.EstaEnLista(materia, Validador.Materias)) materia = ""; ddlMateria.SelectedValue = materia;` y pásala a `BuscarCatalogo(UsuarioId, titulo, grado, materia)`.
3. `btnBuscar_Click`: agrega `+ "&materia=" + HttpUtility.UrlEncode(ddlMateria.SelectedValue)`.
4. `LibroDAL.BuscarCatalogo`: agrega el parámetro `string materia`, en el SQL `AND (@Materia = '' OR l.Materia = @Materia)` y
   `cmd.Parameters.Add("@Materia", SqlDbType.NVarChar, 60).Value = materia ?? "";`

### 7) Agregar el campo "Autor" a Libros
> Probado: estos pasos se aplicaron en una copia del proyecto y compiló sin errores (ver `VERIFICACION.md`).
> **Ojo:** al agregar `txtAutor` en el `.aspx`, **guarda el archivo** (`Ctrl+S`) antes de usarlo en el `.aspx.cs`: así Visual Studio agrega `txtAutor` al `LibroForm.aspx.designer.cs`. Si aun así sale "txtAutor no existe en el contexto actual", clic derecho sobre `LibroForm.aspx` → **Convertir en aplicación web**.
1. **SQL** (Nueva consulta): `ALTER TABLE Libros ADD Autor NVARCHAR(100) NULL;` (y en el script, agrégalo al `CREATE TABLE`).
2. `Models/Libro.cs`: `public string Autor { get; set; }`.
3. `Data/LibroDAL.cs`:
   - En **todas** las consultas que usan `LeerLibro` (ListarPorUsuario, ListarDisponiblesPropios, ObtenerPropio, BuscarCatalogo y ObtenerDeCatalogo), agrega `l.Autor` (o `Autor`) a la lista del `SELECT`.
   - En `LeerLibro`: `libro.Autor = dr["Autor"] == DBNull.Value ? "" : (string)dr["Autor"];` (agrega `using System;` arriba).
   - En `Agregar`: agrega `Autor` y `@Autor` al INSERT; en `Actualizar`: `, Autor = @Autor`.
   - En `AgregarParametrosDeTexto`: `cmd.Parameters.Add("@Autor", SqlDbType.NVarChar, 100).Value = libro.Autor;`
4. `LibroForm.aspx`: copia el bloque `campo` de Editorial y cámbialo a `txtAutor` (MaxLength 100, sin validator si es opcional).
5. `LibroForm.aspx.cs`: en `CargarLibroParaEditar`, `txtAutor.Text = libro.Autor;`; en `btnGuardar_Click`, `libro.Autor = txtAutor.Text.Trim();`; en `ValidarLibro`, `if (libro.Autor.Length > 100) return "El autor es muy largo.";`.
6. Para mostrarlo: en `MisLibros.aspx` agrega `<th>Autor</th>` y `<td data-label="Autor"><%#: Eval("Autor") %></td>`; en `Catalogo.aspx`, `<li><strong>Autor:</strong> <%#: Eval("Autor") %></li>`.

### 8) Mostrar cuántos libros tengo
`MisLibros.aspx`: debajo del `<h1>` agrega `<asp:Literal ID="litTotal" runat="server" />`.
`MisLibros.aspx.cs` → `CargarLibros`: `litTotal.Text = "Tienes " + libros.Count + " libro(s).";`

### 9) Cambiar el máximo de resultados del catálogo (50 → 20)
`LibroDAL.BuscarCatalogo`: `SELECT TOP (20)`. `Catalogo.aspx.cs`: `private const int MaximoResultados = 20;`.

### 10) Agregar un nuevo estado físico ("Regular")
1. SQL:
```sql
ALTER TABLE Libros DROP CONSTRAINT CK_Libros_EstadoFisico;
ALTER TABLE Libros ADD CONSTRAINT CK_Libros_EstadoFisico CHECK (EstadoFisico IN (N'Nuevo', N'Bueno', N'Regular', N'Usado'));
```
2. `Utilidades/Validador.cs`: `EstadosFisicos = { "Nuevo", "Bueno", "Regular", "Usado" };` (la lista desplegable se llena sola).
3. `site.css`: `.badge-regular { background: #ffe8cc; color: #8a4b00; }`.
