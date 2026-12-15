using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace PS07C3
{
    public class LoginModel
    {
        public string Clave { get; set; }
        public string Sucursal { get; set; }
        public string Users { get; set; }
        public string Nombre { get; set; }
        public string IdUsers { get; set; }
        public string IdCaja { get; set; }

    }

    public class InfoCiaModel
    {
        public string Rnc { get; set; }
        public string Cianombre { get; set; }
        public string Direction { get; set; }
        public string Correo { get; set; }
        public string Telefono { get; set; }
        public string ClienteContado { get; set; }
    }
}
