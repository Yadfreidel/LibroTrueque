# LibroTrueque

Página web donde los padres **intercambian libros escolares**. Cada padre se registra, sube los libros que tiene, anota los que necesita, busca en el catálogo y propone un trueque (uno de sus libros por el de otro padre). Si el otro acepta, **ambos ven el teléfono del otro** y los dos libros pasan a **"Intercambiado"**.

Proyecto final ISW-311/312 (UCE) · ASP.NET Web Forms (.NET Framework 4.8) · C# · SQL Server · ADO.NET.

| Datos de entrega | |
|---|---|
| Estudiante | _(escribe tu nombre completo)_ |
| Matrícula | _(escribe tu matrícula)_ |
| Entrega | Martes 15 de diciembre de 2026, 11:59 p.m., por Moodle (`.zip` o enlace a GitHub) |
| Presentación | Miércoles 16 de diciembre de 2026, en el aula |

---

## Requisitos

- **Windows** con **Visual Studio 2019 o 2022**, con la carga de trabajo **"Desarrollo de ASP.NET y web"** (incluye .NET Framework 4.8, IIS Express y SQL Server **LocalDB**).
- No hace falta instalar paquetes NuGet: el proyecto no usa ninguno.

## Cómo ejecutarlo (≈ 5 minutos)

1. **Abrir la solución:** doble clic en `LibroTrueque.sln`.
2. **Crear la base de datos:**
   - En Visual Studio: menú **Ver → Explorador de objetos de SQL Server**.
   - Expande **SQL Server → (localdb)\MSSQLLocalDB**. Si no aparece, haz clic en "Agregar SQL Server" y escribe `(localdb)\MSSQLLocalDB`.
   - Clic derecho sobre el servidor → **Nueva consulta…**
   - Abre `Database/LibroTrueque.sql`, copia todo, pégalo en la consulta y presiona **Ejecutar** (▶ o `Ctrl+Shift+E`).
   - Al final deben aparecer 4 resultados con datos (usuarios, libros, necesitados, intercambios).
   - *Alternativa:* abrir el archivo en SQL Server Management Studio y presionar F5.
3. **Revisar la cadena de conexión** en `LibroTrueque/Web.config`:
   ```xml
   <add name="LibroTrueque"
        connectionString="Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=LibroTrueque;Integrated Security=True" ... />
   ```
   - Con LocalDB no hay que cambiar nada.
   - Con SQL Express usa `Data Source=.\SQLEXPRESS`.
4. **Ejecutar:** presiona **`Ctrl+F5`** (Iniciar sin depurar). Se abre el navegador en la página de inicio.
   - Si usas **F5**, Visual Studio puede avisar que la depuración no está habilitada (`debug="false"` en `Web.config`): elige **Aceptar** para que la active.

> Si aparece la página "Algo salió mal", cambia en `Web.config` `customErrors mode="On"` por `mode="Off"` para ver el detalle del error (casi siempre es la cadena de conexión o que no se ejecutó el script SQL).

## Usuarios de prueba

Todos tienen la contraseña **`Clave123!`**

| Correo | Nombre | Teléfono | Qué tiene para probar |
|---|---|---|---|
| padre1@correo.com | María Fernández | 809-555-1234 | 2 propuestas **recibidas pendientes** y 1 **aceptada** (ve el teléfono de Juan) |
| padre2@correo.com | Juan Pérez | 829-555-2345 | 1 propuesta enviada pendiente y la aceptada con María |
| padre3@correo.com | Ana Rodríguez | 849-555-3456 | 1 propuesta **rechazada**, 1 enviada y 1 recibida pendientes |
| padre4@correo.com | Carlos Martínez | 809-555-4567 | Rechazó la propuesta de Ana |
| padre5@correo.com | Luisa Gómez | 829-555-5678 | 1 propuesta enviada pendiente |

Las contraseñas están guardadas como **hash PBKDF2** (nunca en texto plano), generado con la misma clase `Utilidades/Seguridad.cs` que usa la app. Para crear más hashes a mano existe `Tools/GenerarHash.aspx` (solo funciona desde la misma PC).

## Funciones

1. Registro e inicio de sesión (nombre, correo, teléfono, contraseña).
2. **Mis libros:** agregar, ver, editar y eliminar (título, materia, grado, editorial, estado físico).
3. **Necesito:** agregar, ver y eliminar; enlace "Buscar en catálogo".
4. **Catálogo:** libros disponibles de los demás padres, con búsqueda por título y/o grado y la etiqueta "✔ Coincide con lo que necesitas".
5. **Proponer intercambio:** elegir cuál de mis libros ofrezco.
6. **Mis intercambios:** propuestas recibidas (aceptar/rechazar) y enviadas (cancelar). Al aceptar: teléfonos visibles y libros "Intercambiado".

## Estructura de carpetas

