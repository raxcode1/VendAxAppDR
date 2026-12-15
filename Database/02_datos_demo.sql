/* =====================================================================
   VendAxAppDR - 02. Datos de demostracion (ficticios, opcional)
   Solo se cargan si no hay productos. No usar en produccion.
   ===================================================================== */
IF NOT EXISTS (SELECT 1 FROM dbo.PRODUCTOS)
BEGIN
    SET XACT_ABORT ON;
    BEGIN TRAN;

    INSERT INTO dbo.SUCURSALES (IDSUCURSAL, NOMBREDESUCURSAL, ESTATUS)
    SELECT v.ID, v.NOMBRE, 1
      FROM (VALUES (N'02', N'Sucursal Santiago'), (N'03', N'Almacén Central')) v (ID, NOMBRE)
     WHERE NOT EXISTS (SELECT 1 FROM dbo.SUCURSALES S WHERE S.IDSUCURSAL = v.ID);

    IF NOT EXISTS (SELECT 1 FROM dbo.Categorias)
    BEGIN
        INSERT INTO dbo.Categorias (CategoriaID, CategoriaNombre, Descripcion) VALUES
        (1, N'BEBIDAS', N'Bebidas y refrescos'), (2, N'PASTAS', N'Pastas alimenticias'),
        (3, N'HIGIENE PERSONAL', N'Cuidado e higiene personal');
        INSERT INTO dbo.Categorias_Sub (IDCATEGORIA, SUBCATEGORIA, NOMBRE, ESTATUS) VALUES
        (N'01', N'01', N'AGUA', 1), (N'01', N'02', N'REFRESCOS', 1), (N'01', N'03', N'JUGOS', 1),
        (N'02', N'01', N'FIDEOS', 1), (N'02', N'02', N'ESPAGUETIS', 1), (N'02', N'04', N'CODITOS', 1),
        (N'03', N'01', N'SHAMPOO', 1), (N'03', N'02', N'JABÓN DE BAÑO', 1);
        UPDATE dbo.Secuencias SET CONTADOR = 3 WHERE ID = N'20';
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.Proveedores)
        INSERT INTO dbo.Proveedores (IdProveedor, NombreEmpresa, ESTATUS) VALUES
        (1, N'Suplidor Uno', 1), (2, N'Suplidor Dos', 1), (3, N'Suplidor Tres', 1);

    INSERT INTO dbo.PRODUCTOS (IDPRODUCTO, PRODUCTONOMBRE, COSTO, PRECIOA, PRECIOB, PRECIOC, PRECIOD, PRECIOE,
                               IMPUESTO, BARCODE, REORDEN, SUPLIDORID, CategoriaID, SUBCATEGORIA, FAVORITO, PrecioPorUnidad) VALUES
    (N'1', N'Agua Mineral 500 ml',         15,  25,  24,  23,  22,  20, 0.18, N'7460001000011', 50, 1, 1, 1, 1,  20),
    (N'2', N'Refresco de Cola 2 L',        60,  95,  90,  88,  85,  80, 0.18, N'7460001000028', 24, 1, 1, 2, 1,  80),
    (N'3', N'Jugo de Naranja 1 L',         70, 110, 105, 100,  98,  95, 0.18, N'7460001000035', 24, 2, 1, 3, 0,  95),
    (N'4', N'Espaguetis 400 g',            35,  55,  52,  50,  48,  45, 0.18, N'7460001000042', 30, 2, 2, 2, 1,  45),
    (N'5', N'Coditos 400 g',               33,  52,  50,  48,  46,  44, 0.18, N'7460001000059', 30, 3, 2, 4, 1,  44),
    (N'6', N'Jabón de Baño (3 unidades)',  80, 125, 120, 115, 110, 105, 0.18, N'7460001000066', 20, 3, 3, 2, 1, 105),
    (N'7', N'Shampoo 400 ml',             120, 185, 180, 175, 170, 165, 0.18, N'7460001000073', 12, 3, 3, 1, 0, 165);

    INSERT INTO dbo.StockSucursal (ProductoID, SucursalID, Cantidad) VALUES
    (N'1',N'01',120), (N'1',N'02',80), (N'1',N'03',300), (N'2',N'01',48), (N'2',N'02',36),
    (N'3',N'01',30), (N'3',N'03',60), (N'4',N'01',75), (N'4',N'02',40), (N'4',N'03',150),
    (N'5',N'01',60), (N'5',N'03',90), (N'6',N'01',25), (N'6',N'02',18), (N'7',N'01',14), (N'7',N'03',30);

    UPDATE P SET STOCK = S.TOTAL
      FROM dbo.PRODUCTOS P
      JOIN (SELECT ProductoID, SUM(Cantidad) AS TOTAL FROM dbo.StockSucursal GROUP BY ProductoID) S
        ON S.ProductoID = P.IDPRODUCTO;

    UPDATE dbo.Secuencias SET CONTADOR = 7 WHERE ID = N'4';
    COMMIT;
END
GO
