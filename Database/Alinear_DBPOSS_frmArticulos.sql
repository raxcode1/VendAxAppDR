/* =====================================================================
   Alinea DBPOSS con el modulo frmArticulos (ArticuloRepositorio)
   - Conserva la tabla Productos original (vacia) como Productos_old
   - Crea PRODUCTOS y SUCURSALES con las columnas que usa el codigo
   - Reapunta la FK de StockSucursal y carga datos de prueba
   Ejecutar en SSMS sobre .\SQLEXPRESS
   ===================================================================== */
USE DBPOSS;
GO
-- 1) Conservar la tabla original (no se borra nada)
IF OBJECT_ID('Productos_old') IS NULL AND COL_LENGTH('Productos','IDPRODUCTO') IS NULL
BEGIN
    DECLARE @fk sysname = (SELECT TOP 1 name FROM sys.foreign_keys
                           WHERE parent_object_id = OBJECT_ID('StockSucursal')
                             AND referenced_object_id = OBJECT_ID('Productos'));
    IF @fk IS NOT NULL EXEC('ALTER TABLE StockSucursal DROP CONSTRAINT ' + @fk);
    EXEC sp_rename 'Productos', 'Productos_old';
END
GO
-- 2) Tabla PRODUCTOS segun ArticuloModel / ArticuloRepositorio
IF OBJECT_ID('PRODUCTOS') IS NULL
BEGIN
    DECLARE @len varchar(10) = CAST(COL_LENGTH('StockSucursal','ProductoID') / 2 AS varchar(10));
    EXEC('CREATE TABLE PRODUCTOS (
        IDPRODUCTO      nvarchar(' + @len + ') NOT NULL CONSTRAINT PK_PRODUCTOS_IDPRODUCTO PRIMARY KEY,
        PRODUCTONOMBRE  nvarchar(100) NOT NULL,
        COSTO           float NOT NULL CONSTRAINT DF_PRODUCTOS_COSTO   DEFAULT 0,
        PRECIOA         float NOT NULL CONSTRAINT DF_PRODUCTOS_PRECIOA DEFAULT 0,
        PRECIOB         float NOT NULL CONSTRAINT DF_PRODUCTOS_PRECIOB DEFAULT 0,
        PRECIOC         float NOT NULL CONSTRAINT DF_PRODUCTOS_PRECIOC DEFAULT 0,
        PRECIOD         float NOT NULL CONSTRAINT DF_PRODUCTOS_PRECIOD DEFAULT 0,
        PRECIOE         float NOT NULL CONSTRAINT DF_PRODUCTOS_PRECIOE DEFAULT 0,
        IMPUESTO        float NOT NULL CONSTRAINT DF_PRODUCTOS_IMPUESTO DEFAULT 0,
        STOCK           float NOT NULL CONSTRAINT DF_PRODUCTOS_STOCK   DEFAULT 0,
        BARCODE         nvarchar(50)  NULL,
        FOTO            varbinary(max) NULL,
        REORDEN         float NOT NULL CONSTRAINT DF_PRODUCTOS_REORDEN DEFAULT 0,
        SUPLIDORID      int NULL,
        CategoriaID     int NULL,
        ESTATUS         int NOT NULL CONSTRAINT DF_PRODUCTOS_ESTATUS DEFAULT 1,
        PrecioPorUnidad float NOT NULL CONSTRAINT DF_PRODUCTOS_PXU DEFAULT 0)');
END
GO
-- 3) Tabla SUCURSALES (la usan ObtenerExistencias, Buscar.Sucursales y frmVENSUCURSAL)
IF OBJECT_ID('SUCURSALES') IS NULL
BEGIN
    DECLARE @len2 varchar(10) = CAST(COL_LENGTH('StockSucursal','SucursalID') / 2 AS varchar(10));
    EXEC('CREATE TABLE SUCURSALES (
        IDSUCURSAL       nvarchar(' + @len2 + ') NOT NULL CONSTRAINT PK_SUCURSALES PRIMARY KEY,
        NOMBREDESUCURSAL nvarchar(100) NOT NULL)');
END
GO
-- 4) Integridad referencial de StockSucursal
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_StockSucursal_PRODUCTOS')
    ALTER TABLE StockSucursal ADD CONSTRAINT FK_StockSucursal_PRODUCTOS
        FOREIGN KEY (ProductoID) REFERENCES PRODUCTOS (IDPRODUCTO);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_StockSucursal_SUCURSALES')
    ALTER TABLE StockSucursal ADD CONSTRAINT FK_StockSucursal_SUCURSALES
        FOREIGN KEY (SucursalID) REFERENCES SUCURSALES (IDSUCURSAL);
GO
-- 5) Datos de prueba (solo si las tablas estan vacias)
IF NOT EXISTS (SELECT 1 FROM SUCURSALES)
    INSERT INTO SUCURSALES (IDSUCURSAL, NOMBREDESUCURSAL) VALUES
    ('01', 'Sucursal Principal - Santo Domingo'),
    ('02', 'Sucursal Santiago'),
    ('03', 'Almacen Central');

