/*
 Proyecto: Sistema de Agendamiento y Gestion para Barberias y Salones de Belleza
 Equipo: Virus
 Base de datos: SistemaAgendamiento
 Motor: Microsoft SQL Server
 Crea las cuatro tablas del MVP y actualiza las instalaciones anteriores.
 Las citas existentes sin servicio conservan IdServicio en NULL.
 Ejecutar desde SQL Server Management Studio (SSMS).
*/

IF DB_ID(N'SistemaAgendamiento') IS NULL
BEGIN
    CREATE DATABASE SistemaAgendamiento;
END
GO

USE SistemaAgendamiento;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    /* 1. CLIENTE */
    IF OBJECT_ID(N'dbo.CLIENTE', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.CLIENTE
        (
            IdCliente INT IDENTITY(1,1) NOT NULL,
            Nombre NVARCHAR(100) NOT NULL,
            Telefono NVARCHAR(20) NOT NULL,
            Email NVARCHAR(120) NULL,
            CONSTRAINT PK_CLIENTE PRIMARY KEY (IdCliente)
        );
    END

    /* 2. PROFESIONAL */
    IF OBJECT_ID(N'dbo.PROFESIONAL', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.PROFESIONAL
        (
            IdProfesional INT IDENTITY(1,1) NOT NULL,
            Nombre NVARCHAR(100) NOT NULL,
            Especialidad NVARCHAR(80) NOT NULL,
            Activo BIT NOT NULL CONSTRAINT DF_PROFESIONAL_Activo DEFAULT (1),
            CONSTRAINT PK_PROFESIONAL PRIMARY KEY (IdProfesional)
        );
    END

    /* 3. SERVICIO */
    IF OBJECT_ID(N'dbo.SERVICIO', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.SERVICIO
        (
            IdServicio INT IDENTITY(1,1) NOT NULL,
            Nombre NVARCHAR(100) NOT NULL,
            DuracionMinutos INT NOT NULL,
            Precio DECIMAL(10,2) NOT NULL,
            Activo BIT NOT NULL CONSTRAINT DF_SERVICIO_Activo DEFAULT (1),
            CONSTRAINT PK_SERVICIO PRIMARY KEY (IdServicio),
            CONSTRAINT CK_SERVICIO_Duracion CHECK (DuracionMinutos > 0),
            CONSTRAINT CK_SERVICIO_Precio CHECK (Precio >= 0)
        );
    END

    /* 4. CITA */
    IF OBJECT_ID(N'dbo.CITA', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.CITA
        (
            IdCita INT IDENTITY(1,1) NOT NULL,
            FechaHoraInicio DATETIME2(0) NOT NULL,
            FechaHoraFin DATETIME2(0) NOT NULL,
            Estado NVARCHAR(20) NOT NULL CONSTRAINT DF_CITA_Estado DEFAULT (N'Programada'),
            IdCliente INT NOT NULL,
            IdProfesional INT NOT NULL,
            Observacion NVARCHAR(250) NULL,
            IdServicio INT NULL,
            CONSTRAINT PK_CITA PRIMARY KEY (IdCita),
            CONSTRAINT FK_CITA_CLIENTE FOREIGN KEY (IdCliente) REFERENCES dbo.CLIENTE(IdCliente),
            CONSTRAINT FK_CITA_PROFESIONAL FOREIGN KEY (IdProfesional) REFERENCES dbo.PROFESIONAL(IdProfesional),
            CONSTRAINT FK_CITA_SERVICIO FOREIGN KEY (IdServicio) REFERENCES dbo.SERVICIO(IdServicio),
            CONSTRAINT CK_CITA_RangoFecha CHECK (FechaHoraFin > FechaHoraInicio),
            CONSTRAINT CK_CITA_Estado CHECK (Estado IN (N'Programada', N'Atendida', N'Cancelada'))
        );
    END

    /* Actualizar el esquema anterior sin rellenar el servicio de las citas existentes. */
    IF COL_LENGTH(N'dbo.CITA', N'IdServicio') IS NULL
    BEGIN
        ALTER TABLE dbo.CITA ADD IdServicio INT NULL;
    END

    IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys
                   WHERE name = N'FK_CITA_SERVICIO'
                     AND parent_object_id = OBJECT_ID(N'dbo.CITA'))
    BEGIN
        EXEC sys.sp_executesql N'
            ALTER TABLE dbo.CITA WITH CHECK
            ADD CONSTRAINT FK_CITA_SERVICIO
            FOREIGN KEY (IdServicio) REFERENCES dbo.SERVICIO(IdServicio);';
    END

    /* Indice para consultar la agenda por profesional y fecha */
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_CITA_Profesional_Fecha' AND object_id = OBJECT_ID(N'dbo.CITA'))
    BEGIN
        CREATE INDEX IX_CITA_Profesional_Fecha ON dbo.CITA (IdProfesional, FechaHoraInicio, FechaHoraFin) INCLUDE (Estado);
    END

    /* Indice para consultar citas por cliente */
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_CITA_Cliente_Fecha' AND object_id = OBJECT_ID(N'dbo.CITA'))
    BEGIN
        CREATE INDEX IX_CITA_Cliente_Fecha ON dbo.CITA (IdCliente, FechaHoraInicio);
    END

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;

/* Verificar las tablas creadas */
SELECT TABLE_NAME AS Tabla
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE' AND TABLE_SCHEMA = 'dbo'
ORDER BY TABLE_NAME;

/* La validacion de solapamiento debe realizarse tambien en la logica de negocio antes de guardar o modificar una cita. */
/* Verificar la columna incorporada a CITA. */
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'CITA'
ORDER BY ORDINAL_POSITION;
GO
