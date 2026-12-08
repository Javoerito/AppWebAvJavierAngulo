/* =====================================================================
   Angulo.Javier.Ex1.sql  -  Evaluador de Restaurantes
   SQL Server 2017+  |  Ejecutar completo de una sola vez (F5)
   Requiere autenticacion mixta (SQL Server y Windows) en la instancia.
   ===================================================================== */
USE [master];
GO

-- 1) LOGIN
IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = N'Angulo.Javier.Ex1')
BEGIN
    CREATE LOGIN [Angulo.Javier.Ex1]
        WITH PASSWORD = N'Angulo123',
             CHECK_POLICY = OFF,
             CHECK_EXPIRATION = OFF,
             DEFAULT_DATABASE = [master];
END
GO

-- 2) BASE DE DATOS
IF DB_ID(N'Angulo.Javier.Ex1') IS NULL
BEGIN
    CREATE DATABASE [Angulo.Javier.Ex1];
END
GO

-- 3) USAR LA BASE
USE [Angulo.Javier.Ex1];
GO

-- 4) USUARIO mapeado al login
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'Angulo.Javier.Ex1')
BEGIN
    CREATE USER [Angulo.Javier.Ex1] FOR LOGIN [Angulo.Javier.Ex1];
END
GO

-- 5) ROL db_owner
ALTER ROLE [db_owner] ADD MEMBER [Angulo.Javier.Ex1];
GO

-- 6) TABLA
IF OBJECT_ID(N'dbo.Restaurantes', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Restaurantes
    (
        Id           INT IDENTITY(1,1) PRIMARY KEY,
        Nombre       NVARCHAR(100) NOT NULL,
        TipoComida   NVARCHAR(50)  NOT NULL,
        Calificacion INT           NOT NULL CHECK (Calificacion BETWEEN 1 AND 5),
        FechaVisita  DATE          NOT NULL,
        Comentarios  NVARCHAR(500) NULL
    );
END
GO

-- 7) DATOS DE PRUEBA
IF NOT EXISTS (SELECT 1 FROM dbo.Restaurantes)
BEGIN
    INSERT INTO dbo.Restaurantes (Nombre, TipoComida, Calificacion, FechaVisita, Comentarios) VALUES
    (N'La Ronda Criolla',    N'Ecuatoriana', 5, '2026-02-14', N'Excelente locro de papa y muy buena atención.'),
    (N'Pizzería Il Forno',   N'Italiana',    4, '2026-03-02', N'Masa delgada y crujiente, el local es algo ruidoso.'),
    (N'Sushi Kaze',          N'Japonesa',    3, '2026-03-21', N'Rolls frescos pero porciones pequeñas para el precio.'),
    (N'El Rincón del Taco',  N'Mexicana',    4, '2026-04-10', N'Tacos al pastor muy buenos, salsas picantes.'),
    (N'Cevichería Mar Azul', N'Mariscos',    5, '2026-05-01', N'El mejor ceviche de camarón que he probado.'),
    (N'Burger Station',      N'Comida rápida', 2, '2026-05-18', NULL);
END
GO

-- Verificacion
SELECT Id, Nombre, TipoComida, Calificacion, FechaVisita, Comentarios FROM dbo.Restaurantes;
GO
