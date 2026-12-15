using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PS07C3
{
    // Entidades de datos 
    public class ArticuloModel
    {
        public string IdProducto { get; set; }
        public string Descripcion { get; set; }
        public double Costo { get; set; }
        public double PrecioA { get; set; }
        public double PrecioB { get; set; }
        public double PrecioC { get; set; }
        public double PrecioD { get; set; }
        public double PrecioE { get; set; }
        public string CategoriaNombre { get; set; }
        public double Stock { get; set; }
        public string Categoria { get; set; }
        public string SubCategoria { get; set; }
        public string SubCategoriaEsp { get; set; }
        public string SubCategoriaNombre { get; set; }
        public string SubCategoriaEspNombre { get; set; }




        public string Suplidor { get; set; }
        public string NombreEmpresa { get; set; }
        public string BarCode { get; set; }
        public double Reorden { get; set; }
        public double Impuesto { get; set; }
        public byte[] Foto { get; set; }
        public double PrecioPorUnidad { get; set; }
        public string Estatus { get; set; } = "1";
    }

    public class SucursalStockModel
    {
        public string IdProducto { get; set; }
        public string IdSucursal { get; set; }
        public string NombreDeSucursal { get; set; }
        public double Stock { get; set; }
    }

    public class OfertaModel
    {
        public double OfertaCantPorCompra { get; set; }
        public double CantidadOfertada { get; set; }
        public string FechaDesde { get; set; }
        public string FechaFin { get; set; }
        public double PrecioOferta { get; set; }
        public double Descuento { get; set; }
    }

    // Repositorio encargado de la base de datos
    public class ArticuloRepositorio
    {
        private readonly string _connectionString;

        public ArticuloRepositorio(string connectionString)
        {
            _connectionString = connectionString;
        }


        // ----------------------------------------------------------
        public List<ArticuloModel> BuscarTodos(string buscar)
        {
            var lista = new List<ArticuloModel>();
            string query = @"SELECT A.IDPRODUCTO, A.PRODUCTONOMBRE, A.COSTO, A.PRECIOA, A.PRECIOB, A.PRECIOC, 
                                    A.PRECIOD, A.PRECIOE, B.CategoriaNombre, A.Stock 
                               FROM PRODUCTOS A 
                          LEFT JOIN Categorias B ON A.CategoriaID = B.categoriaID 
                              WHERE A.ESTATUS = 1 
                                AND A.PRODUCTONOMBRE LIKE '%' + @A1 + '%' 
                           ORDER BY A.PRODUCTONOMBRE ASC";

            using (SqlConnection cxn = new SqlConnection(_connectionString))
            {
                cxn.Open();  // abre la base de datos
                using (SqlCommand cmd = new SqlCommand(query, cxn)) // enviamos el script al motor del SQL
                {
                    cmd.Parameters.AddWithValue("@A1", buscar);
                    using (SqlDataReader rdr = cmd.ExecuteReader())  // ejecuta el script de SQL
                    {
                        while (rdr.Read())  // procede a leer el contenedor rdr
                        {
                            lista.Add(new ArticuloModel  // agrega la  data al modelo
                            {
                                // asigna la data obtenida de los registros a las columnas del modelo
                                IdProducto = rdr["IDPRODUCTO"].ToString(),
                                Descripcion = rdr["PRODUCTONOMBRE"].ToString(),
                                Costo = Convert.ToDouble(rdr["COSTO"]),
                                PrecioA = Convert.ToDouble(rdr["PRECIOA"]),
                                PrecioB = Convert.ToDouble(rdr["PRECIOB"]),
                                PrecioC = Convert.ToDouble(rdr["PRECIOC"]),
                                PrecioD = Convert.ToDouble(rdr["PRECIOD"]),
                                PrecioE = Convert.ToDouble(rdr["PRECIOE"]),
                                CategoriaNombre = rdr["CategoriaNombre"].ToString(),
                                Stock = Convert.ToDouble(rdr["Stock"]),
                            });
                        }
                    }
                }
            }
            return lista; // retorna la data al formulario
        }

        public List<SucursalStockModel> ObtenerExistencias(string articuloId)
        {
            var lista = new List<SucursalStockModel>();  // crea una variable segun el modelo SucursalStock
            string query = @"SELECT B.IDSUCURSAL, B.NOMBREDESUCURSAL, A.CANTIDAD 
                               FROM StockSucursal A 
                          LEFT JOIN SUCURSALES B ON B.IDSUCURSAL = A.SUCURSALID 
                              WHERE A.PRODUCTOID = @A1";

            using (SqlConnection cxn = new SqlConnection(_connectionString))
            {
                cxn.Open(); // abre la conexion
                using (SqlCommand cmd = new SqlCommand(query, cxn)) // envia el script a motor de la BD
                {
                    cmd.Parameters.AddWithValue("@A1", articuloId); // declara la variable y se le asgina un valor
                    using (SqlDataReader rcd = cmd.ExecuteReader())  // ejecuta el el script
                    {
                        while (rcd.Read()) // recorre el contenedor con la data obtenida
                        {
                            // llena la variable lista (SucursalStock) con la data obtenida
                            lista.Add(new SucursalStockModel
                            {
                                IdSucursal = rcd["IDSUCURSAL"].ToString(),
                                NombreDeSucursal = rcd["NOMBREDESUCURSAL"].ToString(),
                                Stock = Convert.ToDouble(rcd["CANTIDAD"])
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public List<OfertaModel> ObtenerOfertas(string articuloId)
        {
            var lista = new List<OfertaModel>();
            string query = @"SELECT * FROM ARTICULOS_OFERTAS WHERE IDPRODUCTO = @A1";

            using (SqlConnection cxn = new SqlConnection(_connectionString))
            {
                cxn.Open();
                using (SqlCommand cmd = new SqlCommand(query, cxn))
                {
                    cmd.Parameters.AddWithValue("@A1", articuloId);
                    using (SqlDataReader rcd = cmd.ExecuteReader())
                    {
                        while (rcd.Read())
                        {
                            lista.Add(new OfertaModel
                            {
                                OfertaCantPorCompra = Convert.ToDouble(rcd["OfertaCantPorCompra"]),
                                CantidadOfertada = Convert.ToDouble(rcd["CantidadOfertada"]),
                                FechaDesde = rcd["FechaDesde"].ToString(),
                                FechaFin = rcd["FechaFin"].ToString(),
                                PrecioOferta = Convert.ToDouble(rcd["PrecioOferta"]),
                                Descuento = Convert.ToDouble(rcd["Descuento"])
                            });
                        }
                    }
                }
            }
            return lista;
        }


        public ArticuloModel ObtenerUnArticulo(string idArticulo)
        {
            string query = @"SELECT A.IDPRODUCTO, A.PRODUCTONOMBRE, A.COSTO, A.PRECIOA, A.PRECIOB, 
                                    A.PRECIOC, A.PRECIOD, A.PRECIOE, A.IMPUESTO, A.STOCK, A.BARCODE, 
                                    A.FOTO, A.REORDEN, A.SUPLIDORID, B.NOMBREEMPRESA,
                                    A.CategoriaID,
                                    C.CategoriaNombre,
                                    A.SUBCATEGORIA,
                                    A.SUBCATEGORIA_ESP,
                                    D.NOMBRE AS SUBCATEGORIA_NOMBRE,
                                    E.NOMBRE AS SUBCATEGORIA_NOMBRE_ESP
                                    
                               FROM PRODUCTOS A 
                          LEFT JOIN PROVEEDORES    B ON A.SUPLIDORID = B.IDPROVEEDOR

                          LEFT JOIN CATEGORIAS     C ON A.CategoriaID = C.CategoriaID
                          -- En CATEGORIAS_SUB la categoria se llama IDCATEGORIA y es texto ('01');
                          -- en PRODUCTOS es numerica (1). TRY_CONVERT las compara como numero.
                          LEFT JOIN CATEGORIAS_SUB D ON TRY_CONVERT(int, D.IDCATEGORIA)  = A.CategoriaID
                                                   AND TRY_CONVERT(int, D.SUBCATEGORIA) = A.SUBCATEGORIA

                          LEFT JOIN CATEGORIAS_SUB_ESPECIFICA E
                                                    ON TRY_CONVERT(int, E.IDCATEGORIA)  = A.CategoriaID
                                                   AND TRY_CONVERT(int, E.SUBCATEGORIA) = A.SUBCATEGORIA
                                                   AND TRY_CONVERT(int, E.ESPECIFICA)   = A.SUBCATEGORIA_ESP
                              WHERE A.IDPRODUCTO = @A1 
                                AND A.ESTATUS = 1";

            using (SqlConnection cxn = new SqlConnection(_connectionString))
            {
                cxn.Open();
                using (SqlCommand cmd = new SqlCommand(query, cxn))
                {
                    cmd.Parameters.AddWithValue("@A1", idArticulo);
                    using (SqlDataReader rcd = cmd.ExecuteReader())
                    {
                        if (rcd.Read())
                        {
                            return new ArticuloModel
                            {
                                IdProducto = rcd["IDPRODUCTO"].ToString(),
                                Descripcion = rcd["PRODUCTONOMBRE"].ToString(),
                                Suplidor = rcd["SUPLIDORID"].ToString(),
                                NombreEmpresa = rcd["NOMBREEMPRESA"].ToString(),
                                Costo = Convert.ToDouble(rcd["COSTO"]),
                                Impuesto = Convert.ToDouble(rcd["IMPUESTO"]),
                                BarCode = rcd["BARCODE"].ToString(),
                                Reorden = Convert.ToInt32(rcd["REORDEN"]),
                                PrecioA = Convert.ToDouble(rcd["PRECIOA"]),
                                PrecioB = Convert.ToDouble(rcd["PRECIOB"]),
                                PrecioC = Convert.ToDouble(rcd["PRECIOC"]),
                                PrecioD = Convert.ToDouble(rcd["PRECIOD"]),
                                PrecioE = Convert.ToDouble(rcd["PRECIOE"]),
                                Stock = Convert.ToDouble(rcd["STOCK"]), 

                                Categoria = rcd["CategoriaID"].ToString(),

                                SubCategoria = rcd["SUBCATEGORIA"].ToString(),
                                SubCategoriaEsp = rcd["SUBCATEGORIA_ESP"].ToString(),
                                CategoriaNombre = rcd["CategoriaNombre"].ToString(),
                                SubCategoriaNombre = rcd["SUBCATEGORIA_NOMBRE"].ToString(),
                                SubCategoriaEspNombre = rcd["SUBCATEGORIA_NOMBRE_ESP"].ToString(),

                                Foto = rcd["FOTO"] == DBNull.Value ? null : (byte[])rcd["FOTO"]

                            };
                        }
                    }
                }
            }
            return null;
        }



        // =======================================
        // NUEVO
        // ---------------------------------------
        public List<SucursalStockModel> ConsultaInventario(string articuloId)
        {
            var lista = new List<SucursalStockModel>();
            string query = @"SELECT B.IDSUCURSAL, B.NOMBREDESUCURSAL, A.CANTIDAD 
                        FROM StockSucursal A 
                        LEFT JOIN SUCURSALES B ON B.IDSUCURSAL = A.SUCURSALID 
                        WHERE A.PRODUCTOID = @A1";

            using (SqlConnection cxn = new SqlConnection(_connectionString))
            {
                cxn.Open();
                using (SqlCommand cmd = new SqlCommand(query, cxn))
                {
                    cmd.Parameters.AddWithValue("@A1", articuloId);
                    using (SqlDataReader rcd = cmd.ExecuteReader())
                    {
                        while (rcd.Read())
                        {
                            lista.Add(new SucursalStockModel
                            {
                                IdSucursal = rcd["IDSUCURSAL"].ToString(),
                                NombreDeSucursal = rcd["NOMBREDESUCURSAL"].ToString(),
                                Stock = Convert.ToDouble(rcd["CANTIDAD"])
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public List<OfertaModel> ConsultaOferta(string articuloId)
        {
            var lista = new List<OfertaModel>();
            string query = "SELECT * FROM ARTICULOS_OFERTAS WHERE IDPRODUCTO = @A1";

            using (SqlConnection cxn = new SqlConnection(_connectionString))
            {
                cxn.Open();
                using (SqlCommand cmd = new SqlCommand(query, cxn))
                {
                    cmd.Parameters.AddWithValue("@A1", articuloId);
                    using (SqlDataReader rcd = cmd.ExecuteReader())
                    {
                        while (rcd.Read())
                        {
                            lista.Add(new OfertaModel
                            {
                                OfertaCantPorCompra = ToDoubleSeguro(rcd["OfertaCantPorCompra"]),
                                CantidadOfertada = ToDoubleSeguro(rcd["CantidadOfertada"]),
                                FechaDesde = rcd["FechaDesde"].ToString(),
                                FechaFin = rcd["FechaFin"].ToString(),
                                PrecioOferta = ToDoubleSeguro(rcd["PrecioOferta"]),
                                Descuento = ToDoubleSeguro(rcd["Descuento"])
                            });
                        }
                    }
                }
            }
            return lista;
        }

        private double ToDoubleSeguro(object value)
        {
            if (value == null || value == DBNull.Value) return 0;
            return double.TryParse(value.ToString(), out double result) ? result : 0;
        }




        // ----------------------------------------------------------
        // Convierte el texto de un codigo (categoria, subcategoria, suplidor) al valor
        // que espera la columna numerica: el entero, o NULL si viene vacio o no es numero.
        private static object EnteroONull(string valor)
        {
            int numero;
            if (int.TryParse((valor ?? string.Empty).Trim(), out numero))
                return numero;
            return DBNull.Value;
        }

        public void Insertar(ArticuloModel articulo)
        {
            string query = @"INSERT INTO PRODUCTOS (
                                         IDPRODUCTO, PRODUCTONOMBRE, COSTO, PRECIOA, PRECIOB, PRECIOC, PRECIOD, PRECIOE, BARCODE, 
                                         REORDEN, ESTATUS, FOTO, STOCK, IMPUESTO, PrecioPorUnidad, SUPLIDORID,
                                         CategoriaID, SUBCATEGORIA, SUBCATEGORIA_ESP) 
                         VALUES (@A1, @A2, @A3, @A4, @A5, @A6, @A7, @A8, @A9, @A10, @A11, @A12, @A13, @A14, @A15, @A16,
                                 @A17, @A18, @A19)";

            using (SqlConnection cxn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, cxn))
                {
                    cmd.Parameters.AddWithValue("@A1", articulo.IdProducto);
                    cmd.Parameters.AddWithValue("@A2", articulo.Descripcion);
                    cmd.Parameters.AddWithValue("@A3", articulo.Costo);
                    cmd.Parameters.AddWithValue("@A4", articulo.PrecioA);
                    cmd.Parameters.AddWithValue("@A5", articulo.PrecioB);
                    cmd.Parameters.AddWithValue("@A6", articulo.PrecioC);
                    cmd.Parameters.AddWithValue("@A7", articulo.PrecioD);
                    cmd.Parameters.AddWithValue("@A8", articulo.PrecioE);
                    cmd.Parameters.AddWithValue("@A9", articulo.BarCode);
                    cmd.Parameters.AddWithValue("@A10", articulo.Reorden);
                    cmd.Parameters.AddWithValue("@A11", articulo.Estatus);
                    cmd.Parameters.Add("@A12", SqlDbType.VarBinary, -1).Value = (object)articulo.Foto ?? DBNull.Value;
                    cmd.Parameters.AddWithValue("@A13", articulo.Stock);
                    cmd.Parameters.AddWithValue("@A14", articulo.Impuesto);
                    cmd.Parameters.AddWithValue("@A15", articulo.PrecioPorUnidad);
                    cmd.Parameters.AddWithValue("@A16", EnteroONull(articulo.Suplidor));
                    cmd.Parameters.AddWithValue("@A17", EnteroONull(articulo.Categoria));
                    cmd.Parameters.AddWithValue("@A18", EnteroONull(articulo.SubCategoria));
                    cmd.Parameters.AddWithValue("@A19", EnteroONull(articulo.SubCategoriaEsp));

                    cxn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Actualizar(ArticuloModel articulo)
        {
            string query = @"UPDATE PRODUCTOS SET 
                        PRODUCTONOMBRE = @A2, 
                        COSTO = @A3, 
                        PRECIOA = @A4, 
                        PRECIOB = @A5, 
                        PRECIOC = @A6, 
                        PRECIOD = @A7, 
                        PRECIOE = @A8, 
                        REORDEN = @A9, 
                        BARCODE = @A10, 
                        IMPUESTO = @A11, 
                        FOTO = @A12, 
                        STOCK = @A13, 
                        PrecioPorUnidad = @A15 
                     WHERE IDPRODUCTO = @A1";

            using (SqlConnection cxn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, cxn))
                {
                    cmd.Parameters.AddWithValue("@A1", articulo.IdProducto);
                    cmd.Parameters.AddWithValue("@A2", articulo.Descripcion);
                    cmd.Parameters.AddWithValue("@A3", articulo.Costo);
                    cmd.Parameters.AddWithValue("@A4", articulo.PrecioA);
                    cmd.Parameters.AddWithValue("@A5", articulo.PrecioB);
                    cmd.Parameters.AddWithValue("@A6", articulo.PrecioC);
                    cmd.Parameters.AddWithValue("@A7", articulo.PrecioD);
                    cmd.Parameters.AddWithValue("@A8", articulo.PrecioE);
                    cmd.Parameters.AddWithValue("@A9", articulo.Reorden);
                    cmd.Parameters.AddWithValue("@A10", articulo.BarCode);
                    cmd.Parameters.AddWithValue("@A11", articulo.Impuesto);
                    cmd.Parameters.AddWithValue("@A13", articulo.Stock);
                    cmd.Parameters.AddWithValue("@A15", articulo.PrecioPorUnidad);

                    SqlParameter imagen = new SqlParameter("@A12", SqlDbType.VarBinary, -1);
                    if (articulo.Foto != null && articulo.Foto.Length > 0)
                    {
                        imagen.Value = articulo.Foto;
                    }
                    else
                    {
                        imagen.Value = DBNull.Value;
                    }
                    cmd.Parameters.Add(imagen);

                    cxn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Borrar(string idProducto)
        {
            string query = @"UPDATE PRODUCTOS SET ESTATUS = 0 WHERE IDPRODUCTO = @A1";

            using (SqlConnection cxn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, cxn))
                {
                    cmd.Parameters.AddWithValue("@A1", idProducto);

                    cxn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }


        public void BorrarStock(string _articulo)
        {
            string query = @"DELETE FROM StockSucursal WHERE PRODUCTOID = @A1";

            using (SqlConnection cxn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, cxn))
                {
                    cmd.Parameters.AddWithValue("@A1", _articulo);
                    cxn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Reemplaza el inventario por sucursal del articulo.
        // Borrado e insercion van en una transaccion: si algo falla, no se pierde el stock anterior.
        public void GuardarStock(string idProducto, List<SucursalStockModel> listaStock)
        {
            if (string.IsNullOrWhiteSpace(idProducto)) return;

            string borrar = @"DELETE FROM StockSucursal WHERE PRODUCTOID = @A1";
            string insertar = @"INSERT INTO StockSucursal (PRODUCTOID, SUCURSALID, CANTIDAD) 
                                VALUES (@A1, @A2, @A3)";

            using (SqlConnection cxn = new SqlConnection(_connectionString))
            {
                cxn.Open();
                using (SqlTransaction trx = cxn.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand cmd = new SqlCommand(borrar, cxn, trx))
                        {
                            cmd.Parameters.AddWithValue("@A1", idProducto);
                            cmd.ExecuteNonQuery();
                        }

                        foreach (var stock in listaStock ?? new List<SucursalStockModel>())
                        {
                            using (SqlCommand cmd = new SqlCommand(insertar, cxn, trx))
                            {
                                cmd.Parameters.AddWithValue("@A1", idProducto);
                                cmd.Parameters.AddWithValue("@A2", stock.IdSucursal);
                                cmd.Parameters.AddWithValue("@A3", stock.Stock);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        trx.Commit();
                    }
                    catch
                    {
                        trx.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
