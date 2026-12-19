/* =====================================================================
   Script (seguro de re-ejecutar) para los microservicios MicroserviceSongV5
   y MicroserviceSongControllerV5. Ejecutar en SSMS / Azure Data Studio
   con un usuario administrador (sa o Windows).
   ===================================================================== */
USE master;
GO
IF DB_ID(N'BDD_PoliMusic') IS NULL
    CREATE DATABASE BDD_PoliMusic;
GO

-- Login a nivel servidor (si no existe)
IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = N'usr_polimusic')
    CREATE LOGIN usr_polimusic WITH PASSWORD = N'Politecnica1', CHECK_POLICY = OFF;
GO

USE BDD_PoliMusic;
GO

-- Usuario de base de datos con permisos de lectura y escritura
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'usr_polimusic')
    CREATE USER usr_polimusic FOR LOGIN usr_polimusic;
GO
ALTER ROLE db_datareader ADD MEMBER usr_polimusic;
ALTER ROLE db_datawriter ADD MEMBER usr_polimusic;
GO

-- Tabla TBL_SONG
IF OBJECT_ID(N'dbo.TBL_SONG', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TBL_SONG](
        [ID_SONG]   [int] IDENTITY(1,1) NOT NULL,
        [SONG_NAME] [varchar](50)  NOT NULL,
        [SONG_PATH] [varchar](255) NOT NULL,
        [PLAYS]     [int] NULL,
        CONSTRAINT [PK_TBL_SONG] PRIMARY KEY CLUSTERED ([ID_SONG] ASC) ON [PRIMARY]
    ) ON [PRIMARY];
END
GO

-- Datos de ejemplo (solo si la tabla está vacía)
IF NOT EXISTS (SELECT 1 FROM dbo.TBL_SONG)
BEGIN
    INSERT INTO dbo.TBL_SONG (SONG_NAME, SONG_PATH, PLAYS) VALUES
        ('Adventure', 'songs/bensound-adventure.mp3', 0),
        ('Sunny',     'songs/bensound-sunny.mp3',     5),
        ('Ukulele',   'songs/bensound-ukulele.mp3',   12);
END
GO
