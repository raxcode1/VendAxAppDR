using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Text;

using static PS07C3.Estilo;
using static PS07C3.tabCtrl;

namespace PS07C3
{
    public partial class frmCategorias : Form
    {
        // Instancia del controlador
        private readonly CategoriasController _controller = new CategoriasController();

        public frmCategorias()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // B3: el diseñador conecta btnSubCategoria a btnSucursal_Click (vacío).
            btnSubCategoria.Click -= btnSucursal_Click;
            btnSubCategoria.Click += btnSubCategoria_Click;

            EstiloDGV();

            InicializaUI();
        }

        bool ExisteData;

        private void frmCategorias_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;      // activa las teclas de funciones
            txtCategoria.Text = Buscar.BuscaUltimoNumero("20");  // busca la siguiente numeracion para la categorias

            ExisteData = false;
        }

        private void frmCategorias_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }


        // ------------------------------------------------------
        // TEXTBOX HEADER
        // ------------------------------------------------------
        private void txtCategoria_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.Avanza(e, txtNombre, txtCategoria);
        }

        private void txtCategoria_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtCategoria.Text))
            {
                BuscarDatos(txtCategoria.Text);
            }
        }

        private void txtCategoria_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F4)
            {
                btnCategoria.PerformClick();
            }
        }

        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.Avanza(e, txtDescripcion, txtNombre);
        }

        private void txtNombre_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show($"Coloca el nombre de la descripcion", "PVTA",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void txtDescripcion_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.Avanza(e, txtSubcategoria, txtDescripcion);
        }

        private void txtDescripcion_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                MessageBox.Show($"Coloca una descripcion breve", "PVTA",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ------------------------------------------------------
        // TEXTBOX DEL DETALLE
        // ------------------------------------------------------
        private void txtSubcategoria_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.Avanza(e, txtSubnombre, txtSubcategoria);
        }

        private void txtSubcategoria_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F4)
            {
                btnSubCategoria.PerformClick();
            }
        }

        private void txtSubcategoria_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtCategoria.Text) && !string.IsNullOrWhiteSpace(txtSubcategoria.Text))
            {
                // Se ejecuta automáticamente al salir del campo
                string nombreSub = Buscar.BuscarSubCategoria(txtCategoria.Text.Trim(), txtSubcategoria.Text.Trim(), out bool encontrada);
                if (encontrada)
                {
                    txtSubnombre.Text = nombreSub;
                }
            }
        }

        private void txtSubnombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.Avanza(e, btnInserta, txtSubnombre);
        }

        private void txtSubnombre_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSubnombre.Text))
            {
                MessageBox.Show($"coloca el nombre de la sub categoria", "PVTA",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ------------------------------------------------------
        #region --[ Manejo de los botones del datagridview ]--
        private void dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgv.RowCount > 0)
                btnEditarLinea.PerformClick();
        }

        private void btnInserta_Click(object sender, EventArgs e)
        {
            if (txtSubcategoria.Text.Trim() != "")
            {
                AgregarLinea();
                LimpiarDetalle();
                txtSubcategoria.Focus();
            }
        }

        private void btnLimpiarDetalle_Click(object sender, EventArgs e)
        {
            LimpiarDetalle();
            txtSubcategoria.Focus();
        }

        private void btnBorrarLinea_Click(object sender, EventArgs e)
        {
            BorrarUnaLineaDgv();
            LimpiarDetalle();
            txtSubcategoria.Focus();
        }

        private void btnEditarLinea_Click(object sender, EventArgs e)
        {
            LimpiarDetalle();
            if (dgv.CurrentRow == null) return;

            txtSubcategoria.Text = dgv.CurrentRow.Cells[0].Value.ToString();
            txtSubnombre.Text = dgv.CurrentRow.Cells[1].Value.ToString();

            BorrarUnaLineaDgv();
            txtSubcategoria.Focus();
        }
        #endregion



        // ------------------------------------------------------
        #region --[ BOTONES PARA EL MANEJO DEL FORMULARIO ] --
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCategoria.Text) || string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    MessageBox.Show("Complete los datos de la categoría.", "PVTA", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var categoria = new CategoriaModel
                {
                    CategoriaID = Convert.ToInt32(txtCategoria.Text),
                    CategoriaNombre = txtNombre.Text.Trim(),
                    Descripcion = txtDescripcion.Text.Trim()
                };

                var listaSub = new List<CategoriaSubModel>();
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.Cells[0].Value != null)
                    {
                        listaSub.Add(new CategoriaSubModel
                        {
                            SUBCATEGORIA = row.Cells[0].Value.ToString().Trim(),
                            NOMBRE = row.Cells[1].Value?.ToString().Trim()
                        });
                    }
                }

                bool exito = _controller.GuardarCategoriaCompleta(categoria, listaSub, ExisteData);

                if (exito)
                {
                    // avanza la secuencia de categorias (SECUENCIAS.ID = 20) sin retrocederla
                    int siguiente;
                    if (!ExisteData && int.TryParse(Buscar.BuscaUltimoNumero("20"), out siguiente)
                        && categoria.CategoriaID >= siguiente)
                        Buscar.ActualizaSecuenciaInventario("20", categoria.CategoriaID.ToString());

                    MessageBox.Show("Categoría y Subcategorías guardadas correctamente.", "PVTA",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnLimpiar.PerformClick();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "PVTA", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtCategoria.Clear();
            txtNombre.Clear();
            txtDescripcion.Clear();

            txtSubcategoria.Clear();
            txtSubnombre.Clear();
            dgv.Rows.Clear();
            ExisteData = false;

            // Vuelve a buscar el siguiente numero de categoría 
            txtCategoria.Text = Buscar.BuscaUltimoNumero("20");
            txtCategoria.Focus();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoria.Text))
            {
                MessageBox.Show("Debe especificar la categoria que desea eliminar.", "PVTA",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmacion = MessageBox.Show("Esta seguro de que desea desactivar esta categoria ?", "PVTA",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmacion == DialogResult.Yes)
            {
                var categoria = new CategoriaModel
                {
                    CategoriaID = Convert.ToInt32(txtCategoria.Text)
                };

                // cambia el estatus a la categoria
                bool borrado = _controller.BorrarCategoria(categoria);

                if (borrado)
                {
                    MessageBox.Show("Categoría desactivada correctamente.", "PVTA",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    btnLimpiar.PerformClick();
                }
                else
                {
                    MessageBox.Show("No se pudo eliminar la categoria.", "PVTA",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion



        // ------------------------------------------------------
        // BOTONES PARA LAS VENTANAS
        // ------------------------------------------------------
        private void btnArticulo_Click(object sender, EventArgs e)
        {
            // Boton "..." de categoria (el disenador lo conecta a este evento): abre la consulta
            using (frmVENCATEGORIAS frm = new frmVENCATEGORIAS())
            {
                frm.ShowDialog();

                if (frm.EData)
                {
                    txtCategoria.Text = frm.var1;
                    BuscarDatos(txtCategoria.Text);
                    txtNombre.Focus();
                }
            }
        }

        private void btnSucursal_Click(object sender, EventArgs e)
        {

        }

        // =========================================================
        // METODOS
        // =========================================================
        private void BuscarDatos(string _categoriaId)
        {
            var listaCategorias = _controller.ObtenerCategorias(_categoriaId);
            ExisteData = false;

            if (listaCategorias.Count > 0)
            {
                ExisteData = true;

                var cat = listaCategorias[0];
                txtNombre.Text = cat.CategoriaNombre;
                txtDescripcion.Text = cat.Descripcion;

                dgv.Rows.Clear(); // Limpia el DataGridView

                // busca los registro de las subcategorias por medio del controller 
                var subCategorias = _controller.Buscar_Las_SubCategorias(_categoriaId);

                foreach (var sub in subCategorias)
                {
                    // Agrega la subcategoría y su nombre a las columnas del DGV
                    dgv.Rows.Add(sub.SUBCATEGORIA, sub.NOMBRE);
                }
            }
        }

        private void CompletarNombreSubcategoria()
        {
            // Verifica que ambos campos no estén vacíos antes de buscar
            if (string.IsNullOrWhiteSpace(txtCategoria.Text))
            {
                MessageBox.Show("Seleccione o ingrese primero una categoría.", "PVTA",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCategoria.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSubcategoria.Text))
            {
                MessageBox.Show("Ingrese el código de la subcategoría a buscar.", "PVTA",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSubcategoria.Focus();
                return;
            }

            // Llama al método existente en Busco.cs
            string nombreSub = Buscar.BuscarSubCategoria(txtCategoria.Text.Trim(), txtSubcategoria.Text.Trim(), out bool encontrada);

            if (encontrada)
            {
                txtSubnombre.Text = nombreSub;
                txtSubnombre.Focus();
            }
            else
            {
                MessageBox.Show("No se encontró ninguna subcategoría con ese ID para la categoría actual.", "PVTA",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtSubnombre.Clear();
                txtSubcategoria.Focus();
            }
        }

        private void AgregarLinea()
        {
            if (!ValidarAntesDeAgregarLinea())
                return;

            dgv.Rows.Add();
            int nRow = dgv.Rows.Count - 1;

            dgv[0, nRow].Value = txtSubcategoria.Text;
            dgv[1, nRow].Value = txtSubnombre.Text;
        }

        private bool ValidarAntesDeAgregarLinea()
        {
            if (string.IsNullOrWhiteSpace(txtSubcategoria.Text))
            {
                MessageBox.Show("Ingrese el código o identificador de la subcategoría.", "PVTA",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSubcategoria.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSubnombre.Text))
            {
                MessageBox.Show("Ingrese el nombre de la subcategoría.", "PVTA",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSubnombre.Focus();
                return false;
            }

            // Verificar que no se repita el código en el DataGridView
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.Cells[0].Value?.ToString().Trim() == txtSubcategoria.Text.Trim())
                {
                    MessageBox.Show("Esta subcategoría ya está agregada en la lista.", "PVTA",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            return true;
        }

        private void btnSubCategoria_Click(object sender, EventArgs e)
        {
            CompletarNombreSubcategoria();
        }
        private void BorrarUnaLineaDgv()
        {
            if (dgv.CurrentRow != null)
                dgv.Rows.Remove(dgv.CurrentRow);
        }

        private void LimpiarDetalle()
        {
            txtSubcategoria.Clear();
            txtSubnombre.Clear();
        }

        private void EstiloDGV()
        {
            this.dgv.EnableHeadersVisualStyles = false;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.ColumnHeadersVisible = false;
            this.dgv.RowHeadersVisible = false;

            this.dgv.Columns.Add("A", "Sub Categoria");
            this.dgv.Columns.Add("B", "Nombre ");

            DataGridViewColumn
            column = dgv.Columns[0]; column.Width = 160;
            column = dgv.Columns[1]; column.Width = 420;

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


        #region ==[ DISENO DE FORMULARIO ]==

        // permite que el usuario arrastre y mueva el formulario haciendo clic y
        // arrastrando desde cualquier parte de la pantalla

        [DllImport("user32.dll")]
        public static extern void ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern void SendMessage(IntPtr hWnd, int wMsg, int wParam, int lParam);

        private void InicializaUI()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);

            panelHeader.BackColor = System.Drawing.Color.FromArgb(0, 102, 180);

            lblTitulo.BackColor = System.Drawing.Color.FromArgb(0, 102, 180);
            lblTitulo.ForeColor = System.Drawing.Color.White;
            lblTitulo.Font = new System.Drawing.Font("Segoe UI", 18, FontStyle.Bold);

            botonesMinMax();

            panelHeader.MouseDown += MoverFormulario;
            lblTitulo.MouseDown += MoverFormulario;

            Estilo.AplicarEstiloGrid(dgv);
            Estilo.AgregarSombra(dgv.Parent, dgv);

            Botons.EstiloBoton(btnGuardar, Colors._guardar, System.Drawing.Color.White, 0);
            Botons.EstiloBoton(btnLimpiar, Colors._limpiar, System.Drawing.Color.White, 0);
            Botons.EstiloBoton(btnBorrar, Colors._borrar, System.Drawing.Color.White, 0);
            Botons.EstiloBoton(btnSalir, Colors._close, System.Drawing.Color.White, 0);


            AsignarDrag(panelHeader);
        }

        private void botonesMinMax()
        {
            btnMinimizar.Text = "—";
            btnMinimizar.FlatStyle = FlatStyle.Flat;
            btnMinimizar.FlatAppearance.BorderSize = 0;
            btnMinimizar.ForeColor = System.Drawing.Color.White;
            btnMinimizar.Click += btnMinimizar_Click;

            btnMaximizar.Text = "⬜"; // alt + 9633
            btnMaximizar.FlatStyle = FlatStyle.Flat;
            btnMaximizar.FlatAppearance.BorderSize = 0;
            btnMaximizar.ForeColor = System.Drawing.Color.White;
            btnMaximizar.Click += btnMaximizar_Click;
        }

        private void btnMinimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnMaximizar_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)
            {
                this.WindowState = FormWindowState.Maximized;
                btnMaximizar.Text = "❐"; // normal
                // btnMaximizar.Text = "\u274F";  o puedes usar alt +274F
            }
            else
            {
                this.WindowState = FormWindowState.Normal;
                btnMaximizar.Text = "⬜"; // maximizar alt + 9633
            }
        }

        private void MoverFormulario(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, 0x112, 0xf012, 0);
            }
        }

        private void AsignarDrag(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (!(ctrl is System.Windows.Forms.Button))
                {
                    ctrl.MouseDown += MoverFormulario;
                }

                if (ctrl.HasChildren)
                    AsignarDrag(ctrl);
            }
        }



        #endregion


    }
}