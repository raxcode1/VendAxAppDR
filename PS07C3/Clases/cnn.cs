using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PS07C3
{
    public class cnn
    {
        // La conexion se configura en App.config (en la instalacion: VendAxAppDR.exe.config).
        private const string ConexionPorDefecto = "Data Source=.\\SQLEXPRESS;Initial Catalog=DBPOSS;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        public static string db = ConfigurationManager.ConnectionStrings["VendAxAppDR"]?.ConnectionString ?? ConexionPorDefecto;
        public static string rutaImagen = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Imagen", "sin-imagen.png");
        public static string miSucursal;
        public static string miUsuario;
        public static string miIdUsuario;
        public static string miIdCaja;
        public static string miNombre;
        public static string miCaja;
        public static string miCteContado;
        public static string miRnc;
        public static string miRNCnombre;
        public static string miDireccion;
        public static string miTelefono;
        public static string miCorreo;

    }
}
