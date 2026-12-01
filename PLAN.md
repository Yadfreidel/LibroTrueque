# PLAN – LibroTrueque

- [x] Fase 0: Preparación y plan (solución, .gitignore, README, git)
- [x] Fase 1: Base de datos + script `Database/LibroTrueque.sql`
- [x] Fase 2: Capa de acceso a datos y modelos
- [x] Fase 3: Diseño base, MasterPage y CSS responsive
- [x] Fase 4: Registro e inicio de sesión
- [x] Fase 5: Mis libros disponibles (CRUD)
- [x] Fase 6: Libros que necesito
- [x] Fase 7: Catálogo con búsqueda
- [x] Fase 8: Intercambios (proponer, aceptar, rechazar)
- [x] Fase 9: Pulido, validaciones y seguridad (`REVISION.md`)
- [ ] Fase 10: Documentación, entrega y guía de presentación

## Decisiones técnicas

| Tema | Decisión |
|---|---|
| Tecnología web | ASP.NET **Web Forms**, .NET Framework 4.8, C# (proyecto "Aplicación web") |
| Base de datos | SQL Server, LocalDB `(localdb)\MSSQLLocalDB`, BD `LibroTrueque` |
| Acceso a datos | ADO.NET puro (`SqlConnection`, `SqlCommand`, `SqlParameter`), sin Entity Framework |
| Cadena de conexión | `Web.config` → `<connectionStrings>` nombre `LibroTrueque` |
| Sesión | `Session["UsuarioId"]` + clase base `PaginaProtegida` |
| Contraseñas | PBKDF2 (`Rfc2898DeriveBytes`, SHA-256, 10 000 iteraciones, salt aleatorio) |
| Diseño | HTML + CSS propio, mobile-first, sin Bootstrap; JS vanilla solo para el menú |
| Paquetes NuGet | Ninguno (el proyecto abre y corre sin restaurar nada) |

## Árbol de carpetas planeado

```
IvanFinal/
├── LibroTrueque.sln
├── Database/LibroTrueque.sql        ← crea BD, tablas, restricciones y datos de prueba
├── README.md, PLAN.md, REVISION.md, GUIA_PRESENTACION.md
└── LibroTrueque/                    ← proyecto web
    ├── Web.config                   ← cadena de conexión
    ├── Site.Master                  ← plantilla (menú, alertas, pie)
    ├── Default.aspx, Error.aspx
    ├── Account/    Registro, Login, Logout
    ├── Libros/     MisLibros, LibroForm, Necesito, Catalogo
    ├── Intercambios/ Proponer, MisIntercambios
    ├── Data/       Db, UsuarioDAL, LibroDAL, NecesitadoDAL, IntercambioDAL
    ├── Models/     Usuario, Libro, LibroNecesitado, Intercambio
    ├── Utilidades/ Seguridad, Validador, PaginaProtegida
    ├── Tools/      GenerarHash (solo desarrollo, solo localhost)
    ├── Content/site.css
    └── Scripts/site.js
```