IF NOT EXISTS (SELECT 1 FROM PRODUCTOS)
BEGIN
    INSERT INTO PRODUCTOS (IDPRODUCTO, PRODUCTONOMBRE, COSTO, PRECIOA, PRECIOB, PRECIOC, PRECIOD, PRECIOE,
                           IMPUESTO, BARCODE, REORDEN, SUPLIDORID, CategoriaID, ESTATUS, PrecioPorUnidad) VALUES
    ('1', 'Agua Mineral 500 ml',          15,  25,  24,  23,  22,  20, 0.18, '7460001000011', 50, 1, 1, 1,  20),
    ('2', 'Refresco de Cola 2 L',         60,  95,  90,  88,  85,  80, 0.18, '7460001000028', 24, 1, 1, 1,  80),
    ('3', 'Jugo de Naranja 1 L',          70, 110, 105, 100,  98,  95, 0.18, '7460001000035', 24, 2, 1, 1,  95),
    ('4', 'Espaguetis 400 g',             35,  55,  52,  50,  48,  45, 0.18, '7460001000042', 30, 2, 2, 1,  45),
    ('5', 'Coditos 400 g',                33,  52,  50,  48,  46,  44, 0.18, '7460001000059', 30, 3, 2, 1,  44),
    ('6', 'Jabon de Bano (3 unidades)',   80, 125, 120, 115, 110, 105, 0.18, '7460001000066', 20, 3, 3, 1, 105),
    ('7', 'Shampoo 400 ml',              120, 185, 180, 175, 170, 165, 0.18, '7460001000073', 12, 3, 3, 1, 165),
    ('8', 'Pasta Larga 250 g (Descontinuada)', 20, 35, 34, 33, 32, 30, 0.18, '7460001000080', 0, 2, 2, 0, 30);

    INSERT INTO StockSucursal (ProductoID, SucursalID, Cantidad, FechaActualizacion) VALUES
    ('1','01',120,GETDATE()), ('1','02',80,GETDATE()), ('1','03',300,GETDATE()),
    ('2','01', 48,GETDATE()), ('2','02',36,GETDATE()),
    ('3','01', 30,GETDATE()), ('3','03',60,GETDATE()),
    ('4','01', 75,GETDATE()), ('4','02',40,GETDATE()), ('4','03',150,GETDATE()),
    ('5','01', 60,GETDATE()), ('5','03',90,GETDATE()),
    ('6','01', 25,GETDATE()), ('6','02',18,GETDATE()),
    ('7','01', 14,GETDATE()), ('7','03',30,GETDATE()),
    ('8','03', 10,GETDATE());

    -- STOCK total = suma de existencias por sucursal
    UPDATE P SET STOCK = S.TOTAL
      FROM PRODUCTOS P
      JOIN (SELECT ProductoID, SUM(Cantidad) AS TOTAL FROM StockSucursal GROUP BY ProductoID) S
        ON S.ProductoID = P.IDPRODUCTO;

    INSERT INTO ARTICULOS_OFERTAS (IDPRODUCTO, OfertaCantPorCompra, CantidadOfertada, FechaDesde, FechaFin, PrecioOferta, Descuento) VALUES
    ('2', 2, 1, '01/11/2026', '30/11/2026', 85, 10),
    ('4', 3, 1, '01/11/2026', '15/12/2026', 45, 5),
    ('6', 1, 0, '05/11/2026', '31/12/2026', 110, 12);

    -- Siguiente codigo de articulo sugerido por Busco.BuscaUltimoNumero("4")
    UPDATE Secuencias SET CONTADOR = 8 WHERE ID = 4;
END
GO
-- 6) Verificacion
SELECT 'PRODUCTOS' AS TABLA, COUNT(*) AS FILAS, SUM(CASE WHEN ESTATUS = 1 THEN 1 ELSE 0 END) AS ACTIVOS FROM PRODUCTOS
UNION ALL SELECT 'SUCURSALES', COUNT(*), NULL FROM SUCURSALES
UNION ALL SELECT 'StockSucursal', COUNT(*), NULL FROM StockSucursal
UNION ALL SELECT 'ARTICULOS_OFERTAS', COUNT(*), NULL FROM ARTICULOS_OFERTAS;
GO

-- 7) Subcategoria y subcategoria especifica del articulo (agregado 2026-11-13)
--    ObtenerUnArticulo las muestra en el tab "Registra"; Insertar/Actualizar las guardan.
IF COL_LENGTH('PRODUCTOS','SUBCATEGORIA') IS NULL
    ALTER TABLE PRODUCTOS ADD SUBCATEGORIA int NULL;
IF COL_LENGTH('PRODUCTOS','SUBCATEGORIA_ESP') IS NULL
    ALTER TABLE PRODUCTOS ADD SUBCATEGORIA_ESP int NULL;
GO
-- Subcategoria de los articulos de prueba (solo donde aun esta vacia)
UPDATE PRODUCTOS
   SET SUBCATEGORIA = CASE IDPRODUCTO WHEN '1' THEN 1 WHEN '2' THEN 2 WHEN '3' THEN 3
                                      WHEN '4' THEN 2 WHEN '5' THEN 4 WHEN '6' THEN 2 WHEN '8' THEN 3 END
 WHERE SUBCATEGORIA IS NULL AND IDPRODUCTO IN ('1','2','3','4','5','6','8');
GO
