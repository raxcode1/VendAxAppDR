using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PS07C3
{
    public partial class frmPVTA : Form
    {
        public frmPVTA()
        {
            InitializeComponent();
            PropiedadesParaDgv();
            PropiedadesFlowLayOut();
            AplicarEstiloModerno();
        }

        private void BorrarLinea()
        {
            int CuantasLineasTengo = Convert.ToInt32(dgv.RowCount);

            if (CuantasLineasTengo == 1)
            {
                dgv.Rows.RemoveAt(dgv.RowCount - 1); // se utiliza cuando te queda una sola linea
            }
            else
            {
                dgv.Rows.Remove(dgv.CurrentRow);  // utilizada cuando tienes varias linea
            }
        }

        private void BuscarArticulo(string codigo)
        {
            using (SqlConnection cxn = new SqlConnection(cnn.db))
            {
                cxn.Open();
                string query = "SELECT TOP 1 IDProducto, ProductoNombre, PrecioE FROM Productos WHERE (IDProducto = @IDProducto OR BarCode = @IDProducto) AND Estatus = 1 ORDER BY CASE WHEN IDProducto = @IDProducto THEN 0 ELSE 1 END";

                using (SqlCommand cmd = new SqlCommand(query, cxn))
                {
                    cmd.Parameters.AddWithValue("@IDProducto", codigo);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            txtProducto.Text = dr["IDProducto"].ToString();   // si se leyo el codigo de barra, queda el interno
                            _Descripcion = dr["ProductoNombre"].ToString();
                            _Precio = dr["PrecioE"].ToString();

                            // Si el campo de cantidad está vacío o es inválido por defecto ponemos "1"
                            if (string.IsNullOrEmpty(txtCantidad.Text) || txtCantidad.Text == "0")
                            {
                                txtCantidad.Text = "1";
                            }

                            _impuesto = Busco.BuscarImpuesto(codigo);

                            // Inserta automáticamente la línea en el DataGridView
                            InsertaLinea();
                        }
                        else
                        {
                            MessageBox.Show("El artículo no existe o está inactivo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtProducto.Clear();
                            txtProducto.Focus();
                        }
                    }
                }
            }
        }

        private void dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (_autorizado == false)
                return;

            if (dgv.RowCount > 0)
            {
                _autorizado = false;

                txtProducto.Text = dgv.CurrentRow.Cells[4].Value.ToString();
                txtCantidad.Text = dgv.CurrentRow.Cells[1].Value.ToString();

                BorrarLinea();
                UpdateTotales();
            }
        }

        private void dgv_KeyDown(object sender, KeyEventArgs e)
        {
            if (_autorizado == false)
                return;

            if (e.KeyCode == Keys.Delete)
            {
                if (dgv.CurrentRow != null && dgv.RowCount > 0)
                {
                    _autorizado = false;

                    BorrarLinea();
                    UpdateTotales();
                }
            }
        }

        private void txtProducto_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.Avanza(e, txtCantidad, txtProducto);
        }

        private void txtProducto_Leave(object sender, EventArgs e)
        {
            if (txtProducto.Text.Trim() != string.Empty)
            {
                BuscarArticulo(txtProducto.Text); // metodo para buscar el articulo en la tabla
            }
        }

        

        private void txtProducto_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F4)
            {
                btnF4.PerformClick();
            }
        }

        private void txtCantidad_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.Avanza(e, txtProducto, txtCantidad);
        }

        private void txtCantidad_Leave(object sender, EventArgs e)
        {
            if (txtCantidad.Text.Trim() != string.Empty)
            {
                InsertaLinea();
            }
        }

        double _impuesto;
        string _CodigoArticulo = "";
        string _Descripcion = "";
        string _Precio = "";
        bool _autorizado;

        string _MetodoPago = "";
        string _NCFsecuencia = "";
        string _NCFtipo = "";

        double ft_Subtotal;
        double ft_Impuesto;
        double ft_Total;

        string _almacen;

        private Bitmap qrImagenGlobal;



        private void frmPVTA_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            this.Text = "VendAxAppDR - Punto de venta";

            _autorizado = false;
            _impuesto = 0;

            _MetodoPago = "";
            _NCFsecuencia = "";
            _NCFtipo = "";

            lblUsuario.Text = cnn.miUsuario;

            cnn.miCteContado = Busco.ClienteAlContado("1");
            _almacen = cnn.miSucursal;

            PrintDocument pd = new PrintDocument();

            CargarCategoria();
            CargarArticulosFavoritos();

            // Funciones todavia sin implementar
            foreach (Button b in new[] { btnF3, btnF4, btnF7, btnF9 })
            {
                b.Enabled = false;
                b.BackColor = Color.FromArgb(55, 60, 66);
            }
            btnPrint.Visible = false;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            this.WindowState = FormWindowState.Maximized;
            DistribuirPantalla();
            txtProducto.Focus();
        }

        // La venta queda a la izquierda y el catalogo ocupa el resto, con espacio para dos tarjetas o mas.
        private void DistribuirPantalla()
        {
            const int minimoCatalogo = 430, margen = 12;

            float factor = (this.ClientSize.Width - minimoCatalogo) / (float)flowLayoutPanel1.Left;
            if (factor < 1f)
            {
                this.AutoScaleMode = AutoScaleMode.None;
                Estilo.EscalarContenido(this, new SizeF(factor, 1f));
            }

            int x = flowLayoutPanel1.Left;
            int ancho = this.ClientSize.Width - x - margen;
            int anchoF5 = 90;

            btnF5.SetBounds(x + ancho - anchoF5, btnF5.Top, anchoF5, btnF5.Height);
            cboCategorias.Width = (ancho - anchoF5 - 2 * margen) / 2;
            label23.SetBounds(x, label23.Top, cboCategorias.Width, label23.Height);
            txtBuscarNombre.SetBounds(cboCategorias.Right + margen, txtBuscarNombre.Top, cboCategorias.Width, txtBuscarNombre.Height);
            label15.SetBounds(txtBuscarNombre.Left, label15.Top, cboCategorias.Width, label15.Height);
            flowLayoutPanel1.SetBounds(x, flowLayoutPanel1.Top, ancho, this.ClientSize.Height - flowLayoutPanel1.Top - margen);
            flowLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        }

        private void frmPVTA_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.F1: btnF1.PerformClick(); break;
                case Keys.F2: btnF2.PerformClick(); break;
                case Keys.F3: btnF3.PerformClick(); break;
                case Keys.F4: btnF4.PerformClick(); break;
                case Keys.F5: btnF5.PerformClick(); break;
                case Keys.F6: btnF6.PerformClick(); break;
                case Keys.F7: btnF7.PerformClick(); break;
                case Keys.F8: btnF8.PerformClick(); break;
                case Keys.F9: btnF9.PerformClick(); break;
                case Keys.F10: btnSalir.PerformClick(); break;

                case Keys.Escape: this.Close(); break;
            }

            e.Handled = true;
        }
        private void CargarCategoria()
        {
            using (SqlConnection cxn = new SqlConnection(cnn.db))
            {
                cxn.Open();
                string query =
                    @"SELECT CategoriaID, CategoriaNombre
                   FROM Categorias
                      ORDER BY CategoriaNombre ASC";

                using (SqlCommand cmd = new SqlCommand(query, cxn))
                {
                    SqlDataReader rcd = cmd.ExecuteReader();

                    Dictionary<int, string> categorias = new Dictionary<int, string>();
                    categorias.Add(0, "Todas");

                    while (rcd.Read())
                    {
                        categorias.Add(Convert.ToInt32(rcd["CategoriaID"]), rcd["CategoriaNombre"].ToString());
                    }

                    cboCategorias.DataSource = new BindingSource(categorias, null);
                    cboCategorias.DisplayMember = "Value"; 
                    cboCategorias.ValueMember = "Key";
                }
            }
        }

        private void CargarArticulosFavoritos()
        {
            string _script =
                @"SELECT IDProducto, ProductoNombre, PrecioE, Foto
                  FROM Productos
                  WHERE Estatus = 1
                    AND Favorito = 1
                  ORDER BY ProductoNombre ASC";

            using (SqlConnection cxn = new SqlConnection(cnn.db))
            {
                cxn.Open();

                using (SqlCommand cmd = new SqlCommand(_script, cxn))
                using (SqlDataReader rcd = cmd.ExecuteReader())
                {
                    flowLayoutPanel1.Controls.Clear();

                    while (rcd.Read())
                    {
                        UserControl_Articulo producto = new UserControl_Articulo
                        {
                            NombreProducto = rcd["ProductoNombre"].ToString(),
                            codigoArticulo = rcd["IDProducto"].ToString(),
                            Precio = rcd["PrecioE"] != DBNull.Value
                                ? Convert.ToDecimal(rcd["PrecioE"])
                                : 0m,
                            Width = 165,
                            Height = 225
                        };

                        if (rcd["Foto"] != DBNull.Value)
                        {
                            byte[] imagenByte = (byte[])rcd["Foto"];

                            using (MemoryStream ms = new MemoryStream(imagenByte))
                            {
                                producto.ImagenProducto = Image.FromStream(ms);
                            }
                        }
                        else
                        {
                            producto.ImagenProducto = ConvertImage.SinImagen();
                        }

                        producto.ProductoSeleccionado += Producto_ProductoSeleccionado;
                        flowLayoutPanel1.Controls.Add(producto);
                    }
                }
            }
        }

        private void UpdateTotales()
        {
            // Si la venta cambia, el pago registrado ya no corresponde
            lblPago.Text = "";
            lblDevuelta.Text = "";
            _MetodoPago = "";

            ft_Subtotal = 0;
            ft_Impuesto = 0;
            ft_Total = 0;

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;

                double subtotalLinea = 0;
                double tasaLinea = 0;

                double.TryParse(row.Cells["D"].Value.ToString(), out subtotalLinea);
                double.TryParse(row.Cells["F"].Value.ToString(), out tasaLinea);

                double impuestoCalculado = Math.Round(subtotalLinea * tasaLinea, 2);

                ft_Subtotal += subtotalLinea;
                ft_Impuesto += impuestoCalculado;
            }

            ft_Total = ft_Subtotal + ft_Impuesto;

            lblSubTotal.Text = ft_Subtotal.ToString("N2");
            lblImpuesto.Text = ft_Impuesto.ToString("N2");
            lblTotalPagar.Text = ft_Total.ToString("N2");
        }

        private static double CalcularLinea(string _cant, string _prec)
        {
            double _ncant, _nprec;

            // convierte a un string a double, verifica que solo sean numeros
            double.TryParse(_cant, out _ncant);
            double.TryParse(_prec, out _nprec);
            return _ncant * _nprec;
        }

        private void InsertaLinea()
        {
            if (string.IsNullOrEmpty(_Descripcion)) return;

            int cantidad;
            if (!int.TryParse(txtCantidad.Text, out cantidad) || cantidad <= 0)
            {
                MessageBox.Show("La cantidad debe ser un número entero mayor que cero.", "VendAxAppDR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCantidad.Clear();
                _Descripcion = "";
                return;
            }

            dgv.Rows.Add(); // agrega una linea al datagridview
            int nrow = dgv.Rows.Count - 1; // restamos 1 al contador del dgv

            double _TotalLinea = CalcularLinea(txtCantidad.Text, _Precio);

            dgv[0, nrow].Value = _Descripcion;
            dgv[1, nrow].Value = txtCantidad.Text;
            dgv[2, nrow].Value = _Precio;
            dgv[3, nrow].Value = _TotalLinea;
            dgv[4, nrow].Value = txtProducto.Text;
            dgv[5, nrow].Value = _impuesto; // impuesto

            UpdateTotales();

            txtProducto.Text = "";
            txtCantidad.Text = "";
            _Precio = "";
            _TotalLinea = 0;
            _impuesto = 0;
            _Descripcion = "";
        }

        private void Producto_ProductoSeleccionado(object sender, EventArgs e)
        {
            var producto = (UserControl_Articulo)sender;

            txtProducto.Text = producto.codigoArticulo;
            txtCantidad.Text = "1";

            _Descripcion = producto.NombreProducto;
            _Precio = producto.Precio.ToString();

            _impuesto = Busco.BuscarImpuesto(txtProducto.Text);

            // inserta la linea en la cuadricula
            InsertaLinea();
        }

        private void SeleccionaCboCategorias()

        {

            int selectedCategoria = ((KeyValuePair<int, string>)cboCategorias.SelectedItem).Key;

            string nombre = txtBuscarNombre.Text;

            int? categoriaId = selectedCategoria == 0 ? (int?)null : selectedCategoria;

            string nombreCategoria = string.IsNullOrEmpty(nombre) ? null : nombre;

            CargarArticulosPorCategoria(categoriaId, nombreCategoria);

        }

        private void CargarArticulosPorCategoria(int? _categoriaId, string _nombreArticulo)

        {

            using (SqlConnection cxn = new SqlConnection(cnn.db))

            {

                cxn.Open();

                StringBuilder query = new StringBuilder(

                @"SELECT ProductoNombre, 

                         PrecioE, 

                         Foto, 

                         IDproducto 

                FROM Productos 

                WHERE Estatus = 1");

                List<SqlParameter> parametros = new List<SqlParameter>();

                if (_categoriaId.HasValue)

                {

                    query.Append(" AND CategoriaID = @CategoriaID");

                    parametros.Add(new SqlParameter("@CategoriaID", _categoriaId.Value));

                }

                if (!string.IsNullOrEmpty(_nombreArticulo))

                {

                    query.Append(" AND ProductoNombre LIKE @ProductoNombre");

                    parametros.Add(new SqlParameter("@ProductoNombre", "%" + _nombreArticulo + "%"));

                }

                using (SqlCommand cmd = new SqlCommand(query.ToString(), cxn))

                {

                    cmd.Parameters.AddRange(parametros.ToArray());

                    using (SqlDataReader dr = cmd.ExecuteReader())

                    {

                        flowLayoutPanel1.Controls.Clear();

                        while (dr.Read())

                        {

                            UserControl_Articulo articulo = new UserControl_Articulo

                            {

                                NombreProducto = dr["ProductoNombre"].ToString(),

                                codigoArticulo = dr["IDProducto"].ToString(),

                                Precio = dr["PrecioE"] != DBNull.Value ? Convert.ToDecimal(dr["PrecioE"]) : 0m,

                                Width = 165,

                                Height = 225

                            };

                            if (dr["Foto"] != DBNull.Value)

                            {

                                byte[] imagenByte = (byte[])dr["Foto"];

                                using (MemoryStream ms = new MemoryStream(imagenByte))

                                {

                                    articulo.ImagenProducto = Image.FromStream(ms);

                                }

                            }

                            else

                            {

                                articulo.ImagenProducto = ConvertImage.SinImagen();

                            }

                            // conectamos e; evento para cuando seleccionen el articulo

                            articulo.ProductoSeleccionado += Producto_ProductoSeleccionado;

                            // lo agregamos al panel para que se muestre en pantalla

                            flowLayoutPanel1.Controls.Add(articulo);

                        }

                    }

                }

            }

        }












        

        private void btnF4_Click(object sender, EventArgs e)
        {

        }

        private void btnF7_Click(object sender, EventArgs e)
        {

        }

        private void btnF1_Click(object sender, EventArgs e)
        {
            txtCantidad.Focus();   // la cantidad se indica antes del articulo
        }

        private void btnF2_Click(object sender, EventArgs e)
        {
            if (lblTotalPagar.Text != string.Empty)
            {
                frmPays frmPays;
                try
                {
                    frmPays = new frmPays(lblSubTotal.Text, lblImpuesto.Text, lblTotalPagar.Text);
                    frmPays.StartPosition = FormStartPosition.CenterParent;
                    frmPays.ShowDialog(this);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "No se pudo abrir la ventana de pago: " + ex.Message, "POSS",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (frmPays.EPago == true)
                {
                    _MetodoPago = frmPays.vtaMetodoPago; // agregar

                    lblPago.Text = Convert.ToDecimal(frmPays.vtaPago).ToString("F2");
                    lblDevuelta.Text = Convert.ToDecimal(frmPays.vtaDevuelta).ToString("F2");
                }
            }
        }

        private void btnF6_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {

        }

        private void btnF8_Click(object sender, EventArgs e)
        {
            if (lblTotalPagar.Text.Trim() == string.Empty) return;

            if (lblPago.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Registre el pago (F2) antes de facturar.", "VendAxAppDR", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                Vender();
            }
            catch (Exception ex)
            {
                // Si el error ocurre antes del Commit, la transaccion se revierte al cerrarse
                MessageBox.Show("No se pudo completar la venta: " + ex.Message, "VendAxAppDR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnF3_Click(object sender, EventArgs e)
        {

        }

        private void btnF9_Click(object sender, EventArgs e)
        {

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnF5_Click(object sender, EventArgs e)
        {
            SeleccionaCboCategorias();
        }

        private void Vender()
        {
            if (dgv.Rows.Count == 0)
            {
                MessageBox.Show("No hay productos en la venta.");
                return;
            }
            using (SqlConnection conn = new SqlConnection(cnn.db))
            {
                conn.Open();

                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    decimal subtotal = Convert.ToDecimal(ft_Subtotal);
                    decimal impuesto = Convert.ToDecimal(ft_Impuesto);
                    decimal total = Convert.ToDecimal(ft_Total);

                    string _factura = Busco.BuscaUltimoNumero("2");
                    string factura = Convert.ToInt32(_factura).ToString("D10");
                    string fVenta = DateTime.Now.ToString("yyyyMMdd");

                    // Ventas.ClienteID es FK a Clientes.RecordID (identity), no al código del cliente
                    int clienteRecordId;
                    using (SqlCommand cmdCte = new SqlCommand(
                        "SELECT RecordID FROM Clientes WHERE ClienteID = @codigo", conn, tran))
                    {
                        cmdCte.Parameters.AddWithValue("@codigo", cnn.miCteContado ?? string.Empty);
                        object r = cmdCte.ExecuteScalar();
                        if (r == null || r == DBNull.Value)
                        {
                            tran.Rollback();
                            MessageBox.Show($"El cliente '{cnn.miCteContado}' no existe en la tabla Clientes. Regístrelo antes de vender.");
                            return;
                        }
                        clienteRecordId = Convert.ToInt32(r);
                    }

                    string insertVenta = @"
                        INSERT INTO Ventas (
                            Fecha, Subtotal, Impuesto, Total, IDCLIENTE, MetodoPago, 
                            ClienteId, Factura, FechaVenta, UsuarioID, IDSUCURSAL, IDCAJA) 
                        VALUES (
                            GETDATE(), @subtotal, @impuesto, @total, @cte, @mtPago, 
                            @cteId, @vtaID, @fvta, @uid, @sucursal, @caja);
                        SELECT SCOPE_IDENTITY();";

                    using (SqlCommand cmdVenta = new SqlCommand(insertVenta, conn, tran))
                    {
                        cmdVenta.Parameters.AddWithValue("@subtotal", subtotal);
                        cmdVenta.Parameters.AddWithValue("@impuesto", impuesto);
                        cmdVenta.Parameters.AddWithValue("@total", total);
                        cmdVenta.Parameters.AddWithValue("@cte", cnn.miCteContado);
                        cmdVenta.Parameters.AddWithValue("@mtPago", _MetodoPago);
                        cmdVenta.Parameters.AddWithValue("@cteId", clienteRecordId);
                        cmdVenta.Parameters.AddWithValue("@vtaID", factura);
                        cmdVenta.Parameters.AddWithValue("@fvta", fVenta);
                        cmdVenta.Parameters.AddWithValue("@uid", cnn.miIdUsuario); // agregado
                        cmdVenta.Parameters.AddWithValue("@sucursal", cnn.miSucursal);
                        cmdVenta.Parameters.AddWithValue("@caja", cnn.miCaja);

                        object result = cmdVenta.ExecuteScalar();
                        if (result == null || result == DBNull.Value)
                        {
                            throw new Exception("La tabla Ventas no devolvió un ID (falta columna IDENTITY).");
                        }
                        int recordID = Convert.ToInt32(result);

                        foreach (DataGridViewRow row in dgv.Rows)
                        {
                            if (row.IsNewRow) continue;

                            string prodId = row.Cells["E"].Value.ToString();
                            decimal cant = Convert.ToDecimal(row.Cells["B"].Value);
                            decimal precio = Convert.ToDecimal(row.Cells["C"].Value);
                            decimal subDetalle = Convert.ToDecimal(row.Cells["D"].Value);

                            string insertDetalle = @"
                                INSERT INTO VentasDetalle (recordID, ProductoID, Cantidad, PrecioUnitario, tasaImpuesto, Subtotal, Factura)
                                VALUES (@recordID, @productoID, @cantidad, @precio, @tasa, @subtotal, @ventaID)";

                            using (SqlCommand cmdDetalle = new SqlCommand(insertDetalle, conn, tran))
                            {
                                cmdDetalle.Parameters.AddWithValue("@recordID", recordID);
                                cmdDetalle.Parameters.AddWithValue("@productoID", prodId);
                                cmdDetalle.Parameters.AddWithValue("@cantidad", cant);
                                cmdDetalle.Parameters.AddWithValue("@precio", precio);
                                cmdDetalle.Parameters.AddWithValue("@tasa", Convert.ToDecimal(row.Cells["F"].Value));
                                cmdDetalle.Parameters.AddWithValue("@subtotal", subDetalle);
                                cmdDetalle.Parameters.AddWithValue("@ventaID", factura);

                                cmdDetalle.ExecuteNonQuery();
                            }

                            string updateStock = @"
                                UPDATE StockSucursal
                                SET Cantidad = Cantidad - @cantidad
                                WHERE ProductoID = @productoID 
                                AND SUCURSALID = @Sucursal;

                                -- la existencia total del articulo es la suma de sus sucursales
                                UPDATE Productos
                                SET Stock = (SELECT SUM(Cantidad) FROM StockSucursal WHERE ProductoID = @productoID)
                                WHERE IDProducto = @productoID
                                AND EXISTS (SELECT 1 FROM StockSucursal WHERE ProductoID = @productoID)";

                            using (SqlCommand cmdStock = new SqlCommand(updateStock, conn, tran))
                            {
                                cmdStock.Parameters.AddWithValue("@cantidad", cant);
                                cmdStock.Parameters.AddWithValue("@productoID", prodId);
                                cmdStock.Parameters.AddWithValue("@Sucursal", cnn.miSucursal);

                                cmdStock.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();

                        ActualizaSecuenciaFactura(factura);

                        // La venta ya esta guardada: un fallo de impresion no debe hacerla parecer perdida
                        string aviso = "Venta " + factura + " procesada correctamente.";
                        try
                        {
                            ImprimirTicketCompleto(factura, (double)total);
                        }
                        catch (Exception ex)
                        {
                            aviso += "\n\nNo se pudo imprimir el recibo: " + ex.Message;
                        }

                        MessageBox.Show(aviso, "VendAxAppDR");
                        LimpiarFormulario();
                    }
                }
            }

        }

        private void ActualizaSecuenciaFactura(string factura)
        {
            using (SqlConnection cxn = new SqlConnection(cnn.db))
            {
                cxn.Open();
                string query = @"UPDATE SECUENCIAS SET CONTADOR = @A1 WHERE ID = @A2";

                SqlCommand cmd = new SqlCommand(query, cxn);
                cmd.Parameters.AddWithValue("@A1", factura);
                cmd.Parameters.AddWithValue("@A2", "2");
                cmd.ExecuteNonQuery();
            }
        }

        //private void FacturaElectronica(int ventaID, double total)
        //{
        //    try
        //    {
        //        int sucursalID = Convert.ToInt32(cnn.miSucursal);
        //        string tipoNCF = "B01";
        //        string cliente = "CONSUMIDOR FINAL";

        //        // Generar NCF
        //        string ncf = NCFService.GenerarNCF(sucursalID, tipoNCF);

        //        // Generar XML base
        //        string xmlGenerado = XMLFactura.GenerarXML(ncf, cliente, total);

        //        // Firmar XML
        //        string xmlFirmado = firmaDigital.FirmarXML(
        //            xmlGenerado, rutaCertificado, claveCertificado); // nunca escribirlos en el codigo

        //        // Guardar XML
        //        string rutaXML = Path.Combine(Application.StartupPath, $"eCF_{ncf}.xml");

        //        File.WriteAllText(rutaXML, xmlFirmado);

        //        // Enviar a DGII
        //        var respuestaDGII = DGIIService.Enviar(xmlFirmado);

        //        string trackId = respuestaDGII.TrackId;
        //        string estado = respuestaDGII.Estado;
        //        string mensaje = respuestaDGII.Mensaje;

        //        // Guardar en BD
        //        using (SqlConnection conn = new SqlConnection(cnn.db))
        //        {
        //            conn.Open();

        //            string insert = @"
        //            INSERT INTO FacturaElectronica
        //            (VentaID, NCF, Total, TrackID, EstadoDGII, RutaXML)
        //            VALUES
        //            (@ventaID, @ncf, @total, @trackId, @estado, @rutaXML)";

        //            SqlCommand cmd = new SqlCommand(insert, conn);
        //            cmd.Parameters.AddWithValue("@ventaID", ventaID);
        //            cmd.Parameters.AddWithValue("@ncf", ncf);
        //            cmd.Parameters.AddWithValue("@total", total);
        //            cmd.Parameters.AddWithValue("@trackId", trackId);
        //            cmd.Parameters.AddWithValue("@estado", estado);
        //            cmd.Parameters.AddWithValue("@rutaXML", rutaXML);

        //            cmd.ExecuteNonQuery();
        //        }

        //        // Generar QR
        //        string qrData = $"https://ecf.dgii.gov.do/TesteCF/Consulta?t={trackId}";
        //        qrImagenGlobal = QRService.GenerarQR(qrData);


        //        // ImprimirTicketCompleto(ventaID, ncf, total);
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Error en Factura Electrónica: " + ex.Message);
        //    }
        //}


        private void ImprimirTicketCompleto(string factura, double total)
        {
            PrintDocument pd = new PrintDocument();

            pd.PrintPage += (s, e) =>
            {
                float y = 10;
                Font font = new Font("Consolas", 9);

                e.Graphics.DrawString($"{cnn.miRNCnombre}", font, Brushes.Black, 10, y);
                y += 18;
                e.Graphics.DrawString($"RNC: {cnn.miRnc}", font, Brushes.Black, 10, y);
                y += 18;
                e.Graphics.DrawString($"Direccion: {cnn.miDireccion}", font, Brushes.Black, 10, y);
                y += 18;
                e.Graphics.DrawString($"Telefono: {cnn.miTelefono}", font, Brushes.Black, 10, y);
                y += 18;

                e.Graphics.DrawString("RECIBO DE VENTA", font, Brushes.Black, 10, y);
                y += 18;
                e.Graphics.DrawString("Venta #: " + factura, font, Brushes.Black, 10, y);
                y += 18;
                e.Graphics.DrawString("Fecha: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"), font, Brushes.Black, 10, y);
                y += 18;

                e.Graphics.DrawString("--------------------------------", font, Brushes.Black, 10, y);
                y += 18;

                // recorrer datagridview
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.IsNewRow) continue;

                    string desc = row.Cells[0].Value?.ToString();
                    string cant = row.Cells[1].Value?.ToString();
                    string precio = Convert.ToDouble(row.Cells[2].Value).ToString("F2");
                    string totalLinea = Convert.ToDouble(row.Cells[3].Value).ToString("F2");

                    string linea = $"{desc,-10} {cant,4} {precio,6} {totalLinea,7}";

                    e.Graphics.DrawString(linea, font, Brushes.Black, 10, y);
                    y += 18;
                }

                y += 10;
                e.Graphics.DrawString("--------------------------------", font, Brushes.Black, 10, y);
                y += 18;

                e.Graphics.DrawString("Subtotal: RD$ " + ft_Subtotal.ToString("F2"), font, Brushes.Black, 10, y);
                y += 18;
                e.Graphics.DrawString("ITBIS: RD$ " + ft_Impuesto.ToString("F2"), font, Brushes.Black, 10, y);
                y += 18;
                e.Graphics.DrawString("TOTAL: RD$ " + total.ToString("F2"), font, Brushes.Black, 10, y);
                y += 25;

                // QR
                if (qrImagenGlobal != null)
                {
                    e.Graphics.DrawImage(qrImagenGlobal, 40, y, 120, 120);
                    y += 130;
                }

                // No afirmar validez fiscal hasta integrar la emision de e-CF ante la DGII
                e.Graphics.DrawString("Documento sin valor fiscal", font, Brushes.Black, 10, y);
                y += 18;

                e.Graphics.DrawString("Gracias por su compra", font, Brushes.Black, 10, y);
            };

            pd.Print();
        }

        private void LimpiarFormulario()
        {
            txtCantidad.Clear();
            txtProducto.Clear();
            txtBuscarNombre.Clear();

            _CodigoArticulo = "";
            _Descripcion = "";
            _Precio = "";

            lblDescuento.Text = "";
            lblDevuelta.Text = "";
            lblImpuesto.Text = "";
            lblOtros.Text = "";
            lblPago.Text = "";
            lblSubTotal.Text = "";
            lblTotalPagar.Text = "";

            _impuesto = 0;
            _autorizado = false;

            dgv.Rows.Clear();
            dgv.Refresh();
        }




        #region [  EL DISENO GRAFICO        ]
        private void PropiedadesParaDgv()
        {
            this.dgv.ReadOnly = true;

            this.dgv.EnableHeadersVisualStyles = false;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.ColumnHeadersVisible = true;
            this.dgv.RowHeadersVisible = false;

            this.dgv.Columns.Add("A", "Descripcion");
            this.dgv.Columns.Add("B", "Cantidad");
            this.dgv.Columns.Add("C", "Precio");
            this.dgv.Columns.Add("D", "Total Linea");
            this.dgv.Columns.Add("E", "Codigo");
            this.dgv.Columns.Add("F", "Impuesto");

            // Alinear header a la derecha
            dgv.Columns["C"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv.Columns["D"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;

            DataGridViewColumn
            column = dgv.Columns[0]; column.Width = 320;
            column = dgv.Columns[1]; column.Width = 100;

            FormatoNumericoColumna(dgv, 2);
            FormatoNumericoColumna(dgv, 3);

            column = dgv.Columns[4]; column.Width = 0; column.Visible = false;
            column = dgv.Columns[5]; column.Width = 0; column.Visible = false;

            this.dgv.BorderStyle = BorderStyle.FixedSingle;
            this.dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.LightYellow;
            this.dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv.DefaultCellStyle.SelectionBackColor = Color.LightCyan;
            this.dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
            this.dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv.BackgroundColor = Color.Black;

            this.dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            this.dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(0, 6, 0, 6);
            this.dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.CornflowerBlue;
            this.dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        }

        private void FormatoNumericoColumna(DataGridView dgv, int indiceColumna, int ancho = 150)
        {
            DataGridViewColumn column = dgv.Columns[indiceColumna];
            column.Width = ancho;
            column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            column.DefaultCellStyle.Format = "F2"; // dos decimales sin coma
        }

        private void PropiedadesFlowLayOut()
        {
            // Estilo FlowLayoutPanel (catalogo)
            flowLayoutPanel1.BackColor = Color.White;
            flowLayoutPanel1.BorderStyle = BorderStyle.FixedSingle | BorderStyle.None;
            flowLayoutPanel1.FlowDirection = FlowDirection.LeftToRight;
            flowLayoutPanel1.WrapContents = true;
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.Padding = new Padding(15);
        }

        // =========================
        // ESTILO MODERNO POS
        // =========================

        Color fondo = Color.FromArgb(24, 24, 27);
        Color panel = Color.FromArgb(33, 37, 41);
        Color primario = Color.FromArgb(0, 122, 204);
        Color verde = Color.FromArgb(40, 167, 69);
        Color rojo = Color.FromArgb(220, 53, 69);

        private void AplicarEstiloModerno()
        {
            this.BackColor = fondo;
            this.Font = new Font("Segoe UI", 10);

            // TEXTBOX
            EstiloTextBox(txtProducto);
            EstiloTextBox(txtCantidad);
            EstiloTextBox(txtBuscarNombre);

            // BOTONES
            EstiloBoton(btnF2, verde);
            EstiloBoton(btnSalir, rojo);
            EstiloBoton(btnF6, Color.Gray);
            EstiloBoton(btnF8, primario);
            EstiloBoton(btnF3, Color.FromArgb(108, 117, 125));
            EstiloBoton(btnF7, Color.FromArgb(255, 193, 7));
            EstiloBoton(btnF1, primario);
            EstiloBoton(btnF4, primario);
            EstiloBoton(btnF5, primario);
            EstiloBoton(btnF9, primario);

            // GRID
            EstiloGrid();

            // LABELS
            EstiloLabels();

            // TOTALES
            EstiloTotales();

            // PANEL PRODUCTOS
            flowLayoutPanel1.BackColor = panel;
        }

        // =========================
        // TEXTBOX
        // =========================
        private void EstiloTextBox(TextBox txt)
        {
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.BackColor = Color.FromArgb(45, 45, 48);
            txt.ForeColor = Color.White;
            txt.Font = new Font("Segoe UI", 12);
        }

        // =========================
        // BOTONES
        // =========================
        private void EstiloBoton(Button btn, Color color)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;

            // Hover efecto
            Color original = color;

            btn.MouseEnter += (s, e) => btn.BackColor = ControlPaint.Light(original);
            btn.MouseLeave += (s, e) => btn.BackColor = original;
        }

        // =========================
        // GRID
        // =========================
        private void EstiloGrid()
        {
            dgv.BackgroundColor = panel;
            dgv.BorderStyle = BorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = primario;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Filas normales (negras)
            dgv.DefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30);
            dgv.DefaultCellStyle.ForeColor = Color.White;

            // Filas alternas (claras)
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;

            dgv.DefaultCellStyle.SelectionBackColor = Color.LightCyan;
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgv.GridColor = Color.FromArgb(50, 50, 50);
            dgv.RowTemplate.Height = 35;

            // Selección
            dgv.DefaultCellStyle.SelectionBackColor = Color.LightYellow;
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgv.RowsDefaultCellStyle.SelectionBackColor = Color.LightYellow;
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.LightYellow;

            dgv.GridColor = Color.FromArgb(50, 50, 50);
            dgv.RowTemplate.Height = 35;

            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
        }

        // =========================
        // LABELS
        // =========================
        private void EstiloLabels()
        {
            foreach (Control c in this.Controls)
            {
                if (c is System.Windows.Forms.Label lbl)
                {
                    lbl.BackColor = Color.Transparent;
                    lbl.ForeColor = Color.White;
                    lbl.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                }
            }
        }

        // =========================
        // TOTALES
        // =========================
        private void EstiloTotales()
        {
            lblTotalPagar.BackColor = Color.Black;
            lblTotalPagar.ForeColor = Color.Lime;
            lblTotalPagar.Font = new Font("Segoe UI", 22, FontStyle.Bold);

            lblDevuelta.ForeColor = rojo;
            lblDevuelta.Font = new Font("Segoe UI", 16, FontStyle.Bold);

            lblPago.ForeColor = verde;
            lblPago.Font = new Font("Segoe UI", 14, FontStyle.Bold);
        }


        #endregion

    }
}
