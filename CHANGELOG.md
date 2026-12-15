# Cambios

## Sin publicar: diciembre de 2026

El proyecto pasa a llamarse **VendAxAppDR**.

### Agregado
- Instalador de la base de datos (`Database/instalar.ps1`) con esquema y datos de demostración.
- Generador propio de códigos de barras Code 128.
- Conexión configurable en `App.config`.
- Documentación de instalación y arquitectura, licencia comercial y política de seguridad.

### Corregido
- **Venta:** la pantalla se ajusta al monitor, acepta código de barras, exige registrar el pago antes de facturar y rechaza cantidades no válidas.
- **Venta:** la existencia total del artículo baja junto con la de la sucursal, y el detalle guarda la tasa de ITBIS.
- **ITBIS:** `18` y `0.18` se interpretan igual; antes podía cobrarse 1800 %.
- **Cobro:** funcionan los números del teclado y «Salir» ya no confirma el pago.
- **Recibo:** muestra subtotal e ITBIS y deja claro que no tiene valor fiscal.
- **Artículos:** si el guardado falla, no se tocan las existencias ni se borra lo escrito. La sucursal `1` se reconoce como `01`.
- **Categorías:** la secuencia avanza al crear una categoría, y crear una después de consultar otra ya no falla.
- **Caja:** «Cierre de Caja» abre la pantalla de movimientos, y se avisa si no se pueden sumar las ventas.
- Los montos se leen igual con cualquier configuración regional de Windows.

### Quitado
- iTextSharp y BouncyCastle.
- Nombres de equipo, rutas locales, material interno e imágenes de origen desconocido.

## Historial anterior

| Fecha | Cambio |
|---|---|
| 2026-12-05 | Nuevos formularios |
| 2026-11-25 | Pantalla de cobro |
| 2026-11-18 | Pantalla de venta y edición de artículos |
| 2026-11-11 | Categoría y subcategoría en artículos |
| 2026-11-09 | Nuevo diseño del inicio de sesión y del menú; estilos compartidos |
| 2026-10-21 | Búsqueda de suplidores |
| 2026-10-14 | Primera versión del módulo de productos |
| 2026-09-30 | Categorías y subcategorías |
| 2026-09-23 | Fecha y hora en el inicio de sesión |
| 2026-09-13 | Creación del proyecto |
