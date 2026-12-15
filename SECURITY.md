# Seguridad

VendAxAppDR está en desarrollo y todavía no debe usarse con datos reales.

## Informar de un problema

No publique los detalles en un *issue*. Use **Security → Report a vulnerability** en este repositorio. Si no aparece, escriba por el perfil de [@raxonlab](https://github.com/raxonlab) para acordar un medio privado.

Indique la versión o el *commit*, los pasos para reproducirlo y el efecto.

## Límites conocidos

- Las contraseñas se guardan y comparan en texto plano. Use claves exclusivas para este programa.
- Los permisos solo muestran u ocultan opciones del menú. Quien tenga acceso directo a la base puede leer y cambiar los datos.
- La conexión acepta el certificado del servidor sin validarlo (`TrustServerCertificate=True`). Con la base en otro equipo, instale un certificado válido y cámbielo a `False`.

## Al instalarlo

- Dé acceso a la base solo a las cuentas de Windows necesarias, con `Database/03_permisos.sql`.
- Haga copias de seguridad.
- No suba a Git copias de la base, certificados, claves ni datos de clientes.
