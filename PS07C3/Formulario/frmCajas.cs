using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static PS07C3.Estilo;

namespace PS07C3
{
    // ------------------------------------------------------
    // MAESTRO DE CAJAS
    // Tabla: CAJAS (IDSUCURSAL, IDCAJA, NOMBRE, ACTIVA)
    // ------------------------------------------------------
    public partial class frmCajas : Form
    {
        public frmCajas()
        {
            InitializeComponent();
            InicializaUI();
        }

        bool ExisteData;     // true = la caja ya esta registrada (UPDATE), false = nueva (INSERT)
        bool CajaActiva;     // estado de la caja encontrada (ACTIVA = 1 / 0)

        // permite que el usuario arrastre y mueva el formulario
        [DllImport("user32.dll")]
        public static extern void ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern void SendMessage(IntPtr hWnd, int wMsg, int wParam, int lParam);

        private void frmCajas_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;  // activamos las teclas de funciones
            this.Text = "Maestro de Cajas";

            LimpiarFormulario();
            txtSucursal.Select();
        }

        private void frmCajas_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        // ------------------------------------------------------
        // TEXTBOX
        // ------------------------------------------------------
        private void txtSucursal_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F4)
            {
                btnSucursal.PerformClick();
            }
        }

        private void txtSucursal_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                return;
            }
            Txt.Avanza(e, txtCaja, txtSucursal);
        }

        private void txtSucursal_Leave(object sender, EventArgs e)
        {
            if (txtSucursal.Text.Trim() == string.Empty)
            {
                lblSucursal.Text = "";
                return;
            }

            txtSucursal.Text = Codigo(txtSucursal.Text);   // 1 -> 01

            bool found;
            lblSucursal.Text = Buscar.Sucursales(txtSucursal.Text, out found) ?? "SUCURSAL NO EXISTE";

            // si la caja ya estaba digitada se vuelve a buscar con la nueva sucursal
            if (found && txtCaja.Text.Trim() != string.Empty)
            {
                BuscarCaja(txtSucursal.Text, txtCaja.Text);
            }
        }

        private void txtCaja_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F4)
            {
                btnCaja.PerformClick();
            }
        }

        private void txtCaja_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                return;
            }
            Txt.Avanza(e, txtNombre, txtCaja);
        }

        private void txtCaja_Leave(object sender, EventArgs e)
        {
            if (txtCaja.Text.Trim() == string.Empty)
            {
                return;
            }

            txtCaja.Text = Codigo(txtCaja.Text);   // 1 -> 01

            if (!SucursalValida())
            {
                return;   // sin sucursal valida no se puede buscar la caja
            }

            BuscarCaja(txtSucursal.Text, txtCaja.Text);
        }

        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.Avanza(e, btnGuardar, txtNombre);
        }

        // ------------------------------------------------------
        // EVENTOS CLICK
        // ------------------------------------------------------
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarFormulario())
                return;

            try
            {
                if (!ExisteData)
                {
                    InsertaCaja();
                }
                else
                {
                    ActualizaCaja();
                }

                MessageBox.Show("Caja guardada correctamente.", "POSS",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar la caja: " + ex.Message, "POSS",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            btnLimpiar.PerformClick();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            txtSucursal.Focus();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (!ExisteData)
            {
                MessageBox.Show("Primero selecciona una caja existente.", "POSS",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCaja.Focus();
                return;
            }

            if (!CajaActiva)
            {
                MessageBox.Show("La caja ya esta inactiva.", "POSS",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult dialogResult = MessageBox.Show(
                $"Deseas borrar la caja {txtCaja.Text} de la sucursal {txtSucursal.Text}?", "POSS",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dialogResult == DialogResult.Yes)
            {
                try
                {
                    BorrarCaja();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al borrar la caja: " + ex.Message, "POSS",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                LimpiarFormulario();
                txtSucursal.Focus();
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSucursal_Click(object sender, EventArgs e)
        {
            using (frmVENSUCURSAL frm = new frmVENSUCURSAL())
            {
                frm.ShowDialog();

                if (frm.EData)
                {
                    txtSucursal.Text = frm.var1;
                    lblSucursal.Text = frm.var2;
                    txtCaja.Focus();
                }
            }
        }

        private void btnCaja_Click(object sender, EventArgs e)
        {
            if (!SucursalValida())
            {
                MessageBox.Show("Primero digita una sucursal valida.", "POSS",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtSucursal.Focus();
                return;
            }

            using (frmVENCAJAS frm = new frmVENCAJAS())
            {
                frm.Sucursal = txtSucursal.Text;
                frm.SoloActivas = false;   // en el maestro se pueden ver tambien las inactivas
                frm.ShowDialog();

                if (frm.EData)
                {
                    txtCaja.Text = frm.var1;
                    BuscarCaja(txtSucursal.Text, txtCaja.Text);
                    txtNombre.Focus();
                }
            }
        }

        // ------------------------------------------------------
        // METODOS
        // ------------------------------------------------------
        private string Codigo(string _codigo)
        {
            _codigo = _codigo.Trim();
            return _codigo.Length == 1 ? "0" + _codigo : _codigo;
        }

        private bool SucursalValida()
        {
            if (txtSucursal.Text.Trim() == string.Empty) return false;

            bool found;
            Buscar.Sucursales(txtSucursal.Text.Trim(), out found);
            return found;
        }

        private bool ValidarFormulario()
        {
            if (string.IsNullOrWhiteSpace(txtSucursal.Text))
            {
                MostrarMensajes("sucursal");
                txtSucursal.Focus();
                return false;
            }
            if (!SucursalValida())
            {
                MessageBox.Show("La sucursal no existe. Presiona F4 para buscarla.", "POSS",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtSucursal.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtCaja.Text))
            {
                MostrarMensajes("numero de caja");
                txtCaja.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MostrarMensajes("descripcion");
                txtNombre.Focus();
                return false;
            }

            return true;
        }

        private void MostrarMensajes(string _mensaje)
        {
            MessageBox.Show($"Falta {_mensaje}", "POSS", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BuscarCaja(string _sucursal, string _caja)
        {
            ExisteData = false;
            CajaActiva = false;

            string query = @"SELECT NOMBRE, ACTIVA
                               FROM CAJAS
                              WHERE IDSUCURSAL = @A1
                                AND IDCAJA     = @A2";

            using (SqlConnection cxn = new SqlConnection(cnn.db))
            using (SqlCommand cmd = new SqlCommand(query, cxn))
            {
                cmd.Parameters.AddWithValue("@A1", _sucursal);
                cmd.Parameters.AddWithValue("@A2", _caja);
                cxn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        ExisteData = true;
                        CajaActiva = Convert.ToInt32(dr["ACTIVA"]) == 1;
                        txtNombre.Text = dr["NOMBRE"].ToString();

                        if (!CajaActiva)
                        {
                            MessageBox.Show("Esta caja esta inactiva. Si la guardas se vuelve a activar.", "POSS",
                                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    else
                    {
                        txtNombre.Clear();   // caja nueva
                    }
                }
            }
        }

        private void InsertaCaja()
        {
            string query = @"INSERT INTO CAJAS (IDSUCURSAL, IDCAJA, NOMBRE, ACTIVA)
                                 VALUES (@A1, @A2, @A3, 1)";

            using (SqlConnection cxn = new SqlConnection(cnn.db))
            using (SqlCommand cmd = new SqlCommand(query, cxn))
            {
                cmd.Parameters.AddWithValue("@A1", txtSucursal.Text.Trim());
                cmd.Parameters.AddWithValue("@A2", txtCaja.Text.Trim());
                cmd.Parameters.AddWithValue("@A3", txtNombre.Text.Trim());
                cxn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void ActualizaCaja()
        {
            // actualiza el nombre segun sucursal y caja; si estaba borrada se reactiva
            string query = @"UPDATE CAJAS
                                SET NOMBRE = @A3
                                   ,ACTIVA = 1
                              WHERE IDSUCURSAL = @A1
                                AND IDCAJA     = @A2";

            using (SqlConnection cxn = new SqlConnection(cnn.db))
            using (SqlCommand cmd = new SqlCommand(query, cxn))
            {
                cmd.Parameters.AddWithValue("@A1", txtSucursal.Text.Trim());
                cmd.Parameters.AddWithValue("@A2", txtCaja.Text.Trim());
                cmd.Parameters.AddWithValue("@A3", txtNombre.Text.Trim());
                cxn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void BorrarCaja()
        {
            // borrado logico
            string query = @"UPDATE CAJAS
                                SET ACTIVA = 0
                              WHERE IDSUCURSAL = @A1
                                AND IDCAJA     = @A2";

            using (SqlConnection cxn = new SqlConnection(cnn.db))
            using (SqlCommand cmd = new SqlCommand(query, cxn))
            {
                cmd.Parameters.AddWithValue("@A1", txtSucursal.Text.Trim());
                cmd.Parameters.AddWithValue("@A2", txtCaja.Text.Trim());
                cxn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void LimpiarFormulario()
        {
            txtSucursal.Clear();
            lblSucursal.Text = "";
            txtCaja.Clear();
            txtNombre.Clear();

            ExisteData = false;   // inicializa variables
            CajaActiva = false;
        }

        // ------------------------------------------------------
        // DISENO FORMULARIO
        // ------------------------------------------------------
        #region ----[[  DISENO FORMULARIO  ]] -----

        private void InicializaUI()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(245, 247, 250);

            panelHeader.BackColor = Color.FromArgb(0, 102, 180);

            lblTitulo.BackColor = Color.FromArgb(0, 102, 180);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Font = new System.Drawing.Font("Segoe UI", 18, FontStyle.Bold);

            botonesMinMax();

            panelHeader.MouseDown += MoverFormulario;
            lblTitulo.MouseDown += MoverFormulario;

            Botons.EstiloBoton(btnGuardar, Colors._guardar, Color.White, 0);
            Botons.EstiloBoton(btnLimpiar, Colors._limpiar, Color.White, 0);
            Botons.EstiloBoton(btnBorrar, Colors._borrar, Color.White, 0);
            Botons.EstiloBoton(btnSalir, Colors._close, Color.White, 0);

            // al maximizar, el encabezado se estira y los botones de ventana quedan a la derecha
            panelHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnMinimizar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMaximizar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCerrar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSucursal.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtNombre.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            AsignarDrag(panelHeader);
            RedondearForm();
        }

        private void botonesMinMax()
        {
            btnMinimizar.Text = "—";
            btnMinimizar.FlatStyle = FlatStyle.Flat;
            btnMinimizar.FlatAppearance.BorderSize = 0;
            btnMinimizar.ForeColor = Color.White;
            btnMinimizar.Click += btnMinimizar_Click;

            btnMaximizar.Text = "⬜"; // alt + 9633
            btnMaximizar.FlatStyle = FlatStyle.Flat;
            btnMaximizar.FlatAppearance.BorderSize = 0;
            btnMaximizar.ForeColor = Color.White;
            btnMaximizar.Click += btnMaximizar_Click;

            btnCerrar.Text = "✕";
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 17, 35);
            btnCerrar.ForeColor = Color.White;
            btnCerrar.Click += btnCerrar_Click;
        }

        private void btnMinimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnMaximizar_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)
            {
                // sin borde, el maximizado tapa la barra de tareas si no se limita al area de trabajo
                this.MaximizedBounds = Screen.FromControl(this).WorkingArea;
                this.WindowState = FormWindowState.Maximized;
                btnMaximizar.Text = "❐"; // restaurar
            }
            else
            {
                this.WindowState = FormWindowState.Normal;
                btnMaximizar.Text = "⬜"; // maximizar alt + 9633
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmCajas_Resize(object sender, EventArgs e)
        {
            // la region redondeada depende del tamano: se recalcula al maximizar/restaurar
            if (this.WindowState == FormWindowState.Maximized)
                this.Region = null;
            else if (this.WindowState == FormWindowState.Normal)
                RedondearForm();
        }

        private void MoverFormulario(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && this.WindowState == FormWindowState.Normal)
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

        private void RedondearForm()
        {
            int radio = 20; // que tan curva la esquina
            GraphicsPath path = new GraphicsPath();

            path.StartFigure();
            path.AddArc(0, 0, radio, radio, 180, 90);
            path.AddArc(this.Width - radio, 0, radio, radio, 270, 90);
            path.AddArc(this.Width - radio, this.Height - radio, radio, radio, 0, 90);
            path.AddArc(0, this.Height - radio, radio, radio, 90, 90);
            path.CloseFigure();

            this.Region = new Region(path);
        }

        #endregion
    }
}
