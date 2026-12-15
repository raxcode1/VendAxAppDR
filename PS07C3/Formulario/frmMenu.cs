using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PS07C3
{
    public partial class frmMenu : Form
    {
        public frmMenu()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // B6: no existe un ToolStripMenuItem para el POS en el diseñador;
            // se crea aquí. El Name se usa para los permisos (UsuarioPermisos).
            var pOSSToolStripMenuItem = new ToolStripMenuItem("Punto de Venta (POS)")
            {
                Name = "pOSSToolStripMenuItem"
            };
            pOSSToolStripMenuItem.Click += pOSSToolStripMenuItem_Click;
            puntoDeVentaToolStripMenuItem.DropDownItems.Insert(0, pOSSToolStripMenuItem);

            // Maestro de clientes (frmClientes)
            var clientesToolStripMenuItem = new ToolStripMenuItem("Clientes")
            {
                Name = "clientesToolStripMenuItem"
            };
            clientesToolStripMenuItem.Click += clientesToolStripMenuItem_Click;
            puntoDeVentaToolStripMenuItem.DropDownItems.Insert(1, clientesToolStripMenuItem);

            // El cierre se registra en el mismo formulario que la apertura
            cierreDeCajaToolStripMenuItem.Click += aperturaDeCajaTopStripMenuItem_Click;

            // Opciones todavia sin modulo: se muestran desactivadas
            foreach (var pendiente in new[]
            {
                usuarioToolStripMenuItem, infociaToolStripMenuItem, tipoDocumentoToolStripMenuItem,
                sucursalesAlmToolStripMenuItem, reporteDeVentaToolStripMenuItem, movimientosToolStripMenuItem,
                alimentosYBebidasToolStripMenuItem, consultaPorSucursalToolStripMenuItem
            })
                pendiente.Enabled = false;
        }

        private static readonly CultureInfo Espanol = CultureInfo.GetCultureInfo("es-ES");
        private const int RadioCard = 16;

        private void timer1_Tick(object sender, EventArgs e)
        {
            ActualizarReloj();
        }

        private void ActualizarReloj()
        {
            DateTime ahora = DateTime.Now;
            lblHora.Text = ahora.ToString("hh:mm:ss tt");

            // Ej.: "Lunes, 9 de noviembre de 2026"
            string fecha = ahora.ToString("dddd, d 'de' MMMM 'de' yyyy", Espanol);
            lblFecha.Text = char.ToUpper(fecha[0]) + fecha.Substring(1);
        }

        private void frmMenu_Load(object sender, EventArgs e)
        {
            this.Text = "VendAxAppDR - Menú principal"; // cambiamos el texto del formulario
            this.KeyPreview = true; // activa las teclas de funcion

            AplicarEstilo();

            ActualizarReloj();
            timer1.Enabled = true; // activa el relog

            // Show company title, user name and sucursal on the menu
            lblTitulo.Text = string.IsNullOrWhiteSpace(cnn.miRNCnombre) ? "Mi Tienda Preferida" : cnn.miRNCnombre;
            lblNombre.Text = string.IsNullOrWhiteSpace(cnn.miNombre) ? "-" : cnn.miNombre;
            lblSucursal.Text = string.IsNullOrWhiteSpace(cnn.miSucursal) ? "-" : cnn.miSucursal;
            lblBienvenida.Text = string.IsNullOrWhiteSpace(cnn.miNombre) ? "¡Bienvenido!" : "¡Bienvenido, " + cnn.miNombre + "!";

            // Also include sucursal in the title if available
            if (!string.IsNullOrWhiteSpace(cnn.miSucursal))
            {
                lblTitulo.Text = lblTitulo.Text + " - Tienda " + cnn.miSucursal;
            }

            AplicarPermiso(cnn.miUsuario);
        }

        #region Estilo

        private void AplicarEstilo()
        {
            Estilo.MenuModerno.Aplicar(menuStrip1);   // Clases\Diseno.cs
            this.DoubleBuffered = true;

            CentrarBienvenida();
            Estilo.Redondear(pnlBienvenida, RadioCard);
        }

        /// <summary>Mantiene la tarjeta de bienvenida centrada al redimensionar.</summary>
        private void CentrarBienvenida()
        {
            // En pantallas bajas la tarjeta se recorta para no quedar debajo de la barra de estado
            pnlBienvenida.Height = Math.Min(pnlBienvenida.Height, Math.Max(1, pnlCuerpo.ClientSize.Height - 24));
            pnlBienvenida.Location = new Point(
                Math.Max(0, (pnlCuerpo.ClientSize.Width - pnlBienvenida.Width) / 2),
                Math.Max(0, (pnlCuerpo.ClientSize.Height - pnlBienvenida.Height) / 2));
        }

        private void pnlCuerpo_Resize(object sender, EventArgs e)
        {
            CentrarBienvenida();
            pnlCuerpo.Invalidate(); // redibuja la sombra en la nueva posición
        }

        private void pnlCuerpo_Paint(object sender, PaintEventArgs e)
        {
            Estilo.DibujarSombra(e.Graphics, pnlBienvenida.Bounds, RadioCard);
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {
            // Línea divisoria inferior (border-bottom)
            using (Pen linea = new Pen(Color.FromArgb(226, 232, 240)))
            {
                e.Graphics.DrawLine(linea, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);
            }
        }

        #endregion

        private void AplicarPermiso(string _usuario)
        {
            DataTable permisos = ObtenerPermisos(_usuario);
            foreach (ToolStripMenuItem item in menuStrip1.Items)
            {
                AplicaPermisoMenuItem(item, permisos);
            }

        }

        private void AplicaPermisoMenuItem(ToolStripMenuItem menuItem, DataTable permisos)
        {
            // If permisos table is not available or missing expected columns,
            // do not change the menu item's Enabled state (keep designer/default).
            if (permisos == null || !permisos.Columns.Contains("OpcionMenu") || !permisos.Columns.Contains("Habilitado"))
            {
                // nothing to do here; leave menuItem.Enabled as configured in designer
            }
            else
            {
                string value = menuItem.Name ?? "";
                if (!string.IsNullOrWhiteSpace(value))
                {
                    // Escape single quotes by doubling them for DataTable expressions
                    string escaped = value.Replace("'", "''");
                    string filter = $"OpcionMenu='{escaped}'";

                    DataRow[] filas = permisos.Select(filter);
                    if (filas.Length > 0)
                    {
                        // Set Enabled only when an explicit permission row exists
                        menuItem.Enabled = Convert.ToBoolean(filas[0]["Habilitado"]);
                    }
                    // If no matching permission row is found, leave menuItem.Enabled unchanged
                }
                // If the menu item has no Name, leave its Enabled state unchanged
            }

            // aplica recursivamente a los submenus
            foreach (ToolStripMenuItem subItem in menuItem.DropDownItems.OfType<ToolStripMenuItem>())
            {
                AplicaPermisoMenuItem(subItem, permisos);
            }
        }

        private void frmMenu_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) // pregunta si se presiona la tecla escape
            {
                this.Close();
            }
        }

        private DataTable ObtenerPermisos(string _usuario)
        {
            // Ensure returned column names match the code expectations (OpcionMenu, Habilitado)
            string sq = @"SELECT OpcionMenu, Habilitado FROM UsuarioPermisos WHERE USERS = @USUARIO";

            using (SqlConnection cn = new SqlConnection(cnn.db))
            using (SqlCommand cmd = new SqlCommand(sq, cn))
            {
                cmd.Parameters.AddWithValue("@USUARIO", _usuario);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        private void sucursalesAlmToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void usuarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //frmUsers frm = new frmUsers();
            //frm.ShowDialog();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void clientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var frm = new frmClientes())
            {
                frm.ShowDialog(this);
            }
        }

        private void pOSSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPVTA frm = new frmPVTA();
            frm.ShowDialog();
        }

        private void categoriasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Open the Categorias form as a modal dialog
            using (var frm = new frmCategorias())
            {
                frm.ShowDialog();
            }
        }

        private void consultaInventarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var frm = new frmArticulos())
            {
                frm.ShowDialog(this);
            }
        }

        private void aperturaDeCajaTopStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCajasMvto frm = new frmCajasMvto();
            frm.ShowDialog();
        }

        private void cajaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCajas frm = new frmCajas();
            frm.ShowDialog();
        }

        private void puntoDeVentaToolStripMenuItem_Click(object sender, EventArgs e)
        {
 
        }
    }
}
