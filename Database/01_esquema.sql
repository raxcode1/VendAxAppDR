/* =====================================================================
   VendAxAppDR - 01. Esquema completo de la base de datos
   Crea las tablas que falten; no borra ni modifica las existentes.
   Lo ejecuta instalar.ps1. Para hacerlo a mano en SSMS, cree la base
   (por defecto DBPOSS), seleccionela y ejecute este archivo.
   ===================================================================== */
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'dbo.ARTICULOS_OFERTAS') IS NULL
CREATE TABLE dbo.ARTICULOS_OFERTAS (
    IDPRODUCTO nvarchar(30) NULL,
    OfertaCantPorCompra float NULL,
    CantidadOfertada float NULL,
    FechaDesde nvarchar(10) NULL,
    FechaFin nvarchar(10) NULL,
    PrecioOferta float NULL,
    Descuento float NULL
);
GO
IF OBJECT_ID(N'dbo.CAJAS') IS NULL
CREATE TABLE dbo.CAJAS (
    IDREGISTRO int IDENTITY(1,1) NOT NULL,
    IDSUCURSAL nvarchar(3) NOT NULL,
    IDCAJA nvarchar(2) NOT NULL,
    NOMBRE nvarchar(50) NULL,
    ACTIVA int NOT NULL CONSTRAINT DF_CAJAS_ACTIVA DEFAULT ((1)),
    FECHAREGISTRO datetime NULL CONSTRAINT DF_CAJAS_FECHAREGISTRO DEFAULT (getdate()),
    CONSTRAINT PK_CAJAS PRIMARY KEY (IDREGISTRO),
    CONSTRAINT UQ_CAJAS_IDSUCURSAL_IDCAJA UNIQUE (IDSUCURSAL, IDCAJA)
);
GO
IF OBJECT_ID(N'dbo.CAJASMVTO') IS NULL
CREATE TABLE dbo.CAJASMVTO (
    IDMVTO int IDENTITY(1,1) NOT NULL,
    IDSUCURSAL nvarchar(3) NOT NULL,
    IDCAJA nvarchar(2) NOT NULL,
    IDCAJERO int NOT NULL,
    IDTURNO int NOT NULL,
    FECHAAPERTURA datetime NOT NULL,
    FECHACIERRE datetime NULL,
    MONTOAPERTURA decimal(18,2) NOT NULL CONSTRAINT DF_CAJASMVTO_MONTOAPERTURA DEFAULT ((0)),
    MONTOCIERRE decimal(18,2) NULL,
    ACTIVO int NOT NULL CONSTRAINT DF_CAJASMVTO_ACTIVO DEFAULT ((1)),
    FECHAREGISTRO datetime NULL CONSTRAINT DF_CAJASMVTO_FECHAREGISTRO DEFAULT (getdate()),
    CONSTRAINT PK_CAJASMVTO PRIMARY KEY (IDMVTO)
);
GO
IF OBJECT_ID(N'dbo.Categorias') IS NULL
CREATE TABLE dbo.Categorias (
    RecordID int IDENTITY(1,1) NOT NULL,
    CategoriaID int NOT NULL,
    CategoriaNombre nvarchar(100) NOT NULL,
    Descripcion nvarchar(255) NULL,
    Activo int NOT NULL CONSTRAINT DF_Categorias_Activo DEFAULT ((1)),
    CONSTRAINT PK_Categorias PRIMARY KEY (RecordID)
);
GO
IF OBJECT_ID(N'dbo.Categorias_Sub') IS NULL
CREATE TABLE dbo.Categorias_Sub (
    ID int IDENTITY(1,1) NOT NULL,
    IDCATEGORIA nvarchar(2) NULL,
    SUBCATEGORIA nvarchar(2) NULL,
    NOMBRE nvarchar(90) NULL,
    ESTATUS int NULL,
    CONSTRAINT PK_Categorias_Sub PRIMARY KEY (ID)
);
GO
IF OBJECT_ID(N'dbo.CATEGORIAS_SUB_ESPECIFICA') IS NULL
CREATE TABLE dbo.CATEGORIAS_SUB_ESPECIFICA (
    ID int IDENTITY(1,1) NOT NULL,
    IDCATEGORIA nvarchar(2) NULL,
    SUBCATEGORIA nvarchar(2) NULL,
    ESPECIFICA nvarchar(2) NULL,
    NOMBRE nvarchar(90) NULL,
    ESTATUS int NULL,
    CONSTRAINT PK_CATEGORIAS_SUB_ESPECIFICA PRIMARY KEY (ID)
);
GO
IF OBJECT_ID(N'dbo.CIUDADES') IS NULL
CREATE TABLE dbo.CIUDADES (
    IDPAIS int NULL,
    IDCIUDAD int NULL,
    CIUDADNOMBRE nvarchar(50) NULL
);
GO
IF OBJECT_ID(N'dbo.Clientes') IS NULL
CREATE TABLE dbo.Clientes (
    RecordID int IDENTITY(1,1) NOT NULL,
    ClienteID nvarchar(11) NOT NULL,
    Documento nvarchar(11) NOT NULL,
    Nombre nvarchar(150) NOT NULL,
    Telefono nvarchar(20) NULL,
    Movil nvarchar(20) NULL,
    Correo nvarchar(100) NULL,
    Direccion nvarchar(255) NULL,
    DireccionEnvio nvarchar(max) NULL,
    FechaRegistro datetime NULL CONSTRAINT DF_Clientes_FechaRegistro DEFAULT (getdate()),
    Activo int NOT NULL CONSTRAINT DF_Clientes_Activo DEFAULT ((1)),
    BalancePendiente float NULL CONSTRAINT DF_Clientes_BalancePendiente DEFAULT ((0)),
    TipoCliente nvarchar(2) NULL,
    Contacto nvarchar(150) NULL,
    Sector nvarchar(100) NULL,
    Ciudad int NULL,
    Foto varbinary(max) NULL,
    CONSTRAINT PK_Clientes PRIMARY KEY (RecordID)
);
GO
IF OBJECT_ID(N'dbo.InfoCia') IS NULL
CREATE TABLE dbo.InfoCia (
    RecordID int IDENTITY(1,1) NOT NULL,
    IdInfocia int NOT NULL,
    CIANombre nvarchar(100) NULL,
    Telefono nvarchar(20) NULL,
    Direccion text NULL,
    Correo nvarchar(100) NOT NULL,
    RNC nvarchar(50) NOT NULL,
    ClienteContado nvarchar(20) NULL,
    CONSTRAINT PK_InfoCia PRIMARY KEY (IdInfocia),
    CONSTRAINT UQ_InfoCia_RNC UNIQUE (RNC),
    CONSTRAINT UQ_InfoCia_Correo UNIQUE (Correo)
);
GO
IF OBJECT_ID(N'dbo.PRODUCTOS') IS NULL
CREATE TABLE dbo.PRODUCTOS (
    IDPRODUCTO nvarchar(50) NOT NULL,
    PRODUCTONOMBRE nvarchar(100) NOT NULL,
    COSTO float NOT NULL CONSTRAINT DF_PRODUCTOS_COSTO DEFAULT ((0)),
    PRECIOA float NOT NULL CONSTRAINT DF_PRODUCTOS_PRECIOA DEFAULT ((0)),
    PRECIOB float NOT NULL CONSTRAINT DF_PRODUCTOS_PRECIOB DEFAULT ((0)),
    PRECIOC float NOT NULL CONSTRAINT DF_PRODUCTOS_PRECIOC DEFAULT ((0)),
    PRECIOD float NOT NULL CONSTRAINT DF_PRODUCTOS_PRECIOD DEFAULT ((0)),
    PRECIOE float NOT NULL CONSTRAINT DF_PRODUCTOS_PRECIOE DEFAULT ((0)),
    IMPUESTO float NOT NULL CONSTRAINT DF_PRODUCTOS_IMPUESTO DEFAULT ((0)),
    STOCK float NOT NULL CONSTRAINT DF_PRODUCTOS_STOCK DEFAULT ((0)),
    BARCODE nvarchar(50) NULL,
    FOTO varbinary(max) NULL,
    REORDEN float NOT NULL CONSTRAINT DF_PRODUCTOS_REORDEN DEFAULT ((0)),
    SUPLIDORID int NULL,
    CategoriaID int NULL,
    ESTATUS int NOT NULL CONSTRAINT DF_PRODUCTOS_ESTATUS DEFAULT ((1)),
    PrecioPorUnidad float NOT NULL CONSTRAINT DF_PRODUCTOS_PrecioPorUnidad DEFAULT ((0)),
    SUBCATEGORIA int NULL,
    SUBCATEGORIA_ESP int NULL,
    FAVORITO int NULL,
    CONSTRAINT PK_PRODUCTOS PRIMARY KEY (IDPRODUCTO)
);
GO
IF OBJECT_ID(N'dbo.Proveedores') IS NULL
CREATE TABLE dbo.Proveedores (
    IdProveedor int NOT NULL,
    NombreEmpresa nvarchar(100) NOT NULL,
    NombreContacto nvarchar(80) NULL,
    CargoContacto nvarchar(50) NULL,
    Direccion nvarchar(160) NULL,
    Ciudad nvarchar(60) NULL,
    Region nvarchar(60) NULL,
    Pais nvarchar(60) NULL,
    Telefono nvarchar(24) NULL,
    Correo nvarchar(240) NULL,
    ESTATUS int NULL,
    CONSTRAINT PK_Proveedores PRIMARY KEY (IdProveedor)
);
GO
IF OBJECT_ID(N'dbo.Secuencias') IS NULL
CREATE TABLE dbo.Secuencias (
    ID nvarchar(2) NULL,
    DESCRIPCION nvarchar(50) NULL,
    CONTADOR float NOT NULL CONSTRAINT DF_Secuencias_CONTADOR DEFAULT ((0))
);
GO
IF OBJECT_ID(N'dbo.StockSucursal') IS NULL
CREATE TABLE dbo.StockSucursal (
    RecordID int IDENTITY(1,1) NOT NULL,
    ProductoID nvarchar(50) NOT NULL,
    SucursalID nvarchar(2) NOT NULL,
    Cantidad int NOT NULL CONSTRAINT DF_StockSucursal_Cantidad DEFAULT ((0)),
    FechaActualizacion datetime NULL CONSTRAINT DF_StockSucursal_FechaActualizacion DEFAULT (getdate()),
    CONSTRAINT PK_StockSucursal PRIMARY KEY (RecordID),
    CONSTRAINT UQ_StockSucursal_ProductoID_SucursalID UNIQUE (ProductoID, SucursalID)
);
GO
IF OBJECT_ID(N'dbo.SUCURSALES') IS NULL
CREATE TABLE dbo.SUCURSALES (
    IDSUCURSAL nvarchar(3) NULL,
    NOMBREDESUCURSAL nvarchar(90) NULL,
    IDREGISTRO int IDENTITY(1,1) NOT NULL,
    DIRECCION text NULL,
    TELEFONO nvarchar(50) NULL,
    ESTATUS int NULL,
    CONSTRAINT PK_SUCURSALES PRIMARY KEY (IDREGISTRO),
    CONSTRAINT UQ_SUCURSALES_IDSUCURSAL UNIQUE (IDSUCURSAL)
);
GO
IF OBJECT_ID(N'dbo.TIPOCLIENTES') IS NULL
CREATE TABLE dbo.TIPOCLIENTES (
    IDTIPO nvarchar(2) NULL,
    TIPONOMBRE nvarchar(30) NULL
);
GO
IF OBJECT_ID(N'dbo.TURNOS') IS NULL
CREATE TABLE dbo.TURNOS (
    IDTURNO int NOT NULL,
    NOMBRE nvarchar(50) NULL,
    HORAINICIO nvarchar(5) NULL,
    HORAFIN nvarchar(5) NULL,
    ACTIVO int NOT NULL CONSTRAINT DF_TURNOS_ACTIVO DEFAULT ((1)),
    CONSTRAINT PK_TURNOS PRIMARY KEY (IDTURNO)
);
GO
IF OBJECT_ID(N'dbo.Usuario') IS NULL
CREATE TABLE dbo.Usuario (
    RecordID int IDENTITY(1,1) NOT NULL,
    DOCUMENTO nvarchar(20) NULL,
    NOMBRE nvarchar(150) NULL,
    USERS nvarchar(50) NULL,
    CLAVE nvarchar(max) NULL,
    POSICION nvarchar(5) NULL,
    CORREO nvarchar(150) NULL,
    ACTIVO int NULL CONSTRAINT DF_Usuario_ACTIVO DEFAULT ((1)),
    FOTO image NULL,
    SUCURSAL nvarchar(2) NULL,
    ESTATUS int NULL CONSTRAINT DF_Usuario_ESTATUS DEFAULT ((1)),
    PASSWRD nvarchar(max) NULL,
    AUTORIZA nvarchar(30) NULL,
    TURNO int NULL,
    CAJA nvarchar(2) NULL,
    CONSTRAINT PK_Usuario PRIMARY KEY (RecordID)
);
GO
IF OBJECT_ID(N'dbo.USUARIOPERMISOS') IS NULL
CREATE TABLE dbo.USUARIOPERMISOS (
    Users nvarchar(50) NOT NULL,
    OpcionMenu nvarchar(100) NOT NULL,
    DESCRIPCION nvarchar(100) NULL,
    Habilitado bit NOT NULL,
    CONSTRAINT PK_USUARIOPERMISOS PRIMARY KEY (Users, OpcionMenu)
);
GO
IF OBJECT_ID(N'dbo.Ventas') IS NULL
CREATE TABLE dbo.Ventas (
    RecordID int IDENTITY(1,1) NOT NULL,
    Factura nvarchar(11) NOT NULL,
    Fecha datetime NULL CONSTRAINT DF_Ventas_Fecha DEFAULT (getdate()),
    FechaVenta nvarchar(8) NOT NULL,
    UsuarioID int NOT NULL,
    IDCLIENTE nvarchar(11) NULL,
    ClienteID int NULL,
    RNC_Cedula nvarchar(20) NULL,
    RazonSocial nvarchar(200) NULL,
    TipoComprobante nvarchar(5) NULL,
    NCF nvarchar(20) NULL,
    Subtotal decimal(18,2) NOT NULL,
    Impuesto decimal(18,2) NOT NULL,
    Total decimal(18,2) NOT NULL,
    MetodoPago nvarchar(50) NULL,
    NumOrden nvarchar(3) NULL,
    Estado nvarchar(50) NULL CONSTRAINT DF_Ventas_Estado DEFAULT ('Completada'),
    IDSUCURSAL nvarchar(5) NULL,
    IDCAJA nvarchar(5) NULL,
    CONSTRAINT PK_Ventas PRIMARY KEY (RecordID)
);
GO
IF OBJECT_ID(N'dbo.VentasDetalle') IS NULL
CREATE TABLE dbo.VentasDetalle (
    RecordID int NOT NULL,
    Factura nvarchar(11) NOT NULL,
    ProductoID nvarchar(50) NOT NULL,
    Cantidad int NOT NULL,
    PrecioUnitario decimal(18,2) NOT NULL CONSTRAINT DF_VentasDetalle_PrecioUnitario DEFAULT ((0)),
    tasaImpuesto decimal(18,2) NULL CONSTRAINT DF_VentasDetalle_tasaImpuesto DEFAULT ((0)),
    Subtotal decimal(18,2) NOT NULL CONSTRAINT DF_VentasDetalle_Subtotal DEFAULT ((0)),
    NumOrden nvarchar(3) NULL
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_CAJASMVTO_CAJA')
    CREATE INDEX IX_CAJASMVTO_CAJA ON dbo.CAJASMVTO (IDSUCURSAL, IDCAJA, IDCAJERO, ACTIVO);
GO
-- Integridad referencial
IF OBJECT_ID(N'dbo.FK_Ventas_Clientes') IS NULL
    ALTER TABLE dbo.Ventas ADD CONSTRAINT FK_Ventas_Clientes
        FOREIGN KEY (ClienteID) REFERENCES dbo.Clientes (RecordID);
IF OBJECT_ID(N'dbo.FK_DetalleVentas_Productos') IS NULL
    ALTER TABLE dbo.VentasDetalle ADD CONSTRAINT FK_DetalleVentas_Productos
        FOREIGN KEY (ProductoID) REFERENCES dbo.PRODUCTOS (IDPRODUCTO);
IF OBJECT_ID(N'dbo.FK_StockSucursal_PRODUCTOS') IS NULL
    ALTER TABLE dbo.StockSucursal ADD CONSTRAINT FK_StockSucursal_PRODUCTOS
        FOREIGN KEY (ProductoID) REFERENCES dbo.PRODUCTOS (IDPRODUCTO);
GO
-- Catalogos minimos para que el sistema arranque (solo si estan vacios)
IF NOT EXISTS (SELECT 1 FROM dbo.Secuencias)
    INSERT INTO dbo.Secuencias (ID, DESCRIPCION, CONTADOR) VALUES
    (N'0', N'USUARIO', 0), (N'1', N'CLIENTE', 0), (N'2', N'FACTURA', 0), (N'3', N'RECIBOS', 0),
    (N'4', N'PRODUCTOS', 0), (N'5', N'NOTA DE DEBITO', 0), (N'6', N'NOTA DE CREDITO', 0),
    (N'7', N'ENTRADA DE DIARIO', 0), (N'9', N'CAJAS', 0), (N'20', N'CATEGORIAS', 0);

IF NOT EXISTS (SELECT 1 FROM dbo.TURNOS)
    INSERT INTO dbo.TURNOS (IDTURNO, NOMBRE, HORAINICIO, HORAFIN) VALUES
    (1, N'Mañana', N'07:00', N'15:00'), (2, N'Tarde', N'15:00', N'23:00'), (3, N'Noche', N'23:00', N'07:00');

IF NOT EXISTS (SELECT 1 FROM dbo.TIPOCLIENTES)
    INSERT INTO dbo.TIPOCLIENTES (IDTIPO, TIPONOMBRE) VALUES
    (N'01', N'Consumidor Final'), (N'02', N'Crédito Fiscal'), (N'03', N'Gubernamental'),
    (N'04', N'Régimen Especial'), (N'05', N'Mayorista');

IF NOT EXISTS (SELECT 1 FROM dbo.CIUDADES)
    INSERT INTO dbo.CIUDADES (IDPAIS, IDCIUDAD, CIUDADNOMBRE) VALUES
    (1, 1, N'Santo Domingo'), (1, 2, N'Santo Domingo Este'), (1, 3, N'Santo Domingo Norte'),
    (1, 4, N'Santo Domingo Oeste'), (1, 5, N'Santiago'), (1, 6, N'La Romana'),
    (1, 7, N'San Pedro de Macorís'), (1, 8, N'La Vega'), (1, 9, N'Puerto Plata'),
    (1, 10, N'San Cristóbal'), (1, 11, N'Higüey'), (1, 12, N'San Francisco de Macorís'),
    (1, 13, N'Baní'), (1, 14, N'Moca'), (1, 15, N'Punta Cana');

IF NOT EXISTS (SELECT 1 FROM dbo.SUCURSALES)
    INSERT INTO dbo.SUCURSALES (IDSUCURSAL, NOMBREDESUCURSAL, ESTATUS) VALUES (N'01', N'Sucursal Principal', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.CAJAS)
    INSERT INTO dbo.CAJAS (IDSUCURSAL, IDCAJA, NOMBRE) VALUES (N'01', N'01', N'Caja 01 - Principal');

-- Cliente de contado: el POS lo necesita para registrar ventas
IF NOT EXISTS (SELECT 1 FROM dbo.Clientes)
    INSERT INTO dbo.Clientes (ClienteID, Documento, Nombre, TipoCliente, Ciudad)
    VALUES (N'00000001', N'00000000000', N'CONSUMIDOR FINAL', N'01', 1);

-- Datos ficticios: cambielos por los de la empresa
IF NOT EXISTS (SELECT 1 FROM dbo.InfoCia)
    INSERT INTO dbo.InfoCia (IdInfocia, CIANombre, Telefono, Direccion, Correo, RNC, ClienteContado)
    VALUES (1, N'Empresa Demo SRL', N'809-555-0100', 'Calle Ejemplo #1, Santo Domingo', N'demo@example.com', N'000000000', N'00000001');
GO