```
IvanFinal/
├── LibroTrueque.sln
├── Database/LibroTrueque.sql       Script: BD, tablas, restricciones, índices y datos de prueba
├── README.md                       Este archivo
├── PLAN.md                         Fases del proyecto
├── REVISION.md                     Revisión de seguridad/calidad
├── GUIA_PRESENTACION.md            Guion de demo, explicaciones y preguntas
└── LibroTrueque/                   Proyecto web
    ├── Web.config                  Cadena de conexión, errores, codificación
    ├── Site.Master(.cs)            Plantilla: menú según sesión, alertas, pie
    ├── Default.aspx                Inicio
    ├── Error.aspx                  Página amigable de error
    ├── Account/                    Registro, Login, Logout
    ├── Libros/                     MisLibros, LibroForm (agregar/editar), Necesito, Catalogo
    ├── Intercambios/               Proponer, MisIntercambios
    ├── Data/                       Db (conexión) + UsuarioDAL, LibroDAL, NecesitadoDAL, IntercambioDAL
    ├── Models/                     Usuario, Libro, LibroNecesitado, Intercambio
    ├── Utilidades/                 Seguridad (hash), Validador, PaginaProtegida, Formularios
    ├── Tools/                      GenerarHash (solo desarrollo, solo localhost)
    ├── Content/site.css            Estilos propios mobile-first
    └── Scripts/site.js             Menú colapsable del celular
```

Cada página `.aspx` tiene su `.aspx.cs` (código) y su `.aspx.designer.cs` (declaración de controles).

## Decisiones tomadas (donde el enunciado era ambiguo)

| Tema | Decisión |
|---|---|
| Tecnología | Web Forms (.NET Framework 4.8), porque el enunciado pide `web.config` + ADO.NET. |
| Sesión | `Session["UsuarioId"]`. Las páginas privadas heredan de `PaginaProtegida`, que redirige al Login si no hay sesión. |
| Después de registrarse | Se inicia sesión automáticamente y se va a "Mis libros". |
| Eliminar un libro | **No se permite** si está intercambiado o si tiene propuestas **pendientes** (se explica con un mensaje). Si solo tiene propuestas rechazadas, esas se borran junto con el libro. |
| Editar un libro | No se permite si está intercambiado; si tiene propuestas pendientes se muestra un aviso. |
| Al aceptar | Una transacción marca la propuesta Aceptada, ambos libros `Disponible = 0` y **rechaza automáticamente** las otras propuestas pendientes de esos dos libros. |
| Cancelar propuesta | El que la envió puede cancelarla (se borra) mientras siga Pendiente. |
| Teléfono | Solo se trae de la BD (`CASE WHEN Estado='Aceptado'`) en intercambios aceptados. Nunca aparece en el catálogo. |
| Teléfono válido | Dominicano: 809/829/849 + 7 dígitos; se guarda como `809-555-1234`. |
| "Coincide con lo que necesitas" | El título del libro **contiene** el título de algo que necesito. |
| Catálogo | Máximo 50 resultados (con aviso), ordenados primero por coincidencias. |
| Columna extra | `Intercambios.FechaRespuesta` (cuándo se aceptó o rechazó). `Usuarios.Contrasena` es `NVARCHAR(200)` para guardar `salt:hash`. |

## Lista de verificación de entrega

| Requisito (enunciado / rúbrica) | Pts | ✅ | Dónde se cumple |
|---|---|---|---|
| Registro (nombre, correo, teléfono, contraseña) | 1.5 | ✅ | `Account/Registro.aspx(.cs)`, `UsuarioDAL.Registrar` |
| Inicio de sesión / cerrar sesión | | ✅ | `Account/Login.aspx(.cs)`, `Account/Logout.aspx.cs`, `UsuarioDAL.Login` |
| Mis libros: agregar, ver, editar, eliminar (título, materia, grado, editorial, estado físico) | 2.0 | ✅ | `Libros/MisLibros.aspx`, `Libros/LibroForm.aspx`, `LibroDAL` |
| Libros que necesito: agregar, ver, eliminar | 1.5 | ✅ | `Libros/Necesito.aspx`, `NecesitadoDAL` |
| Catálogo de los demás padres + búsqueda por título o grado | | ✅ | `Libros/Catalogo.aspx`, `LibroDAL.BuscarCatalogo` |
| Proponer intercambio eligiendo mi libro | 2.0 | ✅ | `Intercambios/Proponer.aspx`, `IntercambioDAL.Proponer` |
| Ver recibidas y enviadas; aceptar o rechazar | | ✅ | `Intercambios/MisIntercambios.aspx`, `IntercambioDAL.Aceptar/Rechazar` |
| Al aceptar: ambos ven el teléfono y los libros pasan a "intercambiado" | | ✅ | Transacción en `IntercambioDAL.Aceptar`; `CASE WHEN` en `ListarRecibidas/ListarEnviadas` |
| ASP.NET con C# en Visual Studio | 1.0 | ✅ | `LibroTrueque.sln` / `LibroTrueque.csproj` (.NET Framework 4.8) |
| SQL Server + ADO.NET + cadena en `web.config` | | ✅ | `Web.config`, `Data/Db.cs` |
| Consultas con `SqlParameter` (sin concatenar) | | ✅ | Toda la carpeta `Data/` (ver `REVISION.md` punto 1) |
| HTML y CSS propios, responsive | | ✅ | `Content/site.css` (mobile-first), `Site.Master` |
| Validar formularios | | ✅ | Validators en cada `.aspx` + `Utilidades/Validador.cs` |
| Script `.sql` con BD, tablas, restricciones y datos de prueba | entregable | ✅ | `Database/LibroTrueque.sql` |
| Proyecto listo para abrir + .zip + repo Git | entregable | ✅ | Esta carpeta, `LibroTrueque.zip`, historial de Git por fases |
| Demostración / explicar código / cambio en vivo | 7.0 | 📘 | `GUIA_PRESENTACION.md` |
