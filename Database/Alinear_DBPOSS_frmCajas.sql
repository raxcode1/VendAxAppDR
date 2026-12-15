/* =====================================================================
   Alinea DBPOSS con los modulos frmCajas y frmCajasMvto
   (+ frmVENCAJAS, frmVENCAJERO, frmVENTURNO)
   - CAJAS      : maestro de cajas por sucursal (borrado logico con ACTIVA)
   - TURNOS     : catalogo de turnos (Usuario.TURNO ya es int)
   - CAJASMVTO  : aperturas / cierres de caja (borrado logico con ACTIVO)
   Idempotente: se puede ejecutar varias veces.
   Ejecutar sobre .\SQLEXPRESS
   ===================================================================== */
USE DBPOSS;
GO
-- 1) Maestro de cajas
IF OBJECT_ID('dbo.CAJAS') IS NULL
    CREATE TABLE dbo.CAJAS (
        IDREGISTRO    int IDENTITY(1,1) NOT NULL CONSTRAINT PK_CAJAS PRIMARY KEY,
        IDSUCURSAL    nvarchar(3)  NOT NULL,
        IDCAJA        nvarchar(2)  NOT NULL,
        NOMBRE        nvarchar(50) NULL,
        ACTIVA        int NOT NULL CONSTRAINT DF_CAJAS_ACTIVA DEFAULT (1),
        FECHAREGISTRO datetime NULL CONSTRAINT DF_CAJAS_FECHAREGISTRO DEFAULT (GETDATE()),
        CONSTRAINT UQ_CAJAS_SUCURSAL_CAJA UNIQUE (IDSUCURSAL, IDCAJA)
    ) ON [PRIMARY];
GO
-- 2) Turnos
IF OBJECT_ID('dbo.TURNOS') IS NULL
    CREATE TABLE dbo.TURNOS (
        IDTURNO    int NOT NULL CONSTRAINT PK_TURNOS PRIMARY KEY,
        NOMBRE     nvarchar(50) NULL,
        HORAINICIO nvarchar(5)  NULL,
        HORAFIN    nvarchar(5)  NULL,
        ACTIVO     int NOT NULL CONSTRAINT DF_TURNOS_ACTIVO DEFAULT (1)
    ) ON [PRIMARY];
GO
-- 3) Movimientos de caja
IF OBJECT_ID('dbo.CAJASMVTO') IS NULL
    CREATE TABLE dbo.CAJASMVTO (
        IDMVTO        int IDENTITY(1,1) NOT NULL CONSTRAINT PK_CAJASMVTO PRIMARY KEY,
        IDSUCURSAL    nvarchar(3)   NOT NULL,
        IDCAJA        nvarchar(2)   NOT NULL,
        IDCAJERO      int           NOT NULL,   -- Usuario.RecordID
        IDTURNO       int           NOT NULL,   -- TURNOS.IDTURNO
        FECHAAPERTURA datetime      NOT NULL,
        FECHACIERRE   datetime      NULL,       -- NULL = caja abierta
        MONTOAPERTURA decimal(18,2) NOT NULL CONSTRAINT DF_CAJASMVTO_MONTOAPERTURA DEFAULT (0),
        MONTOCIERRE   decimal(18,2) NULL,
        ACTIVO        int NOT NULL CONSTRAINT DF_CAJASMVTO_ACTIVO DEFAULT (1),
        FECHAREGISTRO datetime NULL CONSTRAINT DF_CAJASMVTO_FECHAREGISTRO DEFAULT (GETDATE())
    ) ON [PRIMARY];
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_CAJASMVTO_CAJA')
    CREATE INDEX IX_CAJASMVTO_CAJA ON dbo.CAJASMVTO (IDSUCURSAL, IDCAJA, IDCAJERO, ACTIVO);
GO
-- 4) Datos iniciales (solo si las tablas estan vacias)
IF NOT EXISTS (SELECT 1 FROM dbo.TURNOS)
    INSERT INTO dbo.TURNOS (IDTURNO, NOMBRE, HORAINICIO, HORAFIN) VALUES
    (1, N'Manana', N'07:00', N'15:00'),
    (2, N'Tarde',  N'15:00', N'23:00'),
    (3, N'Noche',  N'23:00', N'07:00');
GO
IF NOT EXISTS (SELECT 1 FROM dbo.CAJAS)
    INSERT INTO dbo.CAJAS (IDSUCURSAL, IDCAJA, NOMBRE) VALUES
    (N'01', N'01', N'Caja 01 - Principal'),
    (N'01', N'02', N'Caja 02 - Principal'),
    (N'02', N'01', N'Caja 01 - Santiago');
GO
-- Verificacion
SELECT * FROM dbo.CAJAS;
SELECT * FROM dbo.TURNOS;
SELECT TABLE_NAME, COLUMN_NAME, DATA_TYPE FROM INFORMATION_SCHEMA.COLUMNS
 WHERE TABLE_NAME IN ('CAJAS','TURNOS','CAJASMVTO') ORDER BY TABLE_NAME, ORDINAL_POSITION;
GO
