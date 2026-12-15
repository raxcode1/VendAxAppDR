using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PS07C3
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.DoubleBuffered = true; // evita parpadeo al pintar el degradado
        }

        Boolean ExisteData;
        string _storedPassword = string.Empty;

        private void frmLogin_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true; // ACTIVA LAS TECLAS DE FUNCIONES
            this.Text = "VendAxAppDR - Entrada";
            ExisteData = false;

            AplicarEstiloWeb();

            ActualizarReloj();
            tmrReloj.Start();
        }

        private void frmLogin_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Application.Exit();
            }
        }

        private void txtUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (txtUsuario.Text.Trim() != string.Empty)
                {
                    txtPassword.Focus();
                }
            }
        }

        private void txtUsuario_Leave(object sender, EventArgs e)
        {
            if (txtUsuario.Text.Trim() != string.Empty)
            {
                getUser(txtUsuario.Text.Trim());
            }
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (txtPassword.Text.Trim() != string.Empty)
                {
                    btnEnter.PerformClick();
                }
            }
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            var user = txtUsuario.Text.Trim();
            var pass = txtPassword.Text;

            if (string.IsNullOrEmpty(user))
            {
                MessageBox.Show("Ingrese el usuario.", "Faltan datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtUsuario.Focus();
                return;
            }

            if (string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Ingrese la contraseña.", "Faltan datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtPassword.Focus();
                return;
            }

            // Ensure we have loaded user data before validating password.
            if (!ExisteData)
            {
                getUser(user);
            }

            if (!ExisteData)
            {
                MessageBox.Show("Usuario no encontrado o inactivo.", "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Simple plaintext check; update if you store hashed passwords.
            if (_storedPassword == pass)
            {
                using (frmMenu frm = new frmMenu())
                {
                    this.Hide();
                    frm.ShowDialog();
                }

                // Al cerrar sesión se vuelve al login con la contraseña limpia
                txtPassword.Clear();
                this.Show();
                txtPassword.Focus();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.", "Acceso denegado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void getUser(string username)
        {
            // Limpia los datos del usuario anterior: si se cambia el usuario y el
            // nuevo no existe, no debe quedar validando contra la clave del anterior.
            ExisteData = false;
            _storedPassword = string.Empty;

            LoginController controlador = new LoginController(cnn.db);
            LoginModel _usuario = controlador.GetUser(username);

            if (_usuario != null)
            {
                // store the password returned from the DB for verification
                _storedPassword = _usuario.Clave ?? string.Empty;
                cnn.miSucursal = _usuario.Sucursal;
                cnn.miUsuario = _usuario.Users;
                cnn.miIdUsuario = _usuario.IdUsers;
                cnn.miIdCaja = _usuario.IdCaja;
                cnn.miCaja = _usuario.IdCaja;
                cnn.miNombre = _usuario.Nombre;
                // mark that user exists; still try to fetch company info
                ExisteData = true;

                InfoCiaModel infoEmpresa = controlador.BuscarInfoCia();

                if (infoEmpresa != null)
                {
                    cnn.miRnc = infoEmpresa.Rnc;
                    cnn.miRNCnombre = infoEmpresa.Cianombre;
                    cnn.miDireccion = infoEmpresa.Direction;
                    cnn.miTelefono = infoEmpresa.Telefono;
                    cnn.miCorreo = infoEmpresa.Correo;
                    cnn.miCteContado = infoEmpresa.ClienteContado;
                }
            }
        }

        private void tmrReloj_Tick(object sender, EventArgs e)
        {
            ActualizarReloj();
        }

        private void ActualizarReloj()
        {
            DateTime ahora = DateTime.Now;
            lblFecha.Text = ahora.ToString("dd/MM/yyyy");
            lblHora.Text = ahora.ToString("hh:mm:ss tt");
        }

        private void lblVer_Click(object sender, EventArgs e)
        {
            // Alterna mostrar / ocultar la contraseña (como el "ojito" de las páginas web)
            txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;
            lblVer.Text = txtPassword.UseSystemPasswordChar ? "Mostrar" : "Ocultar";
            txtPassword.Focus();
            txtPassword.SelectionStart = txtPassword.TextLength;
        }

        #region Estilo web

        // Paleta (inspirada en Tailwind CSS)
        private static readonly Color ColorPrimario    = Color.FromArgb(37, 99, 235);   // azul
        private static readonly Color ColorSecundario  = Color.FromArgb(124, 58, 237);  // violeta
        private static readonly Color ColorFondoInput  = Color.FromArgb(248, 250, 252);
        private static readonly Color ColorBordeInput  = Color.FromArgb(203, 213, 225);
        private static readonly Color ColorTextoInput  = Color.FromArgb(15, 23, 42);
        private static readonly Color ColorBotonClaro  = Color.FromArgb(241, 245, 249);
        private static readonly Color ColorTextoSuave  = Color.FromArgb(71, 85, 105);

        private const int RadioCard = 20;
        private const int RadioInput = 10;

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;
        private const int EM_SETCUEBANNER = 0x1501;
        private const int CS_DROPSHADOW = 0x20000;
        private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
        private const int DWMWCP_ROUND = 2;

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

        /// <summary>Sombra de ventana (la ventana no tiene borde de Windows).</summary>
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= CS_DROPSHADOW;
                return cp;
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            // Esquinas redondeadas nativas en Windows 11 (en Windows 10 se ignora).
            try
            {
                int preferencia = DWMWCP_ROUND;
                DwmSetWindowAttribute(this.Handle, DWMWA_WINDOW_CORNER_PREFERENCE, ref preferencia, sizeof(int));
            }
            catch (DllNotFoundException) { }
            catch (EntryPointNotFoundException) { }
        }

        /// <summary>Fondo degradado + sombra suave detrás de la tarjeta.</summary>
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (ClientRectangle.Width == 0 || ClientRectangle.Height == 0) return;

            using (LinearGradientBrush fondo = new LinearGradientBrush(ClientRectangle, ColorPrimario, ColorSecundario, 45f))
            {
                e.Graphics.FillRectangle(fondo, ClientRectangle);
            }

            Estilo.DibujarSombra(e.Graphics, pnlCard.Bounds, RadioCard);
        }

        private void AplicarEstiloWeb()
        {
            // Tarjeta blanca con esquinas redondeadas
            Estilo.Redondear(pnlCard, RadioCard);
            pnlCard.Resize += (s, e) => { Estilo.Redondear(pnlCard, RadioCard); this.Invalidate(); };

            // Campos de texto tipo web
            ConfigurarInput(pnlUsuario, txtUsuario, "Escribe tu usuario");
            ConfigurarInput(pnlPassword, txtPassword, "Escribe tu contraseña");

            // Botones (reutiliza Estilo.Botons de Clases\Diseno.cs)
            Estilo.Botons.EstiloBoton(btnEnter, ColorPrimario, Color.White, 1);
            btnEnter.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            Estilo.Botons.EstiloBoton(btnExit, ColorBotonClaro, ColorTextoSuave, 0);
            btnExit.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            // Permite mover la ventana arrastrando el fondo (no tiene barra de título)
            this.MouseDown += MoverVentana;
            lblFecha.MouseDown += MoverVentana;
            lblHora.MouseDown += MoverVentana;

            txtUsuario.Select();
        }

        private void ConfigurarInput(Panel contenedor, TextBox txt, string placeholder)
        {
            // El panel toma el color de la tarjeta; el "input" se dibuja en Paint
            contenedor.BackColor = pnlCard.BackColor;
            contenedor.Cursor = Cursors.IBeam;
            txt.ForeColor = ColorTextoInput;
            PintarInterior(contenedor, ColorFondoInput);

            contenedor.Click += (s, e) => txt.Focus();
            contenedor.Paint += (s, e) => DibujarInput(e.Graphics, contenedor, txt.Focused);

            // Estado :focus como en CSS
            txt.Enter += (s, e) => { PintarInterior(contenedor, Color.White); contenedor.Invalidate(); };
            txt.Leave += (s, e) => { PintarInterior(contenedor, ColorFondoInput); contenedor.Invalidate(); };

            // Placeholder (equivale al atributo placeholder de HTML)
            SendMessage(txt.Handle, EM_SETCUEBANNER, (IntPtr)1, placeholder);
        }

        /// <summary>Cambia el fondo de los controles dentro del input (TextBox, "Mostrar").</summary>
        private static void PintarInterior(Panel contenedor, Color color)
        {
            foreach (Control c in contenedor.Controls)
            {
                c.BackColor = color;
            }
        }

        private void DibujarInput(Graphics g, Panel contenedor, bool enfocado)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(1, 1, contenedor.Width - 3, contenedor.Height - 3);
            Color relleno = enfocado ? Color.White : ColorFondoInput;
            Color borde = enfocado ? ColorPrimario : ColorBordeInput;
            float grosor = enfocado ? 2f : 1f;

            using (GraphicsPath ruta = Estilo.RutaRedondeada(rect, RadioInput))
            using (SolidBrush brocha = new SolidBrush(relleno))
            using (Pen lapiz = new Pen(borde, grosor))
            {
                g.FillPath(brocha, ruta);
                g.DrawPath(lapiz, ruta);
            }
        }

        private void MoverVentana(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, (IntPtr)HTCAPTION, IntPtr.Zero);
            }
        }

        #endregion
    }
}
