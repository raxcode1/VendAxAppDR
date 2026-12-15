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
    // Formulario de ayuda (F4) - devuelve var1 = codigo, var2 = descripcion
    public partial class frmVENCAJAS : Form
    {
        public frmVENCAJAS()
        {
            InitializeComponent();
            PropiedadesParaDgv();
            InicializaUI();
        }

        [DllImport("user32.dll")]
        public static extern void ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern void SendMessage(IntPtr hWnd, int wMsg, int wParam, int lParam);

        public string var1;
        public string var2;
        public bool EData;
        public string Sucursal = "";      // sucursal a la que pertenecen las cajas
        public bool SoloActivas = true;   // false = muestra tambien las cajas borradas

        private void frmVENCAJAS_Load(object sender, EventArgs e)
        {
            EData = false;
            this.Text = "Consulta";
            this.KeyPreview = true;

            BuscarDatos("");   // muestra todos al abrir
            txtBuscar.Select();
        }

        private void frmVENCAJAS_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                EData = false;
                this.Close();
            }
        }

        private void txtBuscar_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                btnBuscar.PerformClick();
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            BuscarDatos(txtBuscar.Text.Trim());
        }

        private void dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnSelecciona.PerformClick();
        }

        private void btnSelecciona_Click(object sender, EventArgs e)
        {
            if (dgv.RowCount > 0 && dgv.CurrentRow != null)
            {
                EData = true;
                var1 = dgv.CurrentRow.Cells[0].Value.ToString();
                var2 = dgv.CurrentRow.Cells[1].Value.ToString();

                this.Close();
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            this.dgv.Rows.Clear();
            this.dgv.Refresh();

            txtBuscar.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BuscarDatos(string _buscar)
        {
            this.dgv.Rows.Clear();
            this.dgv.Refresh();

            using (SqlConnection cnx = new SqlConnection(cnn.db))
            {
                cnx.Open();
                string _Query = @"SELECT IDCAJA AS COLUNO,
                                         NOMBRE + CASE WHEN ACTIVA = 1 THEN '' ELSE ' (INACTIVA)' END AS COLDOS
                                    FROM CAJAS
                                   WHERE IDSUCURSAL = @A2
                                     AND (@A3 = 0 OR ACTIVA = 1)
                                     AND (NOMBRE LIKE @A1 OR IDCAJA LIKE @A1)
                                ORDER BY IDCAJA ASC";

                SqlCommand cmd = new SqlCommand(_Query, cnx);
                cmd.Parameters.AddWithValue("@A1", "%" + _buscar + "%");
                cmd.Parameters.AddWithValue("@A2", Sucursal);
                cmd.Parameters.AddWithValue("@A3", SoloActivas ? 1 : 0);

                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        dgv.Rows.Add(rdr["COLUNO"].ToString(), rdr["COLDOS"].ToString());
                    }
                }
            }
        }

        private void PropiedadesParaDgv()
        {
            this.dgv.EnableHeadersVisualStyles = false;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.ReadOnly = true;
            this.dgv.ColumnHeadersVisible = true;
            this.dgv.RowHeadersVisible = false;

            this.dgv.Columns.Add("A", "Caja");
            this.dgv.Columns.Add("B", "Descripcion");

            DataGridViewColumn
            column = dgv.Columns[0]; column.Width = 120;
            column = dgv.Columns[1]; column.Width = 490;

            this.dgv.BorderStyle = BorderStyle.FixedSingle;
            this.dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 239, 249);
            this.dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv.DefaultCellStyle.SelectionBackColor = Color.DarkTurquoise;
            this.dgv.DefaultCellStyle.SelectionForeColor = Color.WhiteSmoke;
            this.dgv.BackgroundColor = Color.White;

            this.dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            this.dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(0, 6, 0, 6);
            this.dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.CornflowerBlue;
            this.dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        }

        #region [ INICIALIZA UI ]
        private void InicializaUI()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(245, 247, 250);

            panelHeader.BackColor = Color.FromArgb(0, 102, 180);

            lblTitulo.BackColor = Color.FromArgb(0, 102, 180);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Font = new System.Drawing.Font("Segoe UI", 10, FontStyle.Bold);

            panelHeader.MouseDown += MoverFormulario;
            lblTitulo.MouseDown += MoverFormulario;

            Estilo.AplicarEstiloGrid(dgv);
            Estilo.AgregarSombra(dgv.Parent, dgv);

            Botons.EstiloBoton(btnBuscar, Colors._buscar, Color.White, 0);
            Botons.EstiloBoton(btnSelecciona, Colors._guardar, Color.White, 0);
            Botons.EstiloBoton(btnLimpiar, Colors._limpiar, Color.White, 0);
            Botons.EstiloBoton(btnSalir, Colors._close, Color.White, 0);

            RedondearForm();

            AsignarDrag(panelHeader);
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
                if (!(ctrl is System.Windows.Forms.Button) && !(ctrl is TextBox))
                {
                    ctrl.MouseDown += MoverFormulario;
                }

                if (ctrl.HasChildren)
                    AsignarDrag(ctrl);
            }
        }

        private void RedondearForm()
        {
            int radio = 20;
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
