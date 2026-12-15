using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PS07C3
{
    public class Buscar
    {
        public static string BuscaUltimoNumero(string _nmID)
        {
            using (SqlConnection cnx = new SqlConnection(cnn.db))
            {
                cnx.Open(); // abre la base de datos
                string _Query = "SELECT CONTADOR + 1 AS ULTIMO FROM SECUENCIAS WHERE ID = @A1";

                using (SqlCommand cmd = new SqlCommand(_Query, cnx))  // envia el script al servidor
                {
                    cmd.Parameters.AddWithValue("@A1", _nmID);
                    using (SqlDataReader rdr = cmd.ExecuteReader())  // ejecuta el query en el servidor
                    {
                        if (rdr.Read()) // pregunta si el contenedor trajo informacion
                        {
                            return rdr["ULTIMO"].ToString();
                        }
                    }
                }
            }

            return null;
        }

        public static void BorrarSubcategoria(string _categoria)
        {
            string _query = @"DELETE FROM Categorias_Sub  WHERE TRY_CONVERT(int, IDCATEGORIA) = TRY_CONVERT(int, @IDCATEGORIA)";

            using (SqlConnection cnx = new SqlConnection(cnn.db))
            {
                using (SqlCommand cmd = new SqlCommand(_query, cnx))
                {
                    cnx.Open();
                    cmd.Parameters.AddWithValue("@IDCATEGORIA", _categoria);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static string BuscarSubCategoria(string idCategoria, string subCategoria, out bool found)
        {
            found = false;
            string nombreSubCategoria = string.Empty;
            string query = @"SELECT NOMBRE 
                       FROM Categorias_Sub 
                      WHERE TRY_CONVERT(int, IDCATEGORIA)  = TRY_CONVERT(int, @IDCATEGORIA)
                        AND TRY_CONVERT(int, SUBCATEGORIA) = TRY_CONVERT(int, @SUBCATEGORIA)";

            using (SqlConnection cnx = new SqlConnection(cnn.db))
            using (SqlCommand cmd = new SqlCommand(query, cnx))
            {
                cmd.Parameters.AddWithValue("@IDCATEGORIA", idCategoria);
                cmd.Parameters.AddWithValue("@SUBCATEGORIA", subCategoria);

                cnx.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        found = true;
                        nombreSubCategoria = rdr["NOMBRE"].ToString();
                    }
                }
            }

            return nombreSubCategoria;
        }

        public static string Suplidor(string _suplidor)
        {
            string _query = "SELECT NombreEmpresa FROM PROVEEDORES WHERE IDproveedor = @A1";

            using (SqlConnection cnx = new SqlConnection(cnn.db))
            {
                using (SqlCommand cmd = new SqlCommand(_query, cnx))
                {
                    cnx.Open();
                    cmd.Parameters.AddWithValue("@A1", _suplidor);
                    using (SqlDataReader rs = cmd.ExecuteReader())
                    {
                        if (rs.Read())
                        {
                            return rs["NombreEmpresa"].ToString();
                        }
                    }
                }
            }

            return null;
        }

        public static string Categorias(string _categoria)
        {
            string _query = "SELECT CategoriaNombre FROM CATEGORIAS WHERE CategoriaID = TRY_CONVERT(int, @A1)";

            using (SqlConnection cnx = new SqlConnection(cnn.db))
            {
                using (SqlCommand cmd = new SqlCommand(_query, cnx))
                {
                    cnx.Open();
                    cmd.Parameters.AddWithValue("@A1", _categoria);
                    using (SqlDataReader rs = cmd.ExecuteReader())
                    {
                        if (rs.Read())
                        {
                            return rs["CategoriaNombre"].ToString();
                        }
                    }
                }
            }

            return null;
        }

        public static string SubCategorias(string _categoria, string _subcategoria)
        {
            string _query = @"SELECT NOMBRE
                                FROM CATEGORIAS_SUB
                               WHERE TRY_CONVERT(int, IDCATEGORIA)  = TRY_CONVERT(int, @A1)
                                 AND TRY_CONVERT(int, SUBCATEGORIA) = TRY_CONVERT(int, @A2)";

            using (SqlConnection cnx = new SqlConnection(cnn.db))
            using (SqlCommand cmd = new SqlCommand(_query, cnx))
            {
                cmd.Parameters.AddWithValue("@A1", _categoria);
                cmd.Parameters.AddWithValue("@A2", _subcategoria);
                cnx.Open();

                using (SqlDataReader rs = cmd.ExecuteReader())
                {
                    if (rs.Read())
                    {
                        return rs["NOMBRE"].ToString();
                    }
                }
            }

            return null;
        }

        public static string Sucursales(string _sucursal, out bool found)
        {
            found = false;
            string _query = @"SELECT NombreDeSucursal
                                FROM Sucursales
                               WHERE IDSucursal = @A1";

            using (SqlConnection cnx = new SqlConnection(cnn.db))
            using (SqlCommand cmd = new SqlCommand(_query, cnx))
            {
                cmd.Parameters.AddWithValue("@A1", _sucursal);
                cnx.Open();

                using (SqlDataReader rs = cmd.ExecuteReader())
                {
                    if (rs.Read())
                    {
                        found = true;
                        return rs["NombreDeSucursal"].ToString();
                    }
                }
            }

            return null;
        }

        public static string SubCategorias_Especifica(string _categoria, string _subcategoria, string _especifica)
        {
            string _query = @"SELECT NOMBRE
                                FROM CATEGORIAS_SUB_ESPECIFICA
                               WHERE TRY_CONVERT(int, IDCATEGORIA)  = TRY_CONVERT(int, @A1)
                                 AND TRY_CONVERT(int, SUBCATEGORIA) = TRY_CONVERT(int, @A2)
                                 AND TRY_CONVERT(int, ESPECIFICA)   = TRY_CONVERT(int, @A3)";

            using (SqlConnection cnx = new SqlConnection(cnn.db))
            using (SqlCommand cmd = new SqlCommand(_query, cnx))
            {
                cmd.Parameters.AddWithValue("@A1", _categoria);
                cmd.Parameters.AddWithValue("@A2", _subcategoria);
                cmd.Parameters.AddWithValue("@A3", _especifica);
                cnx.Open();

                using (SqlDataReader rs = cmd.ExecuteReader())
                {
                    if (rs.Read())
                    {
                        return rs["NOMBRE"].ToString();
                    }
                }
            }

            return null;
        }

        public static void ActualizaArticuloInventario(string _id, string _secuencia)
        {
            const string query = "UPDATE SECUENCIAS SET CONTADOR = @A2 WHERE ID = @A1";

            using (SqlConnection cnx = new SqlConnection(cnn.db))
            using (SqlCommand cmd = new SqlCommand(query, cnx))
            {
                cmd.Parameters.AddWithValue("@A1", _id);
                cmd.Parameters.AddWithValue("@A2", _secuencia);
                cnx.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void ActualizaSecuenciaInventario(string _id, string _secuencia)
        {
            ActualizaArticuloInventario(_id, _secuencia);
        }

    
        public static string Ciudades(string _ciudad)
        {
            string _query = @"SELECT CiudadNombre FROM CIUDADES WHERE IDCIUDAD = TRY_CONVERT(int, @A1)";

            using (SqlConnection cnx = new SqlConnection(cnn.db))
            using (SqlCommand cmd = new SqlCommand(_query, cnx))
            {
                cnx.Open();
                cmd.Parameters.AddWithValue("@A1", _ciudad);
                using (SqlDataReader rs = cmd.ExecuteReader())
                {
                    if (rs.Read())
                    {
                        return rs["CiudadNombre"].ToString();
                    }
                }
            }

            return null;
        }

        public static string TipoCliente(string _tipo)
        {
            string _query = @"SELECT TipoNombre FROM TIPOCLIENTES WHERE IDTIPO = @A1";

            using (SqlConnection cnx = new SqlConnection(cnn.db))
            using (SqlCommand cmd = new SqlCommand(_query, cnx))
            {
                cnx.Open();
                cmd.Parameters.AddWithValue("@A1", _tipo);
                using (SqlDataReader rs = cmd.ExecuteReader())
                {
                    if (rs.Read())
                    {
                        return rs["TipoNombre"].ToString();
                    }
                }
            }

            return null;
        }

        // ------------------------------------------------------
        // Usados por frmCajas / frmCajasMvto
        // ------------------------------------------------------
        public static string Cajas(string _sucursal, string _caja)
        {
            // devuelve el nombre de la caja solo si esta activa
            string _query = @"SELECT NOMBRE FROM CAJAS
                               WHERE IDSUCURSAL = @A1 AND IDCAJA = @A2 AND ACTIVA = 1";

            if (string.IsNullOrWhiteSpace(_sucursal) || string.IsNullOrWhiteSpace(_caja)) return null;

            using (SqlConnection cnx = new SqlConnection(cnn.db))
            using (SqlCommand cmd = new SqlCommand(_query, cnx))
            {
                cmd.Parameters.AddWithValue("@A1", _sucursal);
                cmd.Parameters.AddWithValue("@A2", _caja);
                cnx.Open();
                object r = cmd.ExecuteScalar();
                return r == null || r == DBNull.Value ? null : r.ToString();
            }
        }

        public static string Cajero(string _cajero)
        {
            string _query = @"SELECT NOMBRE FROM Usuario
                               WHERE RecordID = TRY_CONVERT(int, @A1) AND ACTIVO = 1";

            if (string.IsNullOrWhiteSpace(_cajero)) return null;

            using (SqlConnection cnx = new SqlConnection(cnn.db))
            using (SqlCommand cmd = new SqlCommand(_query, cnx))
            {
                cmd.Parameters.AddWithValue("@A1", _cajero);
                cnx.Open();
                object r = cmd.ExecuteScalar();
                return r == null || r == DBNull.Value ? null : r.ToString();
            }
        }

        public static string TurnoDelCajero(string _cajero)
        {
            // turno asignado al usuario (Usuario.TURNO), para sugerirlo en la apertura
            string _query = @"SELECT TURNO FROM Usuario WHERE RecordID = TRY_CONVERT(int, @A1)";

            if (string.IsNullOrWhiteSpace(_cajero)) return null;

            using (SqlConnection cnx = new SqlConnection(cnn.db))
            using (SqlCommand cmd = new SqlCommand(_query, cnx))
            {
                cmd.Parameters.AddWithValue("@A1", _cajero);
                cnx.Open();
                object r = cmd.ExecuteScalar();
                return r == null || r == DBNull.Value ? null : r.ToString();
            }
        }

        public static string Turnos(string _turno)
        {
            string _query = @"SELECT NOMBRE FROM TURNOS
                               WHERE IDTURNO = TRY_CONVERT(int, @A1) AND ACTIVO = 1";

            if (string.IsNullOrWhiteSpace(_turno)) return null;

            using (SqlConnection cnx = new SqlConnection(cnn.db))
            using (SqlCommand cmd = new SqlCommand(_query, cnx))
            {
                cmd.Parameters.AddWithValue("@A1", _turno);
                cnx.Open();
                object r = cmd.ExecuteScalar();
                return r == null || r == DBNull.Value ? null : r.ToString();
            }
        }
    }
}