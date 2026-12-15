# Guía de instalación

## Requisitos

| Componente | Detalle |
|---|---|
| Windows 10 u 11 | 64 bits |
| SQL Server Express | Con la instancia predeterminada `SQLEXPRESS` no hay que configurar nada |
| Visual Studio 2022 o posterior | Carga *Desarrollo de escritorio de .NET* y paquete de compatibilidad de .NET Framework 4.7.2 |

Visual Studio solo hace falta para compilar. Para ejecutar el programa basta Windows con .NET Framework 4.7.2 o posterior.

## 1. Crear la base de datos

Desde la carpeta del proyecto, con la cuenta de Windows que administra SQL Server:

```powershell
powershell -ExecutionPolicy Bypass -File .\Database\instalar.ps1
```

El script crea la base `DBPOSS`, las tablas, los datos de demostración y el usuario `admin` con la clave que usted escriba (mínimo 8 caracteres). Se puede repetir: no borra datos.

| Opción | Para qué sirve |
|---|---|
| `-Servidor "EQUIPO\INSTANCIA"` | Usar otro servidor o instancia |
| `-BaseDatos "OtroNombre"` | Cambiar el nombre de la base |
| `-Usuario "nombre"` | Cambiar el usuario administrador |
| `-SinDatosDemo` | Omitir los artículos, proveedores y categorías de ejemplo |

> Use una clave exclusiva para este programa: por ahora se guarda sin cifrar.

## 2. Configurar la conexión

Si usó `.\SQLEXPRESS` y `DBPOSS`, pase al punto 3. Si no, cambie `Data Source` e `Initial Catalog`:

- antes de compilar, en `PS07C3/App.config`;
- en un programa ya compilado, en `VendAxAppDR.exe.config`.

La conexión usa la cuenta de Windows. No guarde usuarios ni claves en esos archivos.

## 3. Compilar

En Visual Studio, abra `PS07C3/PS07C3.csproj` y pulse **F5**. O desde *Developer PowerShell*:

```powershell
msbuild PS07C3\PS07C3.csproj -t:Build -p:Configuration=Release
```

El programa queda en `PS07C3\bin\Release\VendAxAppDR.exe`.

## 4. Llevarlo a otro equipo

1. Copie toda la carpeta `PS07C3\bin\Release`, incluidos `VendAxAppDR.exe.config` y la carpeta `Imagen`.
2. Ajuste `Data Source` si la base está en otro equipo.
3. Para una base en red, habilite TCP/IP en SQL Server y dé acceso a la cuenta de Windows con `Database/03_permisos.sql`.

El uso en un negocio requiere una [licencia comercial](../LICENSE.md).

## Primeros pasos

1. Entre con `admin`.
2. En **Punto de venta → Apertura de Caja**, abra la caja `01`, cajero `1`, turno `1`.
3. En **Punto de venta → Punto de Venta (POS)**, escriba el código `1` y pulse Enter.
4. **F2** para cobrar y **F8** para guardar e imprimir el recibo.

Para cambiar el nombre, el RNC y la dirección del recibo, edite la fila `1` de la tabla `InfoCia`.

## Problemas frecuentes

| Síntoma | Qué revisar |
|---|---|
| No se encuentra el servidor | Que el servicio *SQL Server (SQLEXPRESS)* esté iniciado y que `Data Source` sea correcto |
| Error de inicio de sesión para su cuenta de Windows | Pida acceso con `Database/03_permisos.sql` |
| La clave debe tener al menos 8 caracteres | Ejecute de nuevo el instalador; continúa donde quedó |
| Un artículo nuevo no aparece al abrir la venta | Solo se muestran los favoritos; pulse **F5** para ver todos |
| Al facturar se abre una ventana para guardar un PDF | La impresora predeterminada es *Microsoft Print to PDF* |

## Si ya tenía una base anterior

Los archivos `Database/Alinear_DBPOSS_*.sql` adaptan versiones antiguas de la base. No los use en una instalación nueva. Haga una copia de seguridad antes de ejecutarlos.
