using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace PS07C3
{
    public class LoginController
    {
        private readonly string _connectionString;
        public LoginController(string connectionString)
        {
            _connectionString = connectionString;
        }

        public LoginModel GetUser(string usuario)
        {
            string query = @"SELECT RecordId, CLAVE, SUCURSAL, CAJA, NOMBRE
                 FROM USUARIO
                 WHERE ACTIVO = @A1 AND USERS = @A2";
            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                cn.Open();
                using (SqlCommand cmd = new SqlCommand(query, cn))
                {
                    cmd.Parameters.AddWithValue("@A1", "1");
                    cmd.Parameters.AddWithValue("@A2", usuario);
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (rd.Read())
                        {
                            return new LoginModel
                            {
                                Clave = rd["CLAVE"].ToString(),
                                Sucursal = rd["SUCURSAL"].ToString(),
                                Users = usuario,
                                IdUsers = rd["RecordId"].ToString(),
                                IdCaja = rd["CAJA"].ToString(),
                                Nombre = rd["NOMBRE"].ToString()
                            };
                        }
                    }
                }
            }
            return null;
        }
        public InfoCiaModel BuscarInfoCia()
        {
            string query = @"SELECT RNC, CIANOMBRE, DIRECCION, CORREO, TELEFONO, CLIENTECONTADO
FROM INFOCIA WHERE IDINFOCIA = @A1";

            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                cn.Open();
                using (SqlCommand cmd = new SqlCommand(query, cn))
                {
                    cmd.Parameters.AddWithValue("@A1", 1);
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (rd.Read())
                        {
                            return new InfoCiaModel
                            {
                                Rnc = rd["RNC"].ToString(),
                                Cianombre = rd["CIANOMBRE"].ToString(),
                                Direction = rd["DIRECCION"].ToString(),
                                Correo = rd["CORREO"].ToString(),
                                Telefono = rd["TELEFONO"].ToString(),
                                ClienteContado = rd["CLIENTECONTADO"].ToString()
                            };
                        }
                    }
                }
            }
            return null;
        }
    }
}
