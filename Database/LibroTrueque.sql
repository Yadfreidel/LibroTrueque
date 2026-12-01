/* =====================================================================
   LibroTrueque – Script de base de datos (SQL Server)
   ---------------------------------------------------------------------
   Crea la base de datos, las tablas, las restricciones, los índices y
   los datos de prueba.

   Es RE-EJECUTABLE: si la base de datos, una tabla o un índice ya existe,
   no se vuelve a crear; y los datos de prueba solo se insertan si la
   tabla Usuarios está vacía. Ejecutarlo dos veces no da errores.

   Cómo ejecutarlo:
     - Visual Studio: Ver > Explorador de objetos de SQL Server >
       (localdb)\MSSQLLocalDB > clic derecho > Nueva consulta >
       pegar este archivo > Ejecutar.
     - SQL Server Management Studio: abrir el archivo y presionar F5.

   Usuarios de prueba (todos con la contraseña  Clave123! ):
     padre1@correo.com  María Fernández
     padre2@correo.com  Juan Pérez
     padre3@correo.com  Ana Rodríguez
     padre4@correo.com  Carlos Martínez
     padre5@correo.com  Luisa Gómez
   Las contraseñas están guardadas como hash PBKDF2 (salt:hash), generado
   con la misma clase Seguridad.cs que usa la aplicación.

   ¿Quieres empezar desde cero? Quita los comentarios de estas líneas,
   ejecútalas una vez y luego ejecuta el script completo:
     -- USE master;
     -- ALTER DATABASE LibroTrueque SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
     -- DROP DATABASE LibroTrueque;
   ===================================================================== */

IF DB_ID(N'LibroTrueque') IS NULL
    CREATE DATABASE LibroTrueque;
GO

USE LibroTrueque;
GO

/* ---------------------------- TABLAS ---------------------------- */

-- Padres registrados
IF OBJECT_ID(N'dbo.Usuarios', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Usuarios (
        Id          INT IDENTITY(1,1) NOT NULL,
        Nombre      NVARCHAR(100)     NOT NULL,
        Correo      NVARCHAR(150)     NOT NULL,
        Telefono    NVARCHAR(20)      NOT NULL,
        Contrasena  NVARCHAR(200)     NOT NULL,   -- guarda "salt:hash", nunca la clave real
        CONSTRAINT PK_Usuarios PRIMARY KEY (Id),
        CONSTRAINT UQ_Usuarios_Correo UNIQUE (Correo)
    );
END
GO

-- Libros que cada padre tiene disponibles para intercambiar
IF OBJECT_ID(N'dbo.Libros', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Libros (
        Id            INT IDENTITY(1,1) NOT NULL,
        UsuarioId     INT               NOT NULL,
        Titulo        NVARCHAR(150)     NOT NULL,
        Materia       NVARCHAR(60)      NOT NULL,
        Grado         NVARCHAR(30)      NOT NULL,
        Editorial     NVARCHAR(80)      NOT NULL,
        EstadoFisico  NVARCHAR(10)      NOT NULL,
        Disponible    BIT               NOT NULL CONSTRAINT DF_Libros_Disponible DEFAULT (1), -- 0 = intercambiado
        CONSTRAINT PK_Libros PRIMARY KEY (Id),
        CONSTRAINT FK_Libros_Usuarios FOREIGN KEY (UsuarioId) REFERENCES dbo.Usuarios (Id),
        CONSTRAINT CK_Libros_EstadoFisico CHECK (EstadoFisico IN (N'Nuevo', N'Bueno', N'Usado'))
    );
END
GO

-- Libros que cada padre necesita
IF OBJECT_ID(N'dbo.LibrosNecesitados', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.LibrosNecesitados (
        Id         INT IDENTITY(1,1) NOT NULL,
        UsuarioId  INT               NOT NULL,
        Titulo     NVARCHAR(150)     NOT NULL,
        Materia    NVARCHAR(60)      NOT NULL,
        Grado      NVARCHAR(30)      NOT NULL,
        CONSTRAINT PK_LibrosNecesitados PRIMARY KEY (Id),
        CONSTRAINT FK_LibrosNecesitados_Usuarios FOREIGN KEY (UsuarioId) REFERENCES dbo.Usuarios (Id)
    );
END
GO

-- Propuestas de intercambio: SolicitanteId ofrece LibroOfrecidoId (suyo)
-- a cambio de LibroSolicitadoId (de otro padre).
IF OBJECT_ID(N'dbo.Intercambios', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Intercambios (
        Id                 INT IDENTITY(1,1) NOT NULL,
        LibroSolicitadoId  INT               NOT NULL,
        LibroOfrecidoId    INT               NOT NULL,
        SolicitanteId      INT               NOT NULL,
        Estado             NVARCHAR(10)      NOT NULL CONSTRAINT DF_Intercambios_Estado DEFAULT (N'Pendiente'),
        Fecha              DATETIME          NOT NULL CONSTRAINT DF_Intercambios_Fecha  DEFAULT (GETDATE()),
        FechaRespuesta     DATETIME          NULL,     -- cuándo se aceptó o rechazó
        CONSTRAINT PK_Intercambios PRIMARY KEY (Id),
        CONSTRAINT FK_Intercambios_LibroSolicitado FOREIGN KEY (LibroSolicitadoId) REFERENCES dbo.Libros (Id),
        CONSTRAINT FK_Intercambios_LibroOfrecido   FOREIGN KEY (LibroOfrecidoId)   REFERENCES dbo.Libros (Id),
        CONSTRAINT FK_Intercambios_Solicitante     FOREIGN KEY (SolicitanteId)     REFERENCES dbo.Usuarios (Id),
        CONSTRAINT CK_Intercambios_Estado CHECK (Estado IN (N'Pendiente', N'Aceptado', N'Rechazado')),
        CONSTRAINT CK_Intercambios_LibrosDistintos CHECK (LibroSolicitadoId <> LibroOfrecidoId)
    );
END
GO

/* ---------------------------- ÍNDICES ---------------------------- */
-- Aceleran las búsquedas más comunes (catálogo, mis libros, mis intercambios).

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Libros_Titulo')
    CREATE INDEX IX_Libros_Titulo ON dbo.Libros (Titulo);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Libros_Grado')
    CREATE INDEX IX_Libros_Grado ON dbo.Libros (Grado);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Libros_UsuarioId')
    CREATE INDEX IX_Libros_UsuarioId ON dbo.Libros (UsuarioId);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_LibrosNecesitados_UsuarioId')
    CREATE INDEX IX_LibrosNecesitados_UsuarioId ON dbo.LibrosNecesitados (UsuarioId);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Intercambios_SolicitanteId')
    CREATE INDEX IX_Intercambios_SolicitanteId ON dbo.Intercambios (SolicitanteId);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Intercambios_LibroSolicitadoId')
    CREATE INDEX IX_Intercambios_LibroSolicitadoId ON dbo.Intercambios (LibroSolicitadoId);
GO

/* ------------------------- DATOS DE PRUEBA ------------------------- */
-- Solo se insertan si todavía no hay usuarios (para poder re-ejecutar el script).
-- Se usan Id fijos (IDENTITY_INSERT) para que los intercambios apunten a los libros correctos.

IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios)
BEGIN
    SET XACT_ABORT ON;   -- si algo falla, se deshace todo el bloque
    BEGIN TRANSACTION;

    SET IDENTITY_INSERT dbo.Usuarios ON;
    INSERT INTO dbo.Usuarios (Id, Nombre, Correo, Telefono, Contrasena) VALUES
    (1, N'María Fernández', N'padre1@correo.com', N'809-555-1234', N'mVl/xdQZi+F4h+Ay0nn2sQ==:7sxvr6VKjMn2o1gOgHMZ57YaPhG1+IRs9ZzbTFcy9pw='),
    (2, N'Juan Pérez',      N'padre2@correo.com', N'829-555-2345', N'vXP85ban8NSb7vMqlN7lNw==:UdfSarhAdrJ3L3Ax9v7bnyssQp+5XQ23idO8iFb0xL4='),
    (3, N'Ana Rodríguez',   N'padre3@correo.com', N'849-555-3456', N'zvVSAeutPbOxQClfGGgPBw==:BYPA9EJdHLk74TbDMju1QapTlNgSQdYKloWWcMqmNlA='),
    (4, N'Carlos Martínez', N'padre4@correo.com', N'809-555-4567', N'xW4dB+SyzvXuHBIylIiCQA==:I5h5V0hT1uj59q/WiO50fTN/NqDvCT+hqpX2tjw2U7Y='),
    (5, N'Luisa Gómez',     N'padre5@correo.com', N'829-555-5678', N'40KQ4vymHePmeR79+SJztw==:kC9V31GrrXFzvYV7jazRi9Kd8wkVCVuSnBvYRzUPPDE=');
    SET IDENTITY_INSERT dbo.Usuarios OFF;

    SET IDENTITY_INSERT dbo.Libros ON;
    INSERT INTO dbo.Libros (Id, UsuarioId, Titulo, Materia, Grado, Editorial, EstadoFisico, Disponible) VALUES
    -- María (1)
    (1,  1, N'Matemática 3',                  N'Matemática',         N'3.º Primaria',   N'Santillana', N'Bueno', 1),
    (2,  1, N'Lengua Española 3',             N'Lengua Española',    N'3.º Primaria',   N'Susaeta',    N'Nuevo', 1),
    (3,  1, N'Ciencias de la Naturaleza 5',   N'Ciencias Naturales', N'5.º Primaria',   N'Norma',      N'Usado', 0), -- intercambiado (Intercambio 2)
    (4,  1, N'Inglés Básico 1',               N'Inglés',             N'1.º Secundaria', N'Everest',    N'Bueno', 1),
    -- Juan (2)
    (5,  2, N'Matemática 4',                  N'Matemática',         N'4.º Primaria',   N'Santillana', N'Bueno', 1),
    (6,  2, N'Ciencias Sociales 3',           N'Ciencias Sociales',  N'3.º Primaria',   N'Santillana', N'Usado', 1),
    (7,  2, N'Lengua Española 5',             N'Lengua Española',    N'5.º Primaria',   N'Norma',      N'Nuevo', 0), -- intercambiado (Intercambio 2)
    (8,  2, N'Formación Integral Humana 2',   N'Formación Humana',   N'2.º Primaria',   N'Susaeta',    N'Bueno', 1),
    -- Ana (3)
    (9,  3, N'Matemática 1',                  N'Matemática',         N'1.º Secundaria', N'Santillana', N'Nuevo', 1),
    (10, 3, N'Ciencias de la Naturaleza 3',   N'Ciencias Naturales', N'3.º Primaria',   N'Everest',    N'Bueno', 1),
    (11, 3, N'Inglés 4',                      N'Inglés',             N'4.º Primaria',   N'Norma',      N'Usado', 1),
    (12, 3, N'Lengua Española 1',             N'Lengua Española',    N'1.º Secundaria', N'Santillana', N'Bueno', 1),
    -- Carlos (4)
    (13, 4, N'Ciencias Sociales 5',           N'Ciencias Sociales',  N'5.º Primaria',   N'Susaeta',    N'Bueno', 1),
    (14, 4, N'Matemática 6',                  N'Matemática',         N'6.º Primaria',   N'Norma',      N'Usado', 1),
    (15, 4, N'Física 4',                      N'Ciencias Naturales', N'4.º Secundaria', N'Santillana', N'Nuevo', 1),
    -- Luisa (5)
    (16, 5, N'Química 5',                     N'Ciencias Naturales', N'5.º Secundaria', N'Everest',    N'Bueno', 1),
    (17, 5, N'Historia Dominicana 3',         N'Ciencias Sociales',  N'3.º Secundaria', N'Susaeta',    N'Usado', 1),
    (18, 5, N'Matemática 3',                  N'Matemática',         N'3.º Primaria',   N'Norma',      N'Usado', 1);
    SET IDENTITY_INSERT dbo.Libros OFF;

    SET IDENTITY_INSERT dbo.LibrosNecesitados ON;
    INSERT INTO dbo.LibrosNecesitados (Id, UsuarioId, Titulo, Materia, Grado) VALUES
    (1, 1, N'Matemática 4',                N'Matemática',         N'4.º Primaria'),
    (2, 1, N'Ciencias Sociales 3',         N'Ciencias Sociales',  N'3.º Primaria'),
    (3, 2, N'Matemática 3',                N'Matemática',         N'3.º Primaria'),
    (4, 3, N'Matemática 6',                N'Matemática',         N'6.º Primaria'),
    (5, 3, N'Inglés Básico 1',             N'Inglés',             N'1.º Secundaria'),
    (6, 4, N'Química 5',                   N'Ciencias Naturales', N'5.º Secundaria'),
    (7, 5, N'Ciencias de la Naturaleza 3', N'Ciencias Naturales', N'3.º Primaria'),
    (8, 5, N'Lengua Española 3',           N'Lengua Española',    N'3.º Primaria');
    SET IDENTITY_INSERT dbo.LibrosNecesitados OFF;

    SET IDENTITY_INSERT dbo.Intercambios ON;
    INSERT INTO dbo.Intercambios (Id, LibroSolicitadoId, LibroOfrecidoId, SolicitanteId, Estado, Fecha, FechaRespuesta) VALUES
    -- Juan pide "Matemática 3" de María y ofrece "Matemática 4"  -> Pendiente
    (1, 1,  5,  2, N'Pendiente', DATEADD(DAY, -2, GETDATE()), NULL),
    -- María pidió "Lengua Española 5" de Juan y ofreció "Ciencias de la Naturaleza 5" -> Aceptado
    (2, 7,  3,  1, N'Aceptado',  DATEADD(DAY, -9, GETDATE()), DATEADD(DAY, -8, GETDATE())),
    -- Ana pidió "Matemática 6" de Carlos y ofreció "Inglés 4" -> Rechazado
    (3, 14, 11, 3, N'Rechazado', DATEADD(DAY, -6, GETDATE()), DATEADD(DAY, -5, GETDATE())),
    -- Luisa pide "Ciencias de la Naturaleza 3" de Ana y ofrece "Historia Dominicana 3" -> Pendiente
    (4, 10, 17, 5, N'Pendiente', DATEADD(DAY, -1, GETDATE()), NULL),
    -- Ana pide "Inglés Básico 1" de María y ofrece "Matemática 1" -> Pendiente
    (5, 4,  9,  3, N'Pendiente', DATEADD(HOUR, -5, GETDATE()), NULL);
    SET IDENTITY_INSERT dbo.Intercambios OFF;

    COMMIT TRANSACTION;
    PRINT 'Datos de prueba insertados.';
END
ELSE
    PRINT 'Ya existían datos: no se insertaron datos de prueba.';
GO

/* ------------------------- COMPROBACIÓN ------------------------- */
SELECT Id, Nombre, Correo, Telefono FROM dbo.Usuarios;           -- (no mostramos el hash)
SELECT * FROM dbo.Libros;
SELECT * FROM dbo.LibrosNecesitados;
SELECT * FROM dbo.Intercambios;
GO
