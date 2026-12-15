# Arquitectura

Aplicación de escritorio de dos capas: los formularios de Windows hablan directamente con SQL Server mediante ADO.NET.

```mermaid
flowchart LR
    U[Usuario] --> F[Formularios<br/>Windows Forms]
    F --> C[Controladores<br/>artículos, categorías, acceso]
    F --> H[Clases compartidas<br/>consultas, diseño, validación]
    C --> D[(SQL Server)]
    H --> D
    F --> D
```

Artículos, categorías e inicio de sesión pasan por un controlador. La venta, la caja y los clientes consultan la base desde el propio formulario.

## Carpetas

| Ruta | Contenido |
|---|---|
| `PS07C3/Formulario` | Pantallas. Las `frmVEN*` son ventanas de búsqueda que se abren con F4 o el botón «…» |
| `PS07C3/Controller`, `PS07C3/Data` | Controladores y acceso a datos |
| `PS07C3/Modelo` | Clases de datos e interfaces |
| `PS07C3/Clases` | Conexión, consultas comunes, diseño, imágenes y códigos de barras |
| `Database` | Esquema, datos de ejemplo, permisos e instalador |

`frmProductos.cs` (fuera de la compilación) y `frmPOS.cs` son pantallas anteriores; las actuales son `frmArticulos.cs` y `frmPVTA.cs`.

## Recorrido de una venta

```mermaid
sequenceDiagram
    actor C as Cajero
    participant V as frmPVTA
    participant P as frmPays
    participant B as SQL Server
    C->>V: Código o catálogo
    V->>B: Busca precio e ITBIS
    C->>V: F2
    V->>P: Subtotal, ITBIS y total
    P-->>V: Método, recibido y devuelta
    C->>V: F8
    V->>B: Transacción: Ventas, VentasDetalle, existencias
    V->>B: Avanza la secuencia de facturas
    V-->>C: Recibo impreso
```

Si algo falla antes de confirmar la transacción, no queda nada guardado. Si falla la impresión, la venta se conserva y el programa avisa.

## Datos

```mermaid
erDiagram
    CATEGORIAS ||--o{ CATEGORIAS_SUB : agrupa
    CATEGORIAS ||--o{ PRODUCTOS : clasifica
    PROVEEDORES ||--o{ PRODUCTOS : suministra
    PRODUCTOS ||--o{ STOCKSUCURSAL : "existencia en"
    SUCURSALES ||--o{ STOCKSUCURSAL : almacena
    CLIENTES ||--o{ VENTAS : compra
    VENTAS ||--|{ VENTASDETALLE : contiene
    PRODUCTOS ||--o{ VENTASDETALLE : "se vende en"
    CAJAS ||--o{ CAJASMVTO : "abre y cierra"
    USUARIO ||--o{ USUARIOPERMISOS : tiene
```

La base impone las relaciones de ventas con clientes, del detalle con productos y de las existencias con productos. Las demás son lógicas y las cuida la aplicación. El [diagrama completo](capturas/10-diagrama-base-de-datos.png) muestra las columnas principales.

| Regla | Detalle |
|---|---|
| ITBIS | Se guarda como fracción: `0.18` es 18 %. La pantalla acepta `18` o `0.18` |
| Precio de venta | El POS usa el precio E |
| Existencias | Por sucursal en `StockSucursal`; `PRODUCTOS.STOCK` es la suma |
| Secuencias | Tabla `Secuencias`: `1` clientes, `2` facturas, `4` artículos, `20` categorías |
| Permisos | `UsuarioPermisos` guarda qué opciones del menú ve cada usuario |
| Borrado | Los artículos, las categorías y los clientes se desactivan, no se eliminan |

## Formato regional

`Program.ConfigurarCultura` fija el formato dominicano (`1,234.56`, `RD$`, `dd/MM/yyyy`) sin depender de la configuración de Windows.

## Deuda técnica

- Contraseñas en texto plano.
- La factura se numera leyendo y luego actualizando un contador, fuera de la transacción.
- La interfaz y las consultas SQL están mezcladas en varias pantallas.
- No hay pruebas automatizadas.
- `Clases/Busco.cs` y `Clases/Buscar.cs` repiten parte de las consultas.
