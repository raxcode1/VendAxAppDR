using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PS07C3;

namespace PS07C3
{
    public class CategoriasController
    {
        private readonly string _connectionString = cnn.db;

        #region Metodos para Categorías

        public List<CategoriaModel> ObtenerCategorias(string _categoria)
        {
            var lista = new List<CategoriaModel>(); // crea un objecto lista 
            string query = @"SELECT CategoriaID, CategoriaNombre, Descripcion, Activo 
                               FROM Categorias 
                              WHERE CategoriaID = @A1 AND Activo = @A2";
            using (var connection = new SqlConnection(_connectionString))  // le otorga la conexion a bd
            using (var command = new SqlCommand(query, connection)) // envia el script al motor de la bd
            {
                command.Parameters.AddWithValue("@A1", _categoria); // asigna el valor al parametro
                command.Parameters.AddWithValue("@A2", "1");

                connection.Open(); // abre la conexion a la base de datos
                using (var reader = command.ExecuteReader()) // ejecuta el script
                {
                    if (reader.Read()) // verifica que trajo data
                    {
                        lista.Add(new CategoriaModel // carga la data obtenida al modelo
                        {
                            // asigna a cada columna del modelo la data de la tabla (contenedor reader)
                            CategoriaID = Convert.ToInt32(reader["CategoriaID"]),
                            CategoriaNombre = reader["CategoriaNombre"].ToString(),
                            Descripcion = reader["Descripcion"].ToString(),
                            Activo = Convert.ToInt32(reader["Activo"])
                        });
                    }
                }
            }
            return lista; // devuelve la data a la vista
        }

        // Insertar una nueva categoria
        public bool InsertarCategoria(CategoriaModel categoria)
        {
            string query = @"INSERT INTO Categorias (CategoriaID, CategoriaNombre, Descripcion, Activo) 
                             VALUES (@CategoriaID, @CategoriaNombre, @Descripcion, @Activo)";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@CategoriaID", categoria.CategoriaID);
                command.Parameters.AddWithValue("@CategoriaNombre", categoria.CategoriaNombre);
                command.Parameters.AddWithValue("@Descripcion", (object)categoria.Descripcion ?? DBNull.Value);
                command.Parameters.AddWithValue("@Activo", 1);
                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }

        public bool ActualizaCategoria(CategoriaModel categoria)
        {
            string query = @"UPDATE Categorias 
                                SET CategoriaNombre = @CategoriaNombre,
                                    Descripcion = @Descripcion, 
                                    Activo = @Activo 
                              WHERE CategoriaID = @CategoriaID";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@CategoriaID", categoria.CategoriaID);
                command.Parameters.AddWithValue("@CategoriaNombre", categoria.CategoriaNombre);
                command.Parameters.AddWithValue("@Descripcion", (object)categoria.Descripcion ?? DBNull.Value);
                command.Parameters.AddWithValue("@Activo", 1);
                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }

        public bool BorrarCategoria(CategoriaModel categoria)
        {
            string query = @"UPDATE Categorias  
                                SET Activo = @Activo  
                              WHERE CategoriaID = @CategoriaID";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@CategoriaID", categoria.CategoriaID);
                command.Parameters.AddWithValue("@Activo", 0); // se cambia el estatus a 0 para ocultar el registro

                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }
        #endregion



        #region Metodos para SubCategorías

        // Insertar una nueva subcategoria
        public bool InsertarSubCategoria(CategoriaSubModel subCategoria)
        {
            string query = @"INSERT INTO Categorias_Sub (IDCATEGORIA, SUBCATEGORIA, NOMBRE, ESTATUS) 
                             VALUES (@IDCATEGORIA, @SUBCATEGORIA, @NOMBRE, @ESTATUS)";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@IDCATEGORIA", (object)subCategoria.IDCATEGORIA ?? DBNull.Value);
                command.Parameters.AddWithValue("@SUBCATEGORIA", (object)subCategoria.SUBCATEGORIA ?? DBNull.Value);
                command.Parameters.AddWithValue("@NOMBRE", (object)subCategoria.NOMBRE ?? DBNull.Value);
                command.Parameters.AddWithValue("@ESTATUS", (object)subCategoria.ESTATUS ?? DBNull.Value);

                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }

        // busca todas las sub categorias de una categoria
        public List<CategoriaSubModel> Buscar_Las_SubCategorias(string idCategoria)
        {
            var lista = new List<CategoriaSubModel>();

            string query = @"SELECT IDCATEGORIA, SUBCATEGORIA, NOMBRE 
                               FROM Categorias_Sub 
                              WHERE TRY_CONVERT(int, IDCATEGORIA) = TRY_CONVERT(int, @IDCATEGORIA)";  // '03' = 3

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@IDCATEGORIA", idCategoria);
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new CategoriaSubModel
                        {
                            IDCATEGORIA = reader["IDCATEGORIA"].ToString(),
                            SUBCATEGORIA = reader["SUBCATEGORIA"].ToString(),
                            NOMBRE = reader["NOMBRE"].ToString(),
                        });
                    }
                }
            }
            return lista;
        }

        public bool GuardarCategoriaCompleta(CategoriaModel categoria, List<CategoriaSubModel> subCategorias, bool esEdicion)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // 1. Guardar o Actualizar Cabecera
                        string queryHeader = esEdicion
                            ? @"UPDATE Categorias SET CategoriaNombre = @Nombre, Descripcion = @Desc, Activo = 1 WHERE CategoriaID = @ID"
                            : @"INSERT INTO Categorias (CategoriaID, CategoriaNombre, Descripcion, Activo) VALUES (@ID, @Nombre, @Desc, 1)";

                        using (var cmdHeader = new SqlCommand(queryHeader, connection, transaction))
                        {
                            cmdHeader.Parameters.AddWithValue("@ID", categoria.CategoriaID);
                            cmdHeader.Parameters.AddWithValue("@Nombre", categoria.CategoriaNombre);
                            cmdHeader.Parameters.AddWithValue("@Desc", (object)categoria.Descripcion ?? DBNull.Value);
                            cmdHeader.ExecuteNonQuery();
                        }

                        // 2. Limpiar Subcategorías anteriores
                        string queryDelete = "DELETE FROM Categorias_Sub WHERE TRY_CONVERT(int, IDCATEGORIA) = TRY_CONVERT(int, @ID)";
                        using (var cmdDelete = new SqlCommand(queryDelete, connection, transaction))
                        {
                            cmdDelete.Parameters.AddWithValue("@ID", categoria.CategoriaID.ToString());
                            cmdDelete.ExecuteNonQuery();
                        }

                        // 3. Insertar Subcategorías desde el detalle
                        string queryDetail = @"INSERT INTO Categorias_Sub (IDCATEGORIA, SUBCATEGORIA, NOMBRE, ESTATUS) 
                                       VALUES (@IDCATEGORIA, @SUBCATEGORIA, @NOMBRE, 1)";

                        foreach (var sub in subCategorias)
                        {
                            using (var cmdDetail = new SqlCommand(queryDetail, connection, transaction))
                            {
                                cmdDetail.Parameters.AddWithValue("@IDCATEGORIA", categoria.CategoriaID.ToString("00"));
                                cmdDetail.Parameters.AddWithValue("@SUBCATEGORIA", sub.SUBCATEGORIA);
                                cmdDetail.Parameters.AddWithValue("@NOMBRE", sub.NOMBRE);
                                cmdDetail.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
        #endregion
    }
}