/* =====================================================================
   VendAxAppDR - 03. Acceso para otra cuenta de Windows (opcional)
   Quien ejecuta instalar.ps1 ya tiene acceso. Use este script para dar
   permiso de lectura y escritura a otros equipos o cajeros.

   1. Seleccione la base de datos del sistema (por defecto DBPOSS).
   2. Cambie @cuenta por la cuenta o grupo real. No suba ese cambio a Git.
   ===================================================================== */
DECLARE @cuenta sysname = N'DOMINIO\usuario';

IF @cuenta = N'DOMINIO\usuario'
    THROW 50000, 'Indique la cuenta de Windows en @cuenta antes de ejecutar.', 1;
IF OBJECT_ID(N'dbo.Usuario') IS NULL
    THROW 50001, 'Seleccione primero la base de datos de VendAxAppDR.', 1;

DECLARE @q nvarchar(300) = QUOTENAME(@cuenta);
IF SUSER_ID(@cuenta) IS NULL
    EXEC (N'CREATE LOGIN ' + @q + N' FROM WINDOWS;');
IF USER_ID(@cuenta) IS NULL
    EXEC (N'CREATE USER ' + @q + N' FOR LOGIN ' + @q + N';');
EXEC (N'ALTER ROLE db_datareader ADD MEMBER ' + @q + N';');
EXEC (N'ALTER ROLE db_datawriter ADD MEMBER ' + @q + N';');
PRINT 'Listo: la cuenta puede leer y escribir en esta base de datos.';
GO
