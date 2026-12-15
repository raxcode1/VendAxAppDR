using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PS07C3
{
    public class Busco
    {
        public static string BuscaUltimoNumero(string _nmID)
        {
            using (SqlConnection cnx = new SqlConnection(cnn.db))
            {
                cnx.Open();
                string _Query = "SELECT CONTADOR + 1 AS ULTIMO FROM dbo.Secuencias WHERE ID = @ID";

                using (SqlCommand cmdBusca = new SqlCommand(_Query, cnx))
                {
                    cmdBusca.Parameters.AddWithValue("@ID", _nmID);
                    using (SqlDataReader rdr = cmdBusca.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            return rdr["ULTIMO"].ToString();
                        }
                    }
                }
            }

            return null;
        }

        // Added to fix CS0117: caller expects a method that returns the sub-category name and an out boolean indicating whether it was found.
        public static string BuscarSubCategoria(string categoria, string subcategoria, out bool found)
        {
            found = false;

            try
            {
                using (SqlConnection cnx = new SqlConnection(cnn.db))
                {
                    cnx.Open();

                    // Use the same table and column names used elsewhere in the project (Categorias_Sub)
                    // Compare trimmed and lower-cased values to avoid mismatches due to spaces or case.
                    string _Query = "SELECT NOMBRE FROM Categorias_Sub " +
                                    "WHERE LOWER(LTRIM(RTRIM(CAST(IDCATEGORIA AS VARCHAR(50))))) = @CATEGORIA " +
                                    "AND LOWER(LTRIM(RTRIM(SUBCATEGORIA))) = @SUBCATEGORIA";

                    using (SqlCommand cmdSub = new SqlCommand(_Query, cnx))
                    {
                        // Prepare safe comparison values
                        var catParam = (categoria ?? string.Empty).Trim().ToLower();
                        var subParam = (subcategoria ?? string.Empty).Trim().ToLower();

                        cmdSub.Parameters.AddWithValue("@CATEGORIA", catParam);
                        cmdSub.Parameters.AddWithValue("@SUBCATEGORIA", subParam);

                        using (SqlDataReader rdr = cmdSub.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                found = true;
                                return rdr[0].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Ignore exceptions here; caller will receive found = false and empty string.
            }

            return string.Empty;
        }

        // Usados por frmClientes (codigo compartido del grupo)
        public static string Ciudades(string _ciudad)
        {
            return Buscar.Ciudades(_ciudad);
        }

        public static string TipoCliente(string _tipo)
        {
            return Buscar.TipoCliente(_tipo);
        }

        public static string ClienteAlContado(string articulo)
        {
            using (SqlConnection cxn = new SqlConnection(cnn.db))
            {
                cxn.Open(); // abre la base de datos

                string query = @"SELECT * FROM INFOCIA WHERE IDINFOCIA = @A1";

                SqlCommand cmd = new SqlCommand(query, cxn);
                cmd.Parameters.AddWithValue("@A1", articulo);
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    cnn.miRnc = dr["RNC"].ToString();
                    cnn.miDireccion = dr["Direccion"].ToString();
                    cnn.miTelefono = dr["Telefono"].ToString();
                    cnn.miRNCnombre = dr["CIANombre"].ToString();
                    cnn.miCteContado = dr["ClienteContado"].ToString();
                    
                    return dr["ClienteContado"].ToString();
                }
            }

            return null;
        }

        /// <summary>La tasa se guarda como fraccion (0.18). Si llega como porcentaje (18), la convierte.</summary>
        public static double NormalizarTasa(double tasa)
        {
            return tasa >= 1 ? tasa / 100 : tasa;
        }

        public static double BuscarImpuesto(string _articulo)
        {
            string _script = @"
                        SELECT TOP 1 Impuesto
                            FROM PRODUCTOS
                        WHERE (IDProducto = @A1 OR BarCode = @A1)";

            using (SqlConnection cxn = new SqlConnection(cnn.db))
            {
                cxn.Open();
                SqlCommand cmd = new SqlCommand(_script, cxn);
                cmd.Parameters.AddWithValue("@A1", _articulo);
                SqlDataReader rcd = cmd.ExecuteReader();

                if (rcd.Read())
                {
                    return NormalizarTasa(Convert.ToDouble(rcd["Impuesto"])); // devuelve la tasa de impuesto a cobrar
                }    
            }
            return 0; // Si no encuentra el codigo devuelve tasa cero
        }
    }
}
