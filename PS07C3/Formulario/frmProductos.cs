using PS07C3;
using PS07C3.Controller;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PS07C3
{
    public partial class frmProductos : Form, IArticuloView
    {
        // Instancia del controlador
        private readonly ArticuloController _controller;
        bool ExisteData;

        public frmProductos()
        {
            InitializeComponent();

            EstiloDGV();
            EstiloDGV_ART();
            EstiloDGV_OFER();
            EstiloDGV_OFERTA();
            EstiloDGV_STOCK();

            // Inicializamos el controlador pasandole este formulario
            _controller = new ArticuloController(this);
        }

        private void frmProductos_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true; // activa las teclas de funciones
            ExisteData = false;

            txtArticulo.Text = Busco.BuscaUltimoNumero("4");      // Busca el siguiente codigo de articulo
            // Use the configured default image path from cnn.rutaImagen
            EstablecerImagenPredeterminada();

            txtAltura.Text = "40";  // coloca la altura maxima de las barras 
            txtCopia.Text = "2";    // cantidad de copias a imprimir

            MostrarCodigoBarra(txtArticulo.Text, txtAltura.Text);     // Muestra el codigo de barra

        }

        private void frmProductos_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void frmProductos_KeyPress(object sender, KeyPressEventArgs e)
        {
            // If user presses Enter on the form, run the same search action as the textbox
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                _controller.EjecutarBusqueda(txtBuscar.Text.Trim());
            }
        }

        private void txtBuscar_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Si el usuario presiona Enter en la barra de busqueda, ejecuta la consulta
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                _controller.EjecutarBusqueda(txtBuscar.Text.Trim());
            }
        }

        private void txtBuscar_Leave(object sender, EventArgs e)
        {

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            // Ejecuta la busqueda desde el controlador
            _controller.EjecutarBusqueda(txtBuscar.Text.Trim());
        }

        private void btnLimpiarConsulta_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            dgvArt.Rows.Clear();
            LimpiarDetalles();
        }

        private void btnEditarArticulo_Click(object sender, EventArgs e)
        {

        }

        private void dgvArt_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // doble clic en un artículo, actualiza las existencias y ofertas
            if (e.RowIndex >= 0 && dgvArt.Rows[e.RowIndex].Cells[0].Value != null)
            {
                string idProducto = dgvArt.Rows[e.RowIndex].Cells[0].Value.ToString();
                _controller.CargarDetallesArticulo(idProducto);

                // Actualiza el codigo de barras con el producto seleccionado
                MostrarCodigoBarra(idProducto, txtAltura.Text);
            }
        }

        // --------------------------------------------------
        // 
        // --------------------------------------------------

        public void MostrarArticulos(List<Articulo> articulos)
        {
            dgvArt.Rows.Clear();
            dgvArt.Refresh();

            foreach (var art in articulos)
            {
                int nRow = dgvArt.Rows.Add();
                dgvArt[0, nRow].Value = art.IdProducto;
                dgvArt[1, nRow].Value = art.Descripcion;
                dgvArt[2, nRow].Value = art.Costo.ToString("N2");
                dgvArt[3, nRow].Value = art.PrecioA.ToString("N2");
                dgvArt[4, nRow].Value = art.PrecioB.ToString("N2");
                dgvArt[5, nRow].Value = art.PrecioC.ToString("N2");
                dgvArt[6, nRow].Value = art.PrecioD.ToString("N2");
                dgvArt[7, nRow].Value = art.PrecioE.ToString("N2");
                dgvArt[8, nRow].Value = art.CategoriaNombre;
                dgvArt[9, nRow].Value = art.Stock.ToString("N2");
            }

            ExisteData = articulos.Count > 0;
        }

        public void MostrarExistencias(List<SucursalStock> existencias)
        {
            dgvStock.Rows.Clear();
            dgvStock.Refresh();

            foreach (var ex in existencias)
            {
                int nRow = dgvStock.Rows.Add();
                dgvStock[0, nRow].Value = ex.IdSucursal;
                dgvStock[1, nRow].Value = ex.NombreDeSucursal;
                dgvStock[2, nRow].Value = ex.Stock.ToString("N2");
            }
        }

        public void MostrarOfertas(List<Oferta> ofertas)
        {
            dgvOferta.Rows.Clear();
            dgvOferta.Refresh();

            foreach (var of in ofertas)
            {
                int nRow = dgvOferta.Rows.Add();
                dgvOferta[0, nRow].Value = of.OfertaCantPorCompra.ToString("N2");
                dgvOferta[1, nRow].Value = of.CantidadOfertada.ToString("N2");
                dgvOferta[2, nRow].Value = of.FechaDesde;
                dgvOferta[3, nRow].Value = of.FechaFin;
                dgvOferta[4, nRow].Value = of.PrecioOferta.ToString("N2");
                dgvOferta[5, nRow].Value = of.Descuento.ToString("N2");
            }
        }

        public void MostrarInventario(List<SucursalStock> existencias)
        {
            MostrarExistencias(existencias);
        }

        public void MostrarOfertasArticulo(List<Oferta> ofertas)
        {
            MostrarOfertas(ofertas);
        }

        public void LimpiarDetalles()
        {
            dgvStock.Rows.Clear();
            dgvOferta.Rows.Clear();
        }

        public void LimpiarFormulario()
        {
            txtBuscar.Clear();
            dgvArt.Rows.Clear();
            LimpiarDetalles();
            ExisteData = false;
        }

        #region ----[ BAR CODE ]----
        // --------------------------------------------------
        // BARCODE 
        // --------------------------------------------------
        private void MostrarCodigoBarra(string _codigo, string _altura)
        {
            long nHeight = long.Parse(_altura);
            string sTexto = Convert.ToString(_codigo);

            picBarcode.SizeMode = PictureBoxSizeMode.CenterImage;
            picBarcode.BackColor = Color.White;
            picBarcode.Image = Code128(sTexto, PrintTextInCode: true, Height: nHeight);
        }

        public static Bitmap Code128(string _code, bool PrintTextInCode = false,
                                     float Height = 0)
        {
            if (_code.Trim() == "")
            {
                return null;
            }
            else
            {
                try
                {
                    Bitmap bm = CodigoBarras.Generar(_code, Height > 0 ? (int)Height : 24);
                    if (PrintTextInCode == false)
                    {
                        return bm;
                    }
                    else
                    {
                        Bitmap bmT;
                        bmT = new Bitmap(bm.Width, bm.Height + 14);
                        Graphics g = Graphics.FromImage(bmT);
                        g.FillRectangle(new SolidBrush(Color.White), 0, 0, bm.Width, bm.Height + 14);

                        Font drawFont = new Font("Arial", 8);
                        SolidBrush drawBrush = new SolidBrush(Color.Black);

                        SizeF stringSize = new SizeF();
                        stringSize = g.MeasureString(_code, drawFont);
                        float xCenter = (bm.Width - stringSize.Width) / 2;
                        float x = xCenter;
                        float y = bm.Height;

                        StringFormat drawFormat = new StringFormat();
                        drawFormat.FormatFlags = StringFormatFlags.NoWrap;

                        g.DrawImage(bm, 0, 0);
                        g.DrawString(_code, drawFont, drawBrush, x, y, drawFormat);

                        return bmT;
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error Codigo De Barra Code128. Desc:" + ex.Message);
                }
            }
        }
        #endregion
        private void EstiloDGV()
        {
            this.dgv.EnableHeadersVisualStyles = false;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.ColumnHeadersVisible = false;
            this.dgv.RowHeadersVisible = false;

            this.dgv.Columns.Add("A", "Sucursal / Almacen");
            this.dgv.Columns.Add("B", "Nombre Sucursal / Almacen");
            this.dgv.Columns.Add("C", "Cantidad");

            DataGridViewColumn
            column = dgv.Columns[0]; column.Width = 160;
            column = dgv.Columns[1]; column.Width = 420;
            column = dgv.Columns[2]; column.Width = 125;
            dgv.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            this.dgv.BorderStyle = BorderStyle.FixedSingle;
            this.dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 239, 249);
            this.dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv.DefaultCellStyle.SelectionBackColor = Color.DarkTurquoise;
            this.dgv.DefaultCellStyle.SelectionForeColor = Color.WhiteSmoke;
            this.dgv.BackgroundColor = Color.White;

            this.dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            this.dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(0, 6, 0, 6);
            this.dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.CornflowerBlue;
            this.dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        }

        private void EstiloDGV_STOCK()
        {
            this.dgvStock.EnableHeadersVisualStyles = false;
            this.dgvStock.AllowUserToAddRows = false;
            this.dgvStock.AllowUserToDeleteRows = false;
            this.dgvStock.ColumnHeadersVisible = true;
            this.dgvStock.RowHeadersVisible = false;

            this.dgvStock.Columns.Add("A", "Sucursal / Almacen");
            this.dgvStock.Columns.Add("B", "Nombre Sucursal / Almacen");
            this.dgvStock.Columns.Add("C", "Cantidad");

            DataGridViewColumn
            column = dgvStock.Columns[0]; column.Width = 100;
            column = dgvStock.Columns[1]; column.Width = 340;
            column = dgvStock.Columns[2]; column.Width = 100;
            dgvStock.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            this.dgvStock.BorderStyle = BorderStyle.FixedSingle;
            this.dgvStock.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 239, 249);
            this.dgvStock.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvStock.DefaultCellStyle.SelectionBackColor = Color.DarkTurquoise;
            this.dgvStock.DefaultCellStyle.SelectionForeColor = Color.WhiteSmoke;
            this.dgvStock.BackgroundColor = Color.White;

            this.dgvStock.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            this.dgvStock.ColumnHeadersDefaultCellStyle.Padding = new Padding(0, 6, 0, 6);
            this.dgvStock.ColumnHeadersDefaultCellStyle.BackColor = Color.CornflowerBlue;
            this.dgvStock.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        }

        private void EstiloDGV_OFER()
        {
            this.dgvOFER.EnableHeadersVisualStyles = false;
            this.dgvOFER.AllowUserToAddRows = false;
            this.dgvOFER.AllowUserToDeleteRows = false;
            this.dgvOFER.ColumnHeadersVisible = false;
            this.dgvOFER.RowHeadersVisible = false;

            this.dgvOFER.Columns.Add("A", "Cant Oferta");
            this.dgvOFER.Columns.Add("B", "Cant Entregar");
            this.dgvOFER.Columns.Add("C", "Fecha Desde");
            this.dgvOFER.Columns.Add("D", "Fecha Fin");
            this.dgvOFER.Columns.Add("E", "Precio Oferta");
            this.dgvOFER.Columns.Add("F", "Descuento Oferta");

            DataGridViewColumn
            column = dgvOFER.Columns[0]; column.Width = 125;
            column = dgvOFER.Columns[1]; column.Width = 125;
            column = dgvOFER.Columns[2]; column.Width = 125;
            column = dgvOFER.Columns[3]; column.Width = 125;
            column = dgvOFER.Columns[4]; column.Width = 125; dgvOFER.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            column = dgvOFER.Columns[5]; column.Width = 125; dgvOFER.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            this.dgvOFER.BorderStyle = BorderStyle.FixedSingle;
            this.dgvOFER.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 239, 249);
            this.dgvOFER.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvOFER.DefaultCellStyle.SelectionBackColor = Color.DarkTurquoise;
            this.dgvOFER.DefaultCellStyle.SelectionForeColor = Color.WhiteSmoke;
            this.dgvOFER.BackgroundColor = Color.White;

            this.dgvOFER.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            this.dgvOFER.ColumnHeadersDefaultCellStyle.Padding = new Padding(0, 6, 0, 6);
            this.dgvOFER.ColumnHeadersDefaultCellStyle.BackColor = Color.CornflowerBlue;
            this.dgvOFER.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        }

        private void EstiloDGV_OFERTA()
        {
            this.dgvOferta.EnableHeadersVisualStyles = false;
            this.dgvOferta.AllowUserToAddRows = false;
            this.dgvOferta.AllowUserToDeleteRows = false;
            this.dgvOferta.ColumnHeadersVisible = true;
            this.dgvOferta.RowHeadersVisible = false;

            this.dgvOferta.Columns.Add("A", "Cant Oferta");
            this.dgvOferta.Columns.Add("B", "Cant Entregar");
            this.dgvOferta.Columns.Add("C", "Fecha Desde");
            this.dgvOferta.Columns.Add("D", "Fecha Fin");
            this.dgvOferta.Columns.Add("E", "Precio Oferta");
            this.dgvOferta.Columns.Add("F", "Descuento Oferta");

            DataGridViewColumn
            column = dgvOferta.Columns[0]; column.Width = 125;
            column = dgvOferta.Columns[1]; column.Width = 125;
            column = dgvOferta.Columns[2]; column.Width = 125;
            column = dgvOferta.Columns[3]; column.Width = 125;
            column = dgvOferta.Columns[4]; column.Width = 125; dgvOferta.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            column = dgvOferta.Columns[5]; column.Width = 125; dgvOferta.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            this.dgvOferta.BorderStyle = BorderStyle.FixedSingle;
            this.dgvOferta.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 239, 249);
            this.dgvOferta.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvOferta.DefaultCellStyle.SelectionBackColor = Color.DarkTurquoise;
            this.dgvOferta.DefaultCellStyle.SelectionForeColor = Color.WhiteSmoke;
            this.dgvOferta.BackgroundColor = Color.White;

            this.dgvOferta.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            this.dgvOferta.ColumnHeadersDefaultCellStyle.Padding = new Padding(0, 6, 0, 6);
            this.dgvOferta.ColumnHeadersDefaultCellStyle.BackColor = Color.CornflowerBlue;
            this.dgvOferta.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        }

        private void EstiloDGV_ART()
        {
            this.dgvArt.EnableHeadersVisualStyles = false;
            this.dgvArt.AllowUserToAddRows = false;
            this.dgvArt.AllowUserToDeleteRows = false;
            this.dgvArt.ColumnHeadersVisible = true;
            this.dgvArt.RowHeadersVisible = false;

            this.dgvArt.Columns.Add("A", "Producto");
            this.dgvArt.Columns.Add("B", "Nombre");
            this.dgvArt.Columns.Add("C", "Costo");
            this.dgvArt.Columns.Add("D", "Precio A");
            this.dgvArt.Columns.Add("E", "Precio B");
            this.dgvArt.Columns.Add("F", "Precio C");
            this.dgvArt.Columns.Add("G", "Precio D");
            this.dgvArt.Columns.Add("H", "Precio E");
            this.dgvArt.Columns.Add("I", "Categoria");
            this.dgvArt.Columns.Add("J", "Existencia");

            DataGridViewColumn
            column = dgvArt.Columns[0]; column.Width = 125;
            column = dgvArt.Columns[1]; column.Width = 125;
            column = dgvArt.Columns[2]; column.Width = 125;
            column = dgvArt.Columns[3]; column.Width = 125;
            column = dgvArt.Columns[4]; column.Width = 125; dgvArt.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            column = dgvArt.Columns[5]; column.Width = 125; dgvArt.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            this.dgvArt.BorderStyle = BorderStyle.FixedSingle;
            this.dgvArt.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 239, 249);
            this.dgvArt.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvArt.DefaultCellStyle.SelectionBackColor = Color.DarkTurquoise;
            this.dgvArt.DefaultCellStyle.SelectionForeColor = Color.WhiteSmoke;
            this.dgvArt.BackgroundColor = Color.White;

            this.dgvArt.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            this.dgvArt.ColumnHeadersDefaultCellStyle.Padding = new Padding(0, 6, 0, 6);
            this.dgvArt.ColumnHeadersDefaultCellStyle.BackColor = Color.CornflowerBlue;
            this.dgvArt.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        }

        public void MostrarUnArticulo(Articulo prod)
        {
            txtArticulo.Text = prod.IdProducto;
            txtNombre.Text = prod.Descripcion;
            txtSuplidor.Text = prod.Suplidor;
            lblSuplidor.Text = prod.NombreEmpresa;
            txtCosto.Text = prod.Costo.ToString();
            txtPorciento.Text = prod.Impuesto.ToString();
            txtBarCode.Text = prod.Barcode;
            txtReorden.Text = prod.Reorden.ToString();
            txtPrecioA.Text = prod.PrecioA.ToString();
            txtPrecioB.Text = prod.PrecioB.ToString();
            txtPrecioC.Text = prod.PrecioC.ToString();
            txtPrecioD.Text = prod.PrecioD.ToString();
            txtPrecioE.Text = prod.PrecioE.ToString();
            lblExistencia.Text = prod.Stock.ToString();

            if (prod.Foto != null && prod.Foto.Length > 0)
            {
                try
                { 
                    picProducto.Image = ConvertImage.ByteArrayToImage(prod.Foto);
                }
                catch
                {
                    EstablecerImagenPredeterminada();
                }
            }
            else
            {
                EstablecerImagenPredeterminada();
            }
        }

        private void EstablecerImagenPredeterminada()
        {
            if (picProducto.Image != null)
            {
                return;
            }

            string rutaImagen = System.IO.File.Exists(cnn.rutaImagen)
                ? cnn.rutaImagen
                : ruta.ImagenPorDefinicion;

            if (System.IO.File.Exists(rutaImagen))
            {
                picProducto.Image = Image.FromFile(rutaImagen);
            }
        }

        private void txtPrecioA_KeyPress(object sender, KeyPressEventArgs e)
        {
            // SOloNumerosConDecimal en los precios
            Txt.SoloNumerosConDecimal(e, txtPrecioA, txtPrecioB);
        }

        private void txtPrecioA_Leave(object sender, EventArgs e)
        {
            Txt.FormatearDecimal(txtPrecioA);
        }

        private void txtPrecioB_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.SoloNumerosConDecimal(e, txtPrecioC, txtPrecioB);
        }

        private void txtPrecioB_Leave(object sender, EventArgs e)
        {
            Txt.FormatearDecimal(txtPrecioB);
        }

        private void txtPrecioC_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.SoloNumerosConDecimal(e, txtPrecioD, txtPrecioC);
        }

        private void txtPrecioC_Leave(object sender, EventArgs e)
        {
            Txt.FormatearDecimal(txtPrecioC);
        }

        private void txtPrecioD_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.SoloNumerosConDecimal(e, txtPrecioE, txtPrecioD);
        }

        private void txtPrecioD_Leave(object sender, EventArgs e)
        {
            Txt.FormatearDecimal(txtPrecioD);
        }

        private void txtPrecioE_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.SoloNumerosConDecimal(e, txtCategoria, txtPrecioA);
        }

        private void txtPrecioE_Leave(object sender, EventArgs e)
        {
            Txt.FormatearDecimal(txtPrecioE);
        }

        private void txtCosto_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtCosto_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void txtPorciento_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtPorciento_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void txtCategoria_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.Avanza(e, txtSubcategoria, txtCategoria);
        }

        private void txtCategoria_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void txtCategoria_Leave(object sender, EventArgs e)
        {

        }

        private void txtSubcategoria_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.Avanza(e, txtSucursal, txtSubcategoria);
        }

        private void txtSubcategoria_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void txtSubcategoria_Leave(object sender, EventArgs e)
        {

        }

        private void txtSucursal_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.Avanza(e, txtCantidad, txtSucursal);
        }

        private void txtSucursal_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void txtSucursal_Leave(object sender, EventArgs e)
        {

        }

        private void txtCantidad_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.Avanza(e, btnInserta, txtCantidad);
        }

        private void txtCantidad_Leave(object sender, EventArgs e)
        {

        }

        private void txtArticulo_KeyDown(object sender, KeyEventArgs e)
        {
            btnArticulo.PerformClick();

        }

        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.Avanza(e, txtSuplidor, txtNombre);
        }

        private void txtSuplidor_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void txtSuplidor_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.Avanza(e, txtCosto, txtSuplidor);
        }

        private void txtSuplidor_Leave(object sender, EventArgs e)
        {

        }

        private void txtBarCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.Avanza(e, txtNombre, txtArticulo);
        }

        private void txtReorden_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.Avanza(e, txtPrecioA, txtReorden);
        }

        private void txtReorden_Leave(object sender, EventArgs e)
        {

        }

        private void txtArticulo_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.Avanza(e, txtNombre, txtArticulo);
        }

        private void txtArticulo_Leave(object sender, EventArgs e)
        {
            // Limpiamos espacios y validamos que no este  vacio
            string codigoArticulo = txtArticulo.Text.Trim();

            if (codigoArticulo != string.Empty)
            {
                // Limpiamos al metodo del controlador pasandole el codigo

                _controller.BuscarUnArticulo(codigoArticulo);
                ExisteData = true;
            }
        }

        private void btnSuplidor_Click(object sender, EventArgs e)
        {
            frmVENSUPLIDOR frm = new frmVENSUPLIDOR();
            frm.ShowDialog();

            if (frm.EData)
            {
                txtSuplidor.Text = frm.var1;
                lblSuplidor.Text = frm.var2;
            }
        }
    }
}
