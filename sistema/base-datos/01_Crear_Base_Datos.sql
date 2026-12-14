/*
 Proyecto: Sistema de Agendamiento y Gestion para Barberias y Salones de Belleza
 Equipo: Virus
 Base de datos: SistemaAgendamiento
 Motor: Microsoft SQL Server
 Crea las seis tablas y actualiza las instalaciones anteriores compatibles.
 Las citas existentes sin servicio conservan IdServicio en NULL.
 Ejecutar desde SQL Server Management Studio (SSMS).
*/

IF DB_ID(N'SistemaAgendamiento') IS NULL
BEGIN
    CREATE DATABASE SistemaAgendamiento;
END
GO

USE SistemaAgendamiento;
-- INICIO_ESQUEMA_APLICACION
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;
    DECLARE @bloqueoEsquema INT;
    EXEC @bloqueoEsquema = sys.sp_getapplock
        @Resource = N'BarberBeauty:Esquema', @LockMode = 'Exclusive',
        @LockOwner = 'Transaction', @LockTimeout = 30000;
    IF @bloqueoEsquema < 0
        THROW 51000, 'No se pudo obtener el acceso exclusivo al esquema.', 1;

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

    /* Completar instalaciones anteriores sin sobrescribir catálogos existentes. */
    IF COL_LENGTH(N'dbo.PROFESIONAL', N'Activo') IS NULL
        ALTER TABLE dbo.PROFESIONAL ADD Activo BIT NOT NULL CONSTRAINT DF_PROFESIONAL_Activo DEFAULT (1) WITH VALUES;
    IF COL_LENGTH(N'dbo.SERVICIO', N'Activo') IS NULL
        ALTER TABLE dbo.SERVICIO ADD Activo BIT NOT NULL CONSTRAINT DF_SERVICIO_Activo DEFAULT (1) WITH VALUES;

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

    IF COL_LENGTH(N'dbo.CLIENTE', N'Preferencias') IS NULL
        ALTER TABLE dbo.CLIENTE ADD Preferencias NVARCHAR(500) NULL;

    IF OBJECT_ID(N'dbo.HORARIO_PROFESIONAL', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.HORARIO_PROFESIONAL (
            IdProfesional INT NOT NULL REFERENCES dbo.PROFESIONAL(IdProfesional),
            Dia TINYINT NOT NULL CHECK (Dia BETWEEN 0 AND 6),
            Apertura TIME(0) NULL,
            Cierre TIME(0) NULL,
            DescansoInicio TIME(0) NULL,
            DescansoFin TIME(0) NULL,
            PRIMARY KEY (IdProfesional, Dia),
            CHECK ((Apertura IS NULL AND Cierre IS NULL) OR
                   (Apertura IS NOT NULL AND Cierre IS NOT NULL AND Apertura < Cierre)),
            CHECK ((DescansoInicio IS NULL AND DescansoFin IS NULL) OR
                   (DescansoInicio IS NOT NULL AND DescansoFin IS NOT NULL AND Apertura IS NOT NULL
                    AND Cierre IS NOT NULL AND Apertura <= DescansoInicio
                    AND DescansoInicio < DescansoFin AND DescansoFin <= Cierre))
        );
    END;

    IF OBJECT_ID(N'dbo.BLOQUEO_AGENDA', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.BLOQUEO_AGENDA (
            IdBloqueo INT IDENTITY PRIMARY KEY,
            IdProfesional INT NOT NULL REFERENCES dbo.PROFESIONAL(IdProfesional),
            Inicio DATETIME2(0) NOT NULL,
            Fin DATETIME2(0) NOT NULL,
            Motivo NVARCHAR(100) NOT NULL,
            CHECK (Inicio < Fin)
        );
        CREATE INDEX IX_BLOQUEO_Profesional_Inicio ON dbo.BLOQUEO_AGENDA (IdProfesional, Inicio) INCLUDE (Fin);
    END;

    IF EXISTS (SELECT 1 FROM sys.check_constraints
               WHERE parent_object_id = OBJECT_ID(N'dbo.CITA') AND name = N'CK_CITA_Estado'
                 AND definition NOT LIKE N'%Ausente%')
        ALTER TABLE dbo.CITA DROP CONSTRAINT CK_CITA_Estado;

    IF OBJECT_ID(N'dbo.CK_CITA_Estado', N'C') IS NULL
        ALTER TABLE dbo.CITA WITH CHECK ADD CONSTRAINT CK_CITA_Estado
            CHECK (Estado IN (N'Programada', N'Llegó', N'Atendida', N'Ausente', N'Cancelada'));

    EXEC sys.sp_executesql N'
        CREATE OR ALTER FUNCTION dbo.TurnoHabilitado
        (@profesional INT, @inicio DATETIME2(0), @fin DATETIME2(0))
        RETURNS TABLE AS RETURN
        (
            SELECT 1 AS Habilitado
            WHERE NOT EXISTS (
                SELECT 1 FROM dbo.HORARIO_PROFESIONAL h
                CROSS APPLY (VALUES (((DATEDIFF(day, CONVERT(date, ''19000101''), @inicio) % 7) + 7) % 7)) dia(Indice)
                WHERE h.IdProfesional = @profesional
                    AND (
                        (h.Dia = dia.Indice AND (
                            h.Apertura IS NULL OR CONVERT(time, @inicio) < h.Apertura
                            OR CONVERT(date, @inicio) <> CONVERT(date, @fin) OR CONVERT(time, @fin) > h.Cierre
                            OR (h.DescansoInicio < CONVERT(time, @fin) AND h.DescansoFin > CONVERT(time, @inicio))
                        ))
                        OR DATEADD(day, ((h.Dia - dia.Indice + 6) % 7) + 1,
                                   CONVERT(datetime2, CONVERT(date, @inicio))) < @fin
                    )
            )
            AND NOT EXISTS (
                SELECT 1 FROM dbo.BLOQUEO_AGENDA b
                WHERE b.IdProfesional = @profesional AND b.Inicio < @fin AND b.Fin > @inicio
            )
        );';

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
-- FIN_ESQUEMA_APLICACION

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
