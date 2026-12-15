using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using PS07C3.Controller;

namespace PS07C3
{
    public partial class frmArticulos : Form, IArticuloView
    {
        // Instancia del controlador
        private readonly ArticuloController _controller;
        bool ExisteData;

        public frmArticulos()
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
            picProducto.Image = Image.FromFile(cnn.rutaImagen);  // coloca la imagen segun la ruta que esta en la clase

            txtAltura.Text = "40";  // coloca la altura maxima de las barras 
            txtCopia.Text = "2";    // cantidad de copias a imprimir

            // El codigo de barra se vuelve a dibujar al cambiar el codigo de barra o la altura
            txtBarCode.Leave += (s, ev) => ActualizarCodigoBarra();
            txtAltura.Leave += (s, ev) => ActualizarCodigoBarra();

            ActualizarCodigoBarra();     // Muestra el codigo de barra

            this.Text = "VendAxAppDR - Maestro de Artículos";
            Estilo.AjustarAPantalla(this);
        }

        private void frmProductos_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) { this.Close(); }
        }



        // ------------------------------------------------------------------
        // Consulta de Articulo / Producto
        // ------------------------------------------------------------------
        #region [ CONSULTA ]
        private void txtBuscar_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Si el usuario presiona Enter en la barra de busqueda, ejecuta la consulta
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                _controller.EjecutarBusqueda(txtBuscar.Text.Trim());
            }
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
            EditaArticulo();
        }

        private void dgvArt_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            EditaArticulo();
        }

        private void EditaArticulo()
        {
            // Carga el articulo seleccionado en la pestaña "Registra" para verlo / editarlo
            if (dgvArt.CurrentRow == null || dgvArt.CurrentRow.Cells[0].Value == null)
                return;

            string codigoArticulo = dgvArt.CurrentRow.Cells[0].Value.ToString().Trim();
            if (codigoArticulo == string.Empty)
                return;

            // Llamamos al metodo del controlador pasandole el codigo
            ExisteData = _controller.BuscarUnArticulo(codigoArticulo);

            if (ExisteData)
            {
                ActualizarCodigoBarra();
                tabControl1.SelectedTab = tabPage2;   // ir a "Registra"
                txtNombre.Focus();
            }
        }
        #endregion


        // ------------------------------------------------------------------
        // Registro de Articulo / Producto
        // ------------------------------------------------------------------
        #region [ Tab Dos ]
        private void txtArticulo_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.Avanza(e, txtNombre, txtArticulo);
        }

        private void txtArticulo_Leave(object sender, EventArgs e)
        {
            // Limpiamos espacios y validamos que no este vacío
            string codigoArticulo = txtArticulo.Text.Trim();

            if (codigoArticulo != string.Empty)
            {
                // Llamamos al metodo del controlador pasandole el codigo
                ExisteData = _controller.BuscarUnArticulo(codigoArticulo);
            }
            else
            {
                // si el usuario sale del textbox y este esta vacio
                _controller.BuscarUnArticulo(string.Empty);
                ExisteData = false;
            }
        }

        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.Avanza(e, txtSuplidor, txtNombre);
        }

        private void btnSuplidor_Click(object sender, EventArgs e)
        {
            // ShowDialog espera a que el usuario elija; con Show() la seleccion nunca regresaba
            using (frmVENSUPLIDOR frm = new frmVENSUPLIDOR())
            {
                frm.ShowDialog();

                if (frm.EData)
                {
                    txtSuplidor.Text = frm.var1;
                    lblSuplidor.Text = frm.var2;
                }
            }
        }

        private void txtSuplidor_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F4)
            {
                btnSuplidor.PerformClick();
            }
        }

        private void txtSuplidor_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.Avanza(e, txtCosto, txtSuplidor);
        }

        private void txtSuplidor_Leave(object sender, EventArgs e)
        {
            if (txtSuplidor.Text.Trim() != string.Empty)
            {
                lblSuplidor.Text = Buscar.Suplidor(txtSuplidor.Text);
            }
        }

        private void txtCosto_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.SoloNumerosConDecimal(e, txtPorciento, txtCosto);
        }

        private void txtCosto_Leave(object sender, EventArgs e)
        {
            Txt.FormatearDecimal(txtCosto);
        }

        private void txtPorciento_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.SoloNumerosConDecimal(e, txtBarCode, txtPorciento);
        }

        private void txtPorciento_Leave(object sender, EventArgs e)
        {
            Txt.FormatearDecimal(txtPorciento);
        }

        private void txtBarCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.Avanza(e, txtNombre, txtArticulo);
        }

        private void txtReorden_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.SoloNumerosConDecimal(e, txtPrecioA, txtReorden);
        }

        private void txtReorden_Leave(object sender, EventArgs e)
        {
            Txt.FormatearDecimal(txtReorden);
        }

        private void txtPrecioA_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.SoloNumerosConDecimal(e, txtPrecioB, txtPrecioA);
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

        private void txtCategoria_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F4)
            {
                btnCategoria.PerformClick();
            }
        }

        private void txtCategoria_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.Avanza(e, txtSubcategoria, txtCategoria);
        }

        private void txtCategoria_Leave(object sender, EventArgs e)
        {
            if (txtCategoria.Text.Trim() != string.Empty)
            {
                lblCategoria.Text = Buscar.Categorias(txtCategoria.Text);
            }
        }

        private void btnCategoria_Click(object sender, EventArgs e)
        {
            frmVENCATEGORIAS frm = new frmVENCATEGORIAS();
            frm.ShowDialog();

            if (frm.EData)
            {
                txtCategoria.Text = frm.var1;
                lblCategoria.Text = frm.var2;
            }
        }

        private void txtSubcategoria_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F4)
            {
                btnSubcategoria.PerformClick();
            }
        }

        private void txtSubcategoria_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.Avanza(e, txtSucursal, txtSubcategoria);
        }

        private void txtSubcategoria_Leave(object sender, EventArgs e)
        {
            if (txtCategoria.Text.Trim() != string.Empty)
            {
                lblSubcategoria.Text = Buscar.SubCategorias(txtCategoria.Text, txtSubcategoria.Text);
            }
        }

        private void btnSubcategoria_Click(object sender, EventArgs e)
        {
            // Consulta de subcategorias de la categoria digitada
            frmVENSUBCATEGORIAS frm = new frmVENSUBCATEGORIAS();
            frm.FiltroCategoria = txtCategoria.Text.Trim();
            frm.ShowDialog();

            if (frm.EData)
            {
                txtCategoria.Text = frm.var1;
                lblCategoria.Text = Buscar.Categorias(frm.var1);
                txtSubcategoria.Text = frm.var2;
                lblSubcategoria.Text = frm.var3;
            }
        }

        private void txtEspecifica_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F4)
            {
                btnEspecifica.PerformClick();
            }
        }

        private void txtEspecifica_KepPress(object sender, KeyPressEventArgs e)
        {
            Txt.Avanza(e, txtPorciento, txtEspecifica);
        }

        private void txtEspecifica_Leave(object sender, EventArgs e)
        {
            if (txtEspecifica.Text.Trim() != string.Empty)
            {
                lblEspecifica.Text = Buscar.SubCategorias_Especifica(txtCategoria.Text, txtSubcategoria.Text, txtEspecifica.Text);
            }
        }

        private void btnEspecifica_Click(object sender, EventArgs e)
        {
            // Consulta de subcategorias especificas de la categoria / subcategoria digitadas
            frmVENSUBCATESP frm = new frmVENSUBCATESP();
            frm.FiltroCategoria = txtCategoria.Text.Trim();
            frm.FiltroSubcategoria = txtSubcategoria.Text.Trim();
            frm.ShowDialog();

            if (frm.EData)
            {
                txtCategoria.Text = frm.var1;
                lblCategoria.Text = Buscar.Categorias(frm.var1);
                txtSubcategoria.Text = frm.var2;
                lblSubcategoria.Text = Buscar.SubCategorias(frm.var1, frm.var2);
                txtEspecifica.Text = frm.var3;
                lblEspecifica.Text = frm.var4;
            }
        }
        #endregion


        // ------------------------------------------------------------------
        // Registro de Inventario sucursales en Articulo / Producto 
        // ------------------------------------------------------------------
        #region [ INVENTARIO SUCURSAL ]
        private void txtSucursal_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F4)
            {
                btnSucursal.PerformClick();
            }
        }

        private void txtSucursal_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.Avanza(e, txtCantidad, txtSucursal);
        }

        private void txtSucursal_Leave(object sender, EventArgs e)
        {
            if (txtSucursal.Text.Trim() != string.Empty)
            {
                txtSucursal.Text = txtSucursal.Text.Trim().PadLeft(2, '0');   // 1 -> 01
                lblSucursal.Text = Buscar.Sucursales(txtSucursal.Text, out bool found) ?? "SUCURSAL NO EXISTE";
            }
        }

        private void btnSucursal_Click(object sender, EventArgs e)
        {
            frmVENSUCURSAL frm = new frmVENSUCURSAL();
            frm.ShowDialog();

            if (frm.EData)
            {
                txtSucursal.Text = frm.var1;
                lblSucursal.Text = frm.var2;
            }
        }

        private void txtCantidad_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.Avanza(e, btnInserta, txtCantidad);
        }

        private void txtCantidad_Leave(object sender, EventArgs e)
        {
            Txt.FormatearDecimal(txtCantidad);
        }

        // ==============================================================
        // MANEJO DEL DATAGRIDVIEW DE SUCURSALES E INVENTARIO
        // --------------------------------------------------------------
        private void btnInserta_Click(object sender, EventArgs e)
        {
            if (txtSucursal.Text.Trim() != string.Empty)
            {
                if (txtCantidad.Text.Trim() != string.Empty)
                {
                    if (!AgregarLinea()) return;
                    ContarInventarioSucursales();

                    LimpiarLineaInventario();
                    txtSucursal.Focus();
                }
            }
        }

        private void LimpiarLineaInventario()
        {
            txtSucursal.Clear();
            lblSucursal.Text = "";
            txtCantidad.Clear();
        }

        private void btnLimpiarDetalle_Click(object sender, EventArgs e)
        {
            LimpiarLineaInventario();
            txtSucursal.Focus();
        }

        private void btnBorrarLinea_Click(object sender, EventArgs e)
        {
            BorrarLineaInventario();

            LimpiarLineaInventario();
            ContarInventarioSucursales();
            txtSucursal.Focus();
        }

        private void btnEditarLinea_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;

            txtSucursal.Text = dgv.CurrentRow.Cells[0].Value.ToString();
            lblSucursal.Text = dgv.CurrentRow.Cells[1].Value.ToString();
            txtCantidad.Text = dgv.CurrentRow.Cells[2].Value.ToString();

            BorrarLineaInventario();
            ContarInventarioSucursales();
            txtSucursal.Focus();
        }

        private void dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnEditarLinea.PerformClick();
        }


        private void BorrarLineaInventario()
        {
            if (dgv.CurrentRow != null)
                dgv.Rows.Remove(dgv.CurrentRow);
        }

        private bool AgregarLinea()
        {
            if (!VerificaQueExistaSucursal())
                return false;

            dgv.Rows.Add();
            int nrow = dgv.Rows.Count - 1;

            dgv[0, nrow].Value = txtSucursal.Text.Trim();
            dgv[1, nrow].Value = lblSucursal.Text.Trim();
            dgv[2, nrow].Value = txtCantidad.Text.Trim();
            return true;
        }

        private void ContarInventarioSucursales()
        {
            double _ncant = 0;
            double _xcant = 0;

            lblExistencia.Text = "";

            foreach (DataGridViewRow nrow in dgv.Rows)
            {
                if (nrow.Cells[2].Value != null && nrow.Cells[2].Value.ToString() != "")
                {
                    _ncant = Convert.ToDouble(nrow.Cells[2].Value);
                    _xcant += _ncant;
                }
            }

            lblExistencia.Text = _xcant.ToString("N2");
        }

        private bool VerificaQueExistaSucursal()
        {
            if (!string.IsNullOrWhiteSpace(txtSucursal.Text))
            {
                lblSucursal.Text = Buscar.Sucursales(txtSucursal.Text, out bool found);

                if (!found)
                {
                    MessageBox.Show("La sucursal no existe. Presiona F4 para buscarla.", "POSS", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSucursal.Focus();
                    return false;
                }

                foreach (DataGridViewRow fila in dgv.Rows)
                {
                    if (fila.Cells[0].Value?.ToString() == txtSucursal.Text.Trim())
                    {
                        MessageBox.Show("Esa sucursal ya está en la lista. Edita la línea existente.", "POSS", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                }
            }

            return true;
        }
        #endregion


        // ------------------------------------------------------------------
        // Registro de Ofertas en Articulo / Producto 
        // ------------------------------------------------------------------
        #region [ OFERTAS ]
        private void txtOfetaCantPorCompra_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtOfetaCantPorCompra_Leave(object sender, EventArgs e)
        {

        }

        private void txtCantidadOfertada_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtCantidadOfertada_Leave(object sender, EventArgs e)
        {

        }

        private void txtFechaInicio_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtFechaInicio_Leave(object sender, EventArgs e)
        {

        }

        private void txtFechaFin_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtFechaFin_Leave(object sender, EventArgs e)
        {

        }

        private void txtPrecioOferta_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtPrecioOferta_Leave(object sender, EventArgs e)
        {

        }

        private void txtDescuentoOferta_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtDescuentoOferta_Leave(object sender, EventArgs e)
        {

        }


        private void btnInsertaOferta_Click(object sender, EventArgs e)
        {
            if (txtOfetaCantPorCompra.Text.Trim() != string.Empty)
            {
                if (txtCantidadOfertada.Text.Trim() != string.Empty)
                {
                    if (txtFechaInicio.Text.Trim() != string.Empty)
                    {
                        AgregarLineaOfertas();

                        LimpiarDetallesOfertas();
                        txtOfetaCantPorCompra.Focus();
                    }
                }
            }
        }

        // -------------------------------------------------------------
        // BOTONES DE LAS OFERTAS
        // -------------------------------------------------------------
        private void btnLimpiarOferta_Click(object sender, EventArgs e)
        {
            LimpiarDetallesOfertas();
            txtOfetaCantPorCompra.Focus();
        }

        private void btnBorrarLineaOferta_Click(object sender, EventArgs e)
        {
            BorrarLineaOferta();

            LimpiarDetallesOfertas();
            txtOfetaCantPorCompra.Focus();
        }

        private void btnEditaLineaOferta_Click(object sender, EventArgs e)
        {
            LimpiarDetallesOfertas();

            txtOfetaCantPorCompra.Text = dgv.CurrentRow.Cells[0].Value.ToString();
            txtCantidadOfertada.Text = dgv.CurrentRow.Cells[1].Value.ToString();
            txtFechaInicio.Text = dgv.CurrentRow.Cells[2].Value.ToString();
            txtFechaFin.Text = dgv.CurrentRow.Cells[2].Value.ToString();
            txtPrecioOferta.Text = dgv.CurrentRow.Cells[2].Value.ToString();
            txtDescuentoOferta.Text = dgv.CurrentRow.Cells[2].Value.ToString();

            BorrarLineaOferta();
            txtSucursal.Focus();
        }

        private void AgregarLineaOfertas()
        {
            if (!VerificaQueExistaSucursal())
                return;

            dgv.Rows.Add();
            int nrow = dgv.Rows.Count - 1;

            dgv[0, nrow].Value = txtOfetaCantPorCompra.Text.Trim();
            dgv[1, nrow].Value = txtCantidadOfertada.Text.Trim();
            dgv[2, nrow].Value = txtFechaInicio.Text.Trim();
            dgv[3, nrow].Value = txtFechaFin.Text.Trim();
            dgv[4, nrow].Value = txtPrecioOferta.Text.Trim();
            dgv[5, nrow].Value = txtDescuentoOferta.Text.Trim();
        }

        private void LimpiarDetallesOfertas()
        {
            txtOfetaCantPorCompra.Clear();
            txtCantidadOfertada.Clear();
            txtFechaInicio.Clear();
            txtFechaFin.Clear();
            txtPrecioOferta.Clear();
            txtDescuentoOferta.Clear();
        }

        private void BorrarLineaOferta()
        {
            int cuenta = Convert.ToInt32(dgvOFER.RowCount);

            if (cuenta == 1)
                dgvOFER.Rows.RemoveAt(dgvOFER.RowCount - 1);
            else
                dgvOFER.Rows.Remove(dgvOFER.CurrentRow);
        }
        #endregion


        // --------------------------------------------------
        // 
        // --------------------------------------------------

        public void MostrarArticulos(List<ArticuloModel> articulos)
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

        public void MostrarExistencias(List<SucursalStockModel> existencias)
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

        public void MostrarOfertas(List<OfertaModel> ofertas)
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

        public void LimpiarDetalles()
        {
            dgvStock.Rows.Clear();
            dgvOferta.Rows.Clear();
        }

        public void LimpiarFormulario()
        {
            txtArticulo.Clear();
            txtNombre.Clear();

            txtCategoria.Clear();
            lblCategoria.Text = "";
            txtSubcategoria.Clear();
            lblSubcategoria.Text = "";
            txtEspecifica.Clear();
            lblEspecifica.Text = "";
            txtSuplidor.Clear();
            lblSuplidor.Text = "";

            txtCosto.Clear();
            txtPorciento.Clear();
            txtBarCode.Clear();
            txtReorden.Clear();

            txtPrecioA.Clear();
            txtPrecioB.Clear();
            txtPrecioC.Clear();
            txtPrecioD.Clear();
            txtPrecioE.Clear();

            txtSucursal.Clear();
            lblSucursal.Text = "";
            txtCantidad.Clear();

            picProducto.Image = Image.FromFile(cnn.rutaImagen);
            picBarcode.Image = null;
            txtArticulo.Text = Busco.BuscaUltimoNumero("4"); // busca el siguiente registro a utilizar

            txtAltura.Clear();
            txtCopia.Clear();

            txtAltura.Text = "40";
            txtCopia.Text = "2";

            ActualizarCodigoBarra();   // codigo de barra del siguiente codigo de articulo

            LimpiarDetalleOfertas();

            this.dgv.Rows.Clear();
            this.dgv.Refresh();
            this.dgvOFER.Rows.Clear();
            this.dgvOFER.Refresh();

            ExisteData = false;
        }

        private void LimpiarDetalleOfertas()
        {
            txtOfetaCantPorCompra.Clear();
            txtCantidadOfertada.Clear();
            txtFechaInicio.Clear();
            txtFechaFin.Clear();
            txtPrecioOferta.Clear();
            txtDescuentoOferta.Clear();
        }


        // ---------------------------------------------------
        public void MostrarUnArticulo(ArticuloModel prod)
        {
            txtArticulo.Text = prod.IdProducto;
            txtNombre.Text = prod.Descripcion;
            txtSuplidor.Text = prod.Suplidor;
            lblSuplidor.Text = prod.NombreEmpresa;

            // Categoria, subcategoria y subcategoria especifica del articulo
            txtCategoria.Text = prod.Categoria;
            lblCategoria.Text = prod.CategoriaNombre;
            txtSubcategoria.Text = prod.SubCategoria;
            lblSubcategoria.Text = prod.SubCategoriaNombre;
            txtEspecifica.Text = prod.SubCategoriaEsp;
            lblEspecifica.Text = prod.SubCategoriaEspNombre;

            txtCosto.Text = prod.Costo.ToString();
            txtPorciento.Text = prod.Impuesto.ToString();
            txtBarCode.Text = prod.BarCode;
            txtReorden.Text = prod.Reorden.ToString();
            txtPrecioA.Text = prod.PrecioA.ToString();
            txtPrecioB.Text = prod.PrecioB.ToString();
            txtPrecioC.Text = prod.PrecioC.ToString();
            txtPrecioD.Text = prod.PrecioD.ToString();
            txtPrecioE.Text = prod.PrecioE.ToString();
            lblExistencia.Text = prod.Stock.ToString();

            ActualizarCodigoBarra();

            if (prod.Foto != null && prod.Foto.Length > 0)
            {
                try
                {
                    picProducto.Image = ConvertImage.ByteArrayToImage(prod.Foto);
                }
                catch
                {
                    if (picProducto.Image == null)
                        picProducto.Image = Image.FromFile(cnn.rutaImagen);
                }
            }
            else
            {
                if (picProducto.Image == null)
                    picProducto.Image = Image.FromFile(cnn.rutaImagen);
            }
        }

        public void MostrarInventario(List<SucursalStockModel> existencias)
        {
            this.dgv.Rows.Clear();
            this.dgv.Refresh();

            foreach (var item in existencias)
            {
                int nRow = dgv.Rows.Add();
                dgv[0, nRow].Value = item.IdSucursal;
                dgv[1, nRow].Value = item.NombreDeSucursal;
                dgv[2, nRow].Value = item.Stock.ToString("N2");
            }
        }

        public void MostrarOfertasArticulo(List<OfertaModel> ofertas)
        {
            this.dgvOFER.Rows.Clear();
            this.dgvOFER.Refresh();

            foreach (var item in ofertas)
            {
                int nRow = dgvOFER.Rows.Add();
                dgvOFER[0, nRow].Value = item.OfertaCantPorCompra.ToString("N2");
                dgvOFER[1, nRow].Value = item.CantidadOfertada.ToString("N2");
                dgvOFER[2, nRow].Value = item.FechaDesde;
                dgvOFER[3, nRow].Value = item.FechaFin;
                dgvOFER[4, nRow].Value = item.PrecioOferta.ToString("N2");
                dgvOFER[5, nRow].Value = item.Descuento.ToString("N2");
            }
        }




        // ---------------------------------------------------
        private bool ValidarTodosTextBox()
        {
            if (string.IsNullOrWhiteSpace(txtArticulo.Text))
            {
                MostrarMensajes("Codigo del Articulo");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MostrarMensajes("Nombre Articulo");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtSuplidor.Text))
            {
                MostrarMensajes("suplidor");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtCosto.Text))
            {
                MostrarMensajes("costo");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtPorciento.Text))
            {
                MostrarMensajes("porciento");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtBarCode.Text))
            {
                MostrarMensajes("BarCode");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtReorden.Text))
            {
                MostrarMensajes("reorden");
                return false;
            }


            return true;
        }

        private void MostrarMensajes(string _item)
        {
            MessageBox.Show($"Falta el {_item}", "POSS", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Un precio o una existencia en blanco vale 0
        private static double Numero(string texto)
        {
            return string.IsNullOrWhiteSpace(texto) ? 0 : Convert.ToDouble(texto);
        }

        private ArticuloModel ObtenerArticuloDesdeFormulario()
        {
            if (picProducto.Image == null)
                picProducto.Image = Image.FromFile(cnn.rutaImagen);

            byte[] byteArray = ConvertImage.ImageToByArray(picProducto.Image);

            return new ArticuloModel
            {
                IdProducto = txtArticulo.Text,
                Descripcion = txtNombre.Text,
                Suplidor = txtSuplidor.Text,
                Categoria = txtCategoria.Text.Trim(),
                SubCategoria = txtSubcategoria.Text.Trim(),
                SubCategoriaEsp = txtEspecifica.Text.Trim(),
                Costo = Numero(txtCosto.Text),
                PrecioA = Numero(txtPrecioA.Text),
                PrecioB = Numero(txtPrecioB.Text),
                PrecioC = Numero(txtPrecioC.Text),
                PrecioD = Numero(txtPrecioD.Text),
                PrecioE = Numero(txtPrecioE.Text),
                BarCode = txtBarCode.Text,
                Reorden = Numero(txtReorden.Text),
                Foto = byteArray,
                Stock = Numero(lblExistencia.Text),
                Impuesto = Busco.NormalizarTasa(Convert.ToDouble(txtPorciento.Text)),
                PrecioPorUnidad = Numero(txtPrecioE.Text)
            };
        }


        private bool RegistraArticuloInventario()
        {
            try
            {
                ArticuloModel nuevoArticulo = ObtenerArticuloDesdeFormulario();
                _controller.RegistrarArticulo(nuevoArticulo);
                MessageBox.Show("Artículo insertado correctamente.");
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se guardó el artículo: {ex.Message}");
                return false;
            }
        }

        private bool ActualizaArticuloInventario()
        {
            try
            {
                ArticuloModel articuloEditado = ObtenerArticuloDesdeFormulario();
                _controller.ModificarArticulo(articuloEditado);
                MessageBox.Show("Artículo actualizado correctamente.");
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se guardó el artículo: {ex.Message}");
                return false;
            }
        }

        private void RegistraInventarioSucursales(string _articulo)
        {
            List<SucursalStockModel> listaParaGuardar = new List<SucursalStockModel>();

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue; // Evita filas vacías del final

                string suc = row.Cells[0].Value?.ToString() ?? "0";
                string can = row.Cells[2].Value?.ToString() ?? "0";

                // Si prefieres omitir filas completamente vacías
                if (string.IsNullOrEmpty(row.Cells[0].Value?.ToString()) &&
                    string.IsNullOrEmpty(row.Cells[2].Value?.ToString()))
                    continue;

                listaParaGuardar.Add(new SucursalStockModel
                {
                    IdProducto = _articulo,
                    IdSucursal = suc,
                    Stock = Convert.ToDouble(can)
                });
            }

            // Le delegamos el trabajo al controlador
            _controller.ProcesarGuardado(_articulo, listaParaGuardar);
        }

        private void BorraDelInventario(string _articulo)
        {
            try
            {
                _controller.DarDeBajaArticulo(_articulo);
                MessageBox.Show("Artículo eliminado correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void RegistraOfertas(string _articulo)
        {

        }

        #region ----[ BAR CODE ]----
        // --------------------------------------------------
        // BARCODE 
        // --------------------------------------------------
        // Dibuja el codigo de barra del articulo que esta en pantalla.
        // Codifica el "Codigo de Barra del Articulo" (txtBarCode); si el articulo aun
        // no tiene uno, usa el codigo interno (txtArticulo).
        private void ActualizarCodigoBarra()
        {
            string codigo = txtBarCode.Text.Trim();
            if (codigo == string.Empty)
                codigo = txtArticulo.Text.Trim();

            MostrarCodigoBarra(codigo, txtAltura.Text);
        }

        private void MostrarCodigoBarra(string _codigo, string _altura)
        {
            // Altura de las barras: si el campo esta vacio o no es un numero valido se usa 40
            long nHeight;
            if (!long.TryParse((_altura ?? string.Empty).Trim(), out nHeight) || nHeight < 10 || nHeight > 200)
                nHeight = 40;

            string sTexto = Convert.ToString(_codigo);

            picBarcode.BackColor = Color.White;

            Bitmap imagen;
            try
            {
                // ModuleWidth = ancho en pixeles de la barra mas fina. Se usa el mayor
                // (3, 2 o 1) que quepa completo en el cuadro: asi el codigo nunca se
                // reduce con decimales, que es lo que lo vuelve borroso e ilegible.
                imagen = null;
                for (int ancho = 3; ancho >= 1; ancho--)
                {
                    if (imagen != null) imagen.Dispose();
                    imagen = Code128(sTexto, PrintTextInCode: true, Height: nHeight, ModuleWidth: ancho);
                    if (imagen == null || imagen.Width <= picBarcode.Width) break;
                }
            }
            catch
            {
                imagen = null;   // texto que Code128 no puede codificar
            }

            // Si la imagen no cabe en el cuadro se reduce; si cabe se centra a tamano real
            if (imagen != null && (imagen.Width > picBarcode.Width || imagen.Height > picBarcode.Height))
                picBarcode.SizeMode = PictureBoxSizeMode.Zoom;
            else
                picBarcode.SizeMode = PictureBoxSizeMode.CenterImage;

            picBarcode.Image = imagen;
        }

        public static Bitmap Code128(string _code, bool PrintTextInCode = false,
                                     float Height = 0,
                                     int ModuleWidth = 1)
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

                    // El generador dibuja cada barra fina de 1 pixel. Se ensancha sin suavizado
                    // (NearestNeighbor) para que las barras sigan nitidas y se puedan leer.
                    // Ademas se deja a cada lado la "zona de silencio" (10 barras finas en
                    // blanco) que Code 128 exige para que el lector detecte inicio y fin.
                    if (ModuleWidth >= 1)
                    {
                        int margen = 10 * ModuleWidth;
                        Bitmap ancho = new Bitmap(bm.Width * ModuleWidth + 2 * margen, bm.Height);
                        using (Graphics ga = Graphics.FromImage(ancho))
                        {
                            ga.Clear(Color.White);
                            ga.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
                            ga.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
                            ga.DrawImage(bm, new Rectangle(margen, 0, bm.Width * ModuleWidth, bm.Height));
                        }
                        bm.Dispose();
                        bm = ancho;
                    }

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

        #region ----[ DataGridView ] ----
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
            this.dgvStock.Columns.Add("B", "Cantidad");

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
            this.dgvOFER.Columns.Add("B", "Fecha Desde");
            this.dgvOFER.Columns.Add("C", "Fecha Fin");
            this.dgvOFER.Columns.Add("D", "Precio Oferta");
            this.dgvOFER.Columns.Add("E", "Descuento Oferta");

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
            this.dgvOferta.Columns.Add("B", "Fecha Desde");
            this.dgvOferta.Columns.Add("C", "Fecha Fin");
            this.dgvOferta.Columns.Add("D", "Precio Oferta");
            this.dgvOferta.Columns.Add("E", "Descuento Oferta");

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
            this.dgvArt.Columns.Add("B", "Costo");
            this.dgvArt.Columns.Add("C", "Precio A");
            this.dgvArt.Columns.Add("D", "Precio B");
            this.dgvArt.Columns.Add("E", "Precio C");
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

        #endregion


        // =======================================================
        // MANEJO DE LA IMAGEN DEL ARTICULO
        // -------------------------------------------------------
        private void picProducto_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK) 
            { 
                string _imagen = openFileDialog1.FileName;
                picProducto.Image = Image.FromFile(_imagen);
            }
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }

        private void btnActualiza_Click(object sender, EventArgs e)
        {
            ActualizarCodigoBarra();
        }


        // =========================================================
        // 
        // ---------------------------------------------------------
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarTodosTextBox())
                return;

            if (!ExisteData)
            {
                // si falla, no se toca el inventario ni se borra lo escrito
                if (!RegistraArticuloInventario()) return;
                RegistraInventarioSucursales(txtArticulo.Text);
                RegistraOfertas(txtArticulo.Text);
                Buscar.ActualizaSecuenciaInventario("4", txtArticulo.Text);
            }
            else
            {
                if (!ActualizaArticuloInventario()) return;
                RegistraInventarioSucursales(txtArticulo.Text);
                RegistraOfertas(txtArticulo.Text);
            }

            btnLimpiar.PerformClick();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();  // LIMPIA EL FORM
            LimpiarDetalles();
            LimpiarDetallesOfertas();

            
            txtArticulo.Focus();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (ExisteData)
            {
                DialogResult dialogResult = MessageBox.Show("Deseas Borrar el Registro", "ITLA",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dialogResult == DialogResult.Yes)
                {
                    BorraDelInventario(txtArticulo.Text);
                    btnLimpiar.PerformClick();
                }
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
