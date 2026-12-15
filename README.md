<p align="center">
  <img src="Docs/portada.png" alt="VendAxAppDR, punto de venta e inventario" width="640">
</p>

# VendAxAppDR

**Punto de venta e inventario de escritorio para comercios de República Dominicana.**
Ventas con ITBIS, cobro con devuelta, catálogo, existencias por sucursal, clientes y movimientos de caja, en Windows y con SQL Server.

![Plataforma](https://img.shields.io/badge/plataforma-Windows-0078D6)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4)
![Base de datos](https://img.shields.io/badge/SQL%20Server-Express-CC2927)
![Licencia](https://img.shields.io/badge/licencia-comercial-orange)
![Estado](https://img.shields.io/badge/estado-en%20desarrollo-yellow)

![Pantalla de venta](Docs/capturas/03-punto-de-venta.png)

> [!IMPORTANT]
> Versión de demostración, en desarrollo. Todavía no emite comprobantes fiscales y guarda las contraseñas de usuario sin cifrar. No la use con datos reales; vea [Estado y límites](#estado-y-límites).

## Qué hace

| Módulo | Funciones |
|---|---|
| **Punto de venta** | Búsqueda por código, código de barras o catálogo visual; cantidades; ITBIS por artículo; atajos F1 a F10 |
| **Cobro** | Efectivo o tarjeta (solo registra el método), cálculo de la devuelta y teclado en pantalla o físico |
| **Artículos** | Alta y edición, cinco precios, foto, código de barras Code 128 y existencias por sucursal |
| **Caja** | Cajas, apertura y cierre por cajero y turno; el cierre suma las ventas del período |
| **Clientes y categorías** | Registro, búsqueda, validación de datos y subcategorías |
| **Acceso** | Inicio de sesión y opciones del menú según los permisos del usuario |

## Capturas

| Cobro | Artículo |
|---|---|
| ![Cobro](Docs/capturas/04-cobro.png) | ![Artículo](Docs/capturas/05-articulo.png) |
| **Caja** | **Clientes** |
| ![Caja](Docs/capturas/07-caja.png) | ![Clientes](Docs/capturas/09-clientes.png) |

Más en [Docs/capturas](Docs/capturas). Todos los datos que aparecen son ficticios.

## Instalación rápida

**Necesita:** Windows 10 u 11, [SQL Server Express](https://www.microsoft.com/sql-server/sql-server-downloads) y [Visual Studio](https://visualstudio.microsoft.com/) con la carga de trabajo *Desarrollo de escritorio de .NET* y el paquete de compatibilidad de .NET Framework 4.7.2. No hay que descargar paquetes NuGet.

1. Descargue el código:

   ```powershell
   git clone https://github.com/raxcode1/PS07C3_2.git VendAxAppDR
   cd VendAxAppDR
   ```

2. Cree la base de datos. El instalador le pedirá una clave para el usuario `admin`:

   ```powershell
   powershell -ExecutionPolicy Bypass -File .\Database\instalar.ps1
   ```

3. Abra `PS07C3/PS07C3.csproj` en Visual Studio y pulse **F5**.

4. Entre con el usuario `admin` y la clave que eligió.

¿Otra instancia de SQL Server, otro equipo o errores al conectar? Vea la [guía de instalación](Docs/INSTALACION.md).

## Cómo está hecho

- **C# y Windows Forms** sobre .NET Framework 4.7.2, sin dependencias externas.
- **ADO.NET** con valores siempre en parámetros SQL; cada venta se guarda en una sola transacción.
- **Generador propio de Code 128**, sin bibliotecas de terceros.
- **Modelo, controlador y repositorio** en artículos, categorías e inicio de sesión.
- **Instalador repetible** en PowerShell que crea la base sin borrar datos existentes.

El detalle, con el modelo de datos, está en [Docs/ARQUITECTURA.md](Docs/ARQUITECTURA.md).

## Estado y límites

Lo que debe saber antes de evaluarla:

- **No emite NCF ni e-CF.** El recibo dice «Documento sin valor fiscal».
- **Las contraseñas se guardan en texto plano.** Es lo primero que hay que resolver antes de usarla en un negocio.
- **El pago con tarjeta no se conecta a ningún procesador**; solo queda anotado el método.
- **Pensada para una caja por base de datos.** Con varias cajas vendiendo a la vez, la numeración de facturas puede chocar.
- **El cierre de caja suma todas las ventas del cajero**, también las pagadas con tarjeta.
- **No impide vender sin existencias**, así que el inventario puede quedar en negativo.
- Descuentos, ofertas aplicadas a la venta, reportes y las opciones del menú en gris están pendientes.

### Próximos pasos

- [ ] Cifrar las contraseñas con hash y sal
- [ ] Numeración de facturas segura con varias cajas
- [ ] Control de existencias al vender
- [ ] Comprobantes fiscales (NCF y e-CF)
- [ ] Reportes de ventas e instalador para usuarios finales

## Licencia

**Software propietario con licencia comercial.** El código está a la vista para evaluarlo y como portafolio; **no es código abierto**. Usarlo en un negocio, redistribuirlo o venderlo requiere una licencia de pago. Lea [LICENSE.md](LICENSE.md) y los [avisos de terceros](THIRD-PARTY-NOTICES.md).

¿Interés en una licencia? Escriba a través del perfil de GitHub [@raxcode1](https://github.com/raxcode1).

## Autoría

Desarrollado por [@raxcode1](https://github.com/raxcode1) para **RaxLab.Tech**. Nació como proyecto académico de programación. El código conserva el nombre interno `PS07C3`.

[Cambios](CHANGELOG.md) · [Seguridad](SECURITY.md) · [Arquitectura](Docs/ARQUITECTURA.md)
