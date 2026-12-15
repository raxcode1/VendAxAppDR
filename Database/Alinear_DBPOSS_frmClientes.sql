/* =====================================================================
   Alinea DBPOSS con el modulo frmClientes (+ frmVENCTE, frmVENCIUDAD, frmVENTIPO)
   Basado en "Codigo SQL.txt" y "Codigo SQL 2.txt", adaptado al esquema real:
   - La tabla se llama Clientes (no NombreDeTuTabla)
   - FechaRegistro ya existe, no se vuelve a agregar
   - Se agregan Contacto, Sector, Ciudad y Foto, que el formulario usa
   Idempotente: se puede ejecutar varias veces.
   Ejecutar sobre .\SQLEXPRESS
   ===================================================================== */
USE DBPOSS;
GO
-- 1) Columnas nuevas en Clientes
IF COL_LENGTH('dbo.Clientes','BalancePendiente') IS NULL
    ALTER TABLE dbo.Clientes ADD BalancePendiente float NULL CONSTRAINT DF_Clientes_BalancePendiente DEFAULT (0);
IF COL_LENGTH('dbo.Clientes','TipoCliente') IS NULL
    ALTER TABLE dbo.Clientes ADD TipoCliente nvarchar(2) NULL;
IF COL_LENGTH('dbo.Clientes','FechaRegistro') IS NULL
    ALTER TABLE dbo.Clientes ADD FechaRegistro datetime NULL CONSTRAINT DF_Clientes_FechaRegistro DEFAULT (GETDATE());
IF COL_LENGTH('dbo.Clientes','Contacto') IS NULL
    ALTER TABLE dbo.Clientes ADD Contacto nvarchar(150) NULL;
IF COL_LENGTH('dbo.Clientes','Sector') IS NULL
    ALTER TABLE dbo.Clientes ADD Sector nvarchar(100) NULL;
IF COL_LENGTH('dbo.Clientes','Ciudad') IS NULL
    ALTER TABLE dbo.Clientes ADD Ciudad int NULL;
IF COL_LENGTH('dbo.Clientes','Foto') IS NULL
    ALTER TABLE dbo.Clientes ADD Foto varbinary(max) NULL;
GO
-- 2) Email -> Correo
IF COL_LENGTH('dbo.Clientes','Email') IS NOT NULL AND COL_LENGTH('dbo.Clientes','Correo') IS NULL
    EXEC sp_rename 'dbo.Clientes.Email', 'Correo', 'COLUMN';
GO
UPDATE dbo.Clientes SET BalancePendiente = 0 WHERE BalancePendiente IS NULL;
GO
-- 3) Tablas que faltan
IF OBJECT_ID('dbo.CIUDADES') IS NULL
    CREATE TABLE dbo.CIUDADES (
        IDPAIS       int NULL,
        IDCIUDAD     int NULL,
        CIUDADNOMBRE nvarchar(50) NULL
    ) ON [PRIMARY];
GO
IF OBJECT_ID('dbo.TIPOCLIENTES') IS NULL
    CREATE TABLE dbo.TIPOCLIENTES (
        IDTIPO     nvarchar(2)  NULL,
        TIPONOMBRE nvarchar(30) NULL
    ) ON [PRIMARY];
GO
-- 4) Datos iniciales (solo si las tablas estan vacias)
IF NOT EXISTS (SELECT 1 FROM dbo.CIUDADES)
    INSERT INTO dbo.CIUDADES (IDPAIS, IDCIUDAD, CIUDADNOMBRE) VALUES
    (1, 1, N'Santo Domingo'),      (1, 2, N'Santo Domingo Este'),
    (1, 3, N'Santo Domingo Norte'),(1, 4, N'Santo Domingo Oeste'),
    (1, 5, N'Santiago'),           (1, 6, N'La Romana'),
    (1, 7, N'San Pedro de Macoris'),(1, 8, N'La Vega'),
    (1, 9, N'Puerto Plata'),       (1,10, N'San Cristobal'),
    (1,11, N'Higuey'),             (1,12, N'San Francisco de Macoris'),
    (1,13, N'Bani'),               (1,14, N'Moca'),
    (1,15, N'Punta Cana');
GO
IF NOT EXISTS (SELECT 1 FROM dbo.TIPOCLIENTES)
    INSERT INTO dbo.TIPOCLIENTES (IDTIPO, TIPONOMBRE) VALUES
    (N'01', N'Consumidor Final'),
    (N'02', N'Credito Fiscal'),
    (N'03', N'Gubernamental'),
    (N'04', N'Regimen Especial'),
    (N'05', N'Mayorista');
GO
-- 5) El cliente CONSUMIDOR FINAL queda con valores por defecto
UPDATE dbo.Clientes SET TipoCliente = N'01', Ciudad = 1 WHERE ClienteID = N'00000001' AND TipoCliente IS NULL;
GO
-- Verificacion
SELECT COLUMN_NAME, DATA_TYPE FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Clientes' ORDER BY ORDINAL_POSITION;
GO
SELECT COUNT(*) AS Ciudades FROM dbo.CIUDADES;
SELECT COUNT(*) AS Tipos FROM dbo.TIPOCLIENTES;
GO
SELECT TABLE_NAME, COLUMN_NAME, DATA_TYPE FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME IN ('Ventas') ORDER BY ORDINAL_POSITION;
GO
SELECT TOP 5 * FROM Ventas;
