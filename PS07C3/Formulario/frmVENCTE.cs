using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PS07C3
{
    // Busqueda de clientes activos (F4 en Documento)
    public partial class frmVENCTE : Form
    {
        public frmVENCTE()
        {
            InitializeComponent();
            PropiedadesParaDgv();

            txtBuscar.KeyPress += txtBuscar_KeyPress;
            dgv.KeyDown += dgv_KeyDown;
        }

        public string var1;
        public string var2;
        public bool EData;

        private void frmVENCTE_Load(object sender, EventArgs e)
        {
            this.Text = "Consulta de Clientes";
            this.KeyPreview = true;

            EData = false;

            BuscarPosicion("");   // muestra todo al abrir
            txtBuscar.Select();
        }

        private void frmVENCTE_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                EData = false;
                this.Close();
            }
        }

        private void txtBuscar_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;   // evita el salto de linea (txtBuscar es multiline)
                btnBuscar.PerformClick();
                if (dgv.RowCount > 0) dgv.Focus();
            }
        }

        private void txtBuscar_Leave(object sender, EventArgs e)
        {
            btnBuscar.PerformClick();
        }

        private void dgv_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                btnSelecciona.PerformClick();
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            BuscarPosicion(txtBuscar.Text.Trim());
        }

        private void dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                btnSelecciona.PerformClick(); // ejecuta el evento del boton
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

        private void bntLimpiar_Click(object sender, EventArgs e)
        {
            // limpiamos el datagridview
            this.dgv.Rows.Clear();
            this.dgv.Refresh();
            txtBuscar.Clear();

            txtBuscar.Focus();
        }

        private void btSalir_Click(object sender, EventArgs e)
        {
            EData = false;
            this.Close();
        }

        private void PropiedadesParaDgv()
        {
            this.dgv.EnableHeadersVisualStyles = false;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.ReadOnly = true;
            this.dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv.MultiSelect = false;
            this.dgv.ColumnHeadersVisible = true;
            this.dgv.RowHeadersVisible = false;

            this.dgv.Columns.Add("A", "DOCUMENTO");
            this.dgv.Columns.Add("B", "NOMBRE");

            DataGridViewColumn
            column = dgv.Columns[0]; column.Width = 180;
            column = dgv.Columns[1]; column.Width = 500;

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

        private void BuscarPosicion(string _posicion)
        {
            this.dgv.Rows.Clear();
            this.dgv.Refresh();

            using (SqlConnection cxn = new SqlConnection(cnn.db))
            {
                // consulta parametrizada (evita inyeccion SQL)
                string query = @"SELECT Documento AS CODIGO, Nombre AS NOMBRE FROM Clientes WHERE Activo = 1 AND (Nombre LIKE @A1 OR Documento LIKE @A1) ORDER BY Nombre";

                cxn.Open(); // abre la base de datos
                SqlCommand cmd = new SqlCommand(query, cxn);
                cmd.Parameters.AddWithValue("@A1", "%" + _posicion + "%");

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read()) // aqui se ejecuta un loop hasta el final del contenedor o recordset
                    {
                        dgv.Rows.Add(); // agrega una linea al contador de linea
                        int nrow = dgv.Rows.Count - 1;  // restamos 1 para saber en cual linea escribir en el DGV

                        // agregamos valores a las columnas y filas
                        dgv[0, nrow].Value = dr["CODIGO"].ToString();
                        dgv[1, nrow].Value = dr["NOMBRE"].ToString();
                    }
                }
            }
        }
    }
}
