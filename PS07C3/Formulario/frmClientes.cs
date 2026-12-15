using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static PS07C3.Estilo;
using static PS07C3.tabCtrl;

namespace PS07C3
{
    public partial class frmClientes : Form
    {
        public frmClientes()
        {
            InitializeComponent();
            Propiedades_DataGridView();
            ConectarEventos();
            InicializaUI();
        }

        bool ExisteData;

        [DllImport("user32.dll")]
        public static extern void ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern void SendMessage(IntPtr hWnd, int wMsg, int wParam, int lParam);

        // Eventos que el diseñador no tiene enlazados
        private void ConectarEventos()
        {
            txtNombre.KeyPress += txtNombre_KeyPress;
            txtCorreo.KeyPress += txtCorreo_KeyPress;
            txtCorreo.Leave += txtCorreo_Leave;
            txtDireccion.KeyPress += txtDireccion_KeyPress;
            txtDireccionEnvio.KeyPress += txtDireccionEnvio_KeyPress;
            txtSector.KeyPress += txtSector_KeyPress;
            txtCiudad.KeyDown += txtCiudad_KeyDown;
            txtCiudad.KeyPress += txtCiudad_KeyPress;
            txtCiudad.Leave += txtCiudad_Leave;
            txtTelefono.KeyPress += txtTelefono_KeyPress;
            txtTelefono.Leave += txtTelefono_Leave;
            txtMovil.KeyPress += txtMovil_KeyPress;
            txtMovil.Leave += txtMovil_Leave;
            txtTipo.KeyDown += txtTipo_KeyDown;
            txtTipo.KeyPress += txtTipo_KeyPress;
            txtTipo.Leave += txtTipo_Leave;
            btnTipo.Click += btnTipo_Click;
            btnBuscar.Click += btnBuscar_Click;
            txtDesde.KeyPress += txtDesde_KeyPress;

            // Orden de tabulacion
            Control[] orden = { txtDocumento, txtNombre, txtContacto, txtCorreo, txtDireccion,
                                txtDireccionEnvio, txtSector, txtCiudad, txtTelefono, txtMovil,
                                txtTipo, btnGuardar, btnLimpiar, btnBorrar, btnSalir };
            for (int i = 0; i < orden.Length; i++)
                orden[i].TabIndex = i;

            txtEstatus.ReadOnly = true;
            txtEstatus.TabStop = false;
            btnEstatus.Visible = false;
        }

        private void frmClientes_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        private void frmClientes_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;  // activamos las teclas de funciones
            this.Text = "Clientes";

            ExisteData = false;

            lblSecuencia.Text = Busco.BuscaUltimoNumero("1");
            txtDesde.Text = DateTime.Today.AddMonths(-1).ToString("dd/MM/yyyy");

            picCliente.Image = ImagenPorDefecto();

            Estilo.AjustarAPantalla(this);   // que el formulario quepa completo en la pantalla

            txtDocumento.Select();
        }

        // ------------------------------------------------------
        // TEXTBOX
        // ------------------------------------------------------
        private void txtDocumento_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.Avanza(e, txtNombre, txtDocumento);
        }

        private void txtDocumento_Leave(object sender, EventArgs e)
        {
            string documento = txtDocumento.Text.Trim();

            if (!string.IsNullOrEmpty(documento))
            {
                if (documento.All(char.IsDigit) && (documento.Length == 10 || documento.Length == 11))
                {
                    Buscar_Datos_Clientes(documento);
                }
                else
                {
                    MessageBox.Show("El documento debe contener entre 10 y 11 dígitos.",
                                    "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDocumento.Focus();
                }
            }
        }

        private void txtDocumento_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F4)
            {
                btnCliente.PerformClick();
            }
        }

        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.Avanza(e, txtContacto, txtNombre);
        }

        private void txtContacto_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.Avanza(e, txtCorreo, txtContacto);
        }

        private void txtCorreo_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.Avanza(e, txtDireccion, txtCorreo);
        }

        private void txtCorreo_Leave(object sender, EventArgs e)
        {
            string correo = txtCorreo.Text.Trim();

            if (string.IsNullOrEmpty(correo))
            {
                return;
            }

            if (!EsCorreoValido(correo))
            {
                MessageBox.Show("favor, ingresa un correo valido.",
                                "Correo invalido",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);

                txtCorreo.Focus();
            }
        }

        private bool EsCorreoValido(string correo)
        {
            try
            {
                var direccion = new MailAddress(correo);
                return direccion.Address == correo && direccion.Host.Contains(".");
            }
            catch
            {
                return false;
            }
        }

        private void txtDireccion_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.Avanza(e, txtSector, txtDireccion);
        }

        private void txtDireccionEnvio_KeyPress(object sender, KeyPressEventArgs e)
        {
            // la direccion de envio es opcional
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                txtTipo.Focus();
            }
        }

        private void txtSector_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.Avanza(e, txtCiudad, txtSector);
        }

        private void txtCiudad_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F4)
            {
                btnCiudad.PerformClick();
            }
        }

        private void txtCiudad_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                return;
            }
            Txt.Avanza(e, txtTelefono, txtCiudad);
        }

        private void txtCiudad_Leave(object sender, EventArgs e)
        {
            if (txtCiudad.Text.Trim() != string.Empty)
            {
                lblCiudad.Text = Busco.Ciudades(txtCiudad.Text) ?? "CIUDAD NO EXISTE";
            }
            else
            {
                lblCiudad.Text = "";
            }
        }

        private void txtTelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                return;
            }
            Txt.Avanza(e, txtMovil, txtTelefono);
        }

        private void txtTelefono_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                return;
            }

            if (!Regex.IsMatch(txtTelefono.Text, @"^\d{10}$"))
            {
                MessageBox.Show("El numero de telefono debe tener 10 dígitos.",
                                "Formato invalido",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);

                txtTelefono.Focus();
            }
        }

        private void txtMovil_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                return;
            }
            Txt.Avanza(e, txtDireccionEnvio, txtMovil);
        }

        private void txtMovil_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMovil.Text))
            {
                return;
            }

            if (!Regex.IsMatch(txtMovil.Text, @"^\d{10}$"))
            {
                MessageBox.Show("El numero de telefono debe tener 10 dígitos.",
                                "Formato invalido",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);

                txtMovil.Focus();
            }
        }

        private void txtTipo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F4)
            {
                btnTipo.PerformClick();
            }
        }

        private void txtTipo_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.Avanza(e, btnGuardar, txtTipo);
        }

        private void txtTipo_Leave(object sender, EventArgs e)
        {
            string tipo = txtTipo.Text.Trim();
            if (tipo == string.Empty)
            {
                lblTipo.Text = "";
                return;
            }

            if (tipo.Length == 1 && char.IsDigit(tipo[0]))
            {
                tipo = "0" + tipo;   // 1 -> 01
                txtTipo.Text = tipo;
            }

            lblTipo.Text = Busco.TipoCliente(tipo) ?? "TIPO NO EXISTE";
        }

        private void txtDesde_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                btnBuscar.PerformClick();
            }
        }

        // ------------------------------------------------------
        // EVENTOS CLICK
        // ------------------------------------------------------
        private void picCliente_Click(object sender, EventArgs e)
        {
            openFileDialog1.FileName = "";
            openFileDialog1.Filter = "Imagenes|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // se carga una copia para no dejar el archivo bloqueado
                    using (var img = Image.FromFile(openFileDialog1.FileName))
                    {
                        picCliente.Image = new Bitmap(img);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se pudo cargar la imagen: " + ex.Message, "POSS",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarFormulario()) // aqui pregunta si el valor del metodo es false
                return;  // sale del evento del boton

            try
            {
                if (!ExisteData)
                {
                    Registra_Datos_Clientes(txtDocumento.Text.Trim());
                }
                else
                {
                    Actualiza_Datos_Clientes(txtDocumento.Text.Trim());
                }

                MessageBox.Show("Cliente guardado correctamente.", "POSS",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar el cliente: " + ex.Message, "POSS",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            btnLimpiar.PerformClick();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            LimpiarDGV();
            txtDocumento.Focus();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (ExisteData == true)
            {
                DialogResult dialogResult = MessageBox.Show("Deseas borrar el registro?  :(", "POSS",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (dialogResult == DialogResult.Yes)
                {
                    BorrarRegistro(txtDocumento.Text.Trim());

                    LimpiarFormulario();
                    LimpiarDGV();
                    txtDocumento.Focus();
                }
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCliente_Click(object sender, EventArgs e)
        {
            using (frmVENCTE frm = new frmVENCTE())
            {
                frm.ShowDialog();

                if (frm.EData)
                {
                    txtDocumento.Text = frm.var1;
                    Buscar_Datos_Clientes(txtDocumento.Text);
                    txtNombre.Focus();
                }
            }
        }

        private void btnCiudad_Click(object sender, EventArgs e)
        {
            using (frmVENCIUDAD frm = new frmVENCIUDAD())
            {
                frm.ShowDialog();

                if (frm.EData)
                {
                    txtCiudad.Text = frm.var1;
                    lblCiudad.Text = frm.var2;
                    txtTelefono.Focus();
                }
            }
        }

        private void btnTipo_Click(object sender, EventArgs e)
        {
            using (frmVENTIPO frm = new frmVENTIPO())
            {
                frm.ShowDialog();

                if (frm.EData)
                {
                    txtTipo.Text = frm.var1;
                    lblTipo.Text = frm.var2;
                    btnGuardar.Focus();
                }
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (!ExisteData)
            {
                MessageBox.Show("Primero selecciona un cliente.", "POSS",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Buscar_Movimientos_Clientes(lblSecuencia.Text);
        }

        // Ventas.ClienteID apunta a Clientes.RecordID
        private void Buscar_Movimientos_Clientes(string _cliente)
        {
            LimpiarDGV();

            DateTime desde;
            if (!DateTime.TryParseExact(txtDesde.Text.Trim(), new[] { "dd/MM/yyyy", "d/M/yyyy" },
                                        CultureInfo.InvariantCulture, DateTimeStyles.None, out desde))
            {
                MessageBox.Show("Fecha invalida, usa el formato dd/MM/yyyy.", "POSS",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDesde.Focus();
                return;
            }

            string query = @"SELECT Fecha, Factura, Total, MetodoPago
                               FROM Ventas
                              WHERE ClienteID = TRY_CONVERT(int, @A1)
                                AND Fecha >= @A2
                           ORDER BY Fecha";

            decimal balance = 0;

            using (SqlConnection cxn = new SqlConnection(cnn.db))
            using (SqlCommand cmd = new SqlCommand(query, cxn))
            {
                cmd.Parameters.AddWithValue("@A1", _cliente);
                cmd.Parameters.AddWithValue("@A2", desde);
                cxn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        decimal total = dr["Total"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["Total"]);
                        string metodo = dr["MetodoPago"].ToString();
                        bool esCredito = metodo.IndexOf("cr", StringComparison.OrdinalIgnoreCase) >= 0;

                        decimal debito = total;
                        decimal credito = esCredito ? 0 : total;   // venta de contado se paga en el acto
                        balance += debito - credito;

                        dgv.Rows.Add(Convert.ToDateTime(dr["Fecha"]).ToString("dd/MM/yyyy"),
                                     dr["Factura"].ToString(),
                                     debito.ToString("N2"),
                                     credito.ToString("N2"),
                                     balance.ToString("N2"));
                    }
                }
            }

            if (dgv.Rows.Count == 0)
            {
                MessageBox.Show("El cliente no tiene movimientos desde esa fecha.", "POSS",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ------------------------------------------------------
        // METODOS
        // ------------------------------------------------------
        private bool ValidarFormulario()
        {
            if (string.IsNullOrEmpty(txtDocumento.Text))
            {
                MostrarMensajes("documento");
                txtDocumento.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtNombre.Text))
            {
                MostrarMensajes("nombre");
                txtNombre.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtContacto.Text))
            {
                MostrarMensajes("contacto");
                txtContacto.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtCorreo.Text))
            {
                MostrarMensajes("Correo");
                txtCorreo.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtDireccion.Text))
            {
                MostrarMensajes("direccion");
                txtDireccion.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtCiudad.Text))
            {
                MostrarMensajes("ciudad");
                txtCiudad.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtSector.Text))
            {
                MostrarMensajes("sector");
                txtSector.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtTelefono.Text))
            {
                MostrarMensajes("telefono");
                txtTelefono.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtMovil.Text))
            {
                MostrarMensajes("movil");
                txtMovil.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtTipo.Text))
            {
                MostrarMensajes("tipo de cliente");
                txtTipo.Focus();
                return false;
            }
            if (Busco.Ciudades(txtCiudad.Text) == null)
            {
                MessageBox.Show("La ciudad no existe. Presiona F4 para buscarla.", "POSS",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCiudad.Focus();
                return false;
            }
            if (Busco.TipoCliente(txtTipo.Text) == null)
            {
                MessageBox.Show("El tipo de cliente no existe. Presiona F4 para buscarlo.", "POSS",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTipo.Focus();
                return false;
            }

            return true;
        }

        private void MostrarMensajes(string _mensaje)
        {
            MessageBox.Show($"Falta {_mensaje}", "POSS", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LimpiarDGV()
        {
            this.dgv.Rows.Clear();
            this.dgv.Refresh();
        }

        private void Buscar_Datos_Clientes(string _cliente)
        {
            LimpiarFormulario();

            txtDocumento.Text = _cliente;

            using (SqlConnection cxn = new SqlConnection(cnn.db))
            {
                cxn.Open(); // abre la base de datos

                string query = @" SELECT T1.RecordID
                                        ,T1.ClienteID
                                        ,T1.Documento
                                        ,T1.Nombre
                                        ,T1.Contacto
                                        ,T1.Telefono
                                        ,T1.Correo
                                        ,T1.Movil
                                        ,T1.Direccion
                                        ,T1.DireccionEnvio
                                        ,T1.Sector
                                        ,T1.Ciudad
                                        ,T1.Activo
                                        ,T1.BalancePendiente
                                        ,T2.CiudadNombre
                                        ,T1.Foto
                                        ,T1.TipoCliente
                                        ,T3.TipoNombre
                                    FROM Clientes AS T1
                               LEFT JOIN CIUDADES     T2 ON T1.Ciudad = T2.IDCIUDAD
                               LEFT JOIN TIPOCLIENTES T3 ON T1.TipoCliente = T3.IDTIPO
                                   WHERE T1.Documento = @A1
                                     AND T1.Activo = 1";

                SqlCommand cmd = new SqlCommand(query, cxn);
                cmd.Parameters.AddWithValue("@A1", _cliente);

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        ExisteData = true;

                        lblSecuencia.Text = dr["RecordID"].ToString();
                        txtDocumento.Text = dr["Documento"].ToString();
                        txtNombre.Text = dr["Nombre"].ToString();
                        txtContacto.Text = dr["Contacto"].ToString();
                        txtCorreo.Text = dr["Correo"].ToString();
                        txtDireccion.Text = dr["Direccion"].ToString();
                        txtDireccionEnvio.Text = dr["DireccionEnvio"].ToString();
                        txtSector.Text = dr["Sector"].ToString();
                        txtCiudad.Text = dr["Ciudad"].ToString();
                        lblCiudad.Text = dr["CiudadNombre"].ToString();
                        txtTelefono.Text = dr["Telefono"].ToString();
                        txtMovil.Text = dr["Movil"].ToString();
                        txtTipo.Text = dr["TipoCliente"].ToString();
                        lblTipo.Text = dr["TipoNombre"].ToString();
                        lblBalance.Text = dr["BalancePendiente"] == DBNull.Value
                                          ? "0.00"
                                          : Convert.ToDouble(dr["BalancePendiente"]).ToString("N2");
                        txtEstatus.Text = "1";
                        lblEstatus.Text = "ACTIVO";

                        try
                        {
                            picCliente.Image = ConvertImage.ByteArrayToImage((byte[])dr["Foto"]);
                        }
                        catch
                        {
                            picCliente.Image = ImagenPorDefecto();
                        }
                    }
                }
            }
        }

        private void Registra_Datos_Clientes(string _cliente)
        {
            if (picCliente.Image == null)
                picCliente.Image = ImagenPorDefecto();

            byte[] byteArray = FotoComoBytes();

            // si el documento existia pero estaba borrado (Activo = 0) se reactiva
            if (ExisteDocumento(_cliente))
            {
                Actualiza_Datos_Clientes(_cliente);
                return;
            }

            string query = @"INSERT INTO Clientes (
                                         ClienteID
                                        ,Documento
                                        ,Nombre
                                        ,Contacto
                                        ,Telefono
                                        ,Movil
                                        ,Correo
                                        ,Direccion
                                        ,DireccionEnvio
                                        ,Activo
                                        ,BalancePendiente
                                        ,Foto
                                        ,TipoCliente
                                        ,Sector
                                        ,Ciudad )
                                 VALUES (@A1, @A2, @A3, @A4, @A5, @A6, @A7, @A8, @A9, @A10, @A11, @A12, @A13, @A14, TRY_CONVERT(int, @A15))";

            using (SqlConnection cxn = new SqlConnection(cnn.db))
            {
                cxn.Open();
                SqlCommand cmd = new SqlCommand(query, cxn);

                cmd.Parameters.AddWithValue("@A1", lblSecuencia.Text);
                cmd.Parameters.AddWithValue("@A2", txtDocumento.Text.Trim());
                cmd.Parameters.AddWithValue("@A3", txtNombre.Text.Trim());
                cmd.Parameters.AddWithValue("@A4", txtContacto.Text.Trim());
                cmd.Parameters.AddWithValue("@A5", txtTelefono.Text.Trim());
                cmd.Parameters.AddWithValue("@A6", txtMovil.Text.Trim());
                cmd.Parameters.AddWithValue("@A7", txtCorreo.Text.Trim());
                cmd.Parameters.AddWithValue("@A8", txtDireccion.Text.Trim());
                cmd.Parameters.AddWithValue("@A9", txtDireccionEnvio.Text.Trim());
                cmd.Parameters.AddWithValue("@A10", 1);
                cmd.Parameters.AddWithValue("@A11", 0);
                cmd.Parameters.Add("@A12", SqlDbType.VarBinary, -1).Value = (object)byteArray ?? DBNull.Value;
                cmd.Parameters.AddWithValue("@A13", txtTipo.Text.Trim());
                cmd.Parameters.AddWithValue("@A14", txtSector.Text.Trim());
                cmd.Parameters.AddWithValue("@A15", txtCiudad.Text.Trim());

                cmd.ExecuteNonQuery();
                cmd.Dispose();
            }

            // avanza la secuencia de clientes (SECUENCIAS.ID = 1)
            Buscar.ActualizaSecuenciaInventario("1", lblSecuencia.Text);
        }

        private void Actualiza_Datos_Clientes(string _cliente)
        {
            byte[] byteArray = FotoComoBytes();

            string query = @"UPDATE Clientes
                                SET Nombre         = @A3
                                   ,Contacto       = @A4
                                   ,Telefono       = @A5
                                   ,Movil          = @A6
                                   ,Correo         = @A7
                                   ,Direccion      = @A8
                                   ,DireccionEnvio = @A9
                                   ,Foto           = @A12
                                   ,TipoCliente    = @A13
                                   ,Sector         = @A14
                                   ,Ciudad         = TRY_CONVERT(int, @A15)
                                   ,Activo         = 1
                              WHERE Documento = @A2";

            using (SqlConnection cxn = new SqlConnection(cnn.db))
            {
                cxn.Open();
                SqlCommand cmd = new SqlCommand(query, cxn);

                cmd.Parameters.AddWithValue("@A2", _cliente);
                cmd.Parameters.AddWithValue("@A3", txtNombre.Text.Trim());
                cmd.Parameters.AddWithValue("@A4", txtContacto.Text.Trim());
                cmd.Parameters.AddWithValue("@A5", txtTelefono.Text.Trim());
                cmd.Parameters.AddWithValue("@A6", txtMovil.Text.Trim());
                cmd.Parameters.AddWithValue("@A7", txtCorreo.Text.Trim());
                cmd.Parameters.AddWithValue("@A8", txtDireccion.Text.Trim());
                cmd.Parameters.AddWithValue("@A9", txtDireccionEnvio.Text.Trim());
                cmd.Parameters.Add("@A12", SqlDbType.VarBinary, -1).Value = (object)byteArray ?? DBNull.Value;
                cmd.Parameters.AddWithValue("@A13", txtTipo.Text.Trim());
                cmd.Parameters.AddWithValue("@A14", txtSector.Text.Trim());
                cmd.Parameters.AddWithValue("@A15", txtCiudad.Text.Trim());

                cmd.ExecuteNonQuery();
                cmd.Dispose();
            }
        }

        private bool ExisteDocumento(string _documento)
        {
            using (SqlConnection cxn = new SqlConnection(cnn.db))
            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Clientes WHERE Documento = @A1", cxn))
            {
                cmd.Parameters.AddWithValue("@A1", _documento);
                cxn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private byte[] FotoComoBytes()
        {
            if (picCliente.Image == null) return null;
            try
            {
                using (var copia = new Bitmap(picCliente.Image))
                {
                    return ConvertImage.ImageToByArray(copia);
                }
            }
            catch
            {
                return null;
            }
        }

        private Image ImagenPorDefecto()
        {
            try
            {
                if (File.Exists(ruta.ImagenPorDefinicion))
                {
                    using (var img = Image.FromFile(ruta.ImagenPorDefinicion))
                        return new Bitmap(img);
                }
            }
            catch { }
            return null;
        }

        private void LimpiarFormulario()
        {
            // limpiar la grilla
            this.dgv.Rows.Clear();
            this.dgv.Refresh();

            txtDocumento.Clear();
            txtNombre.Clear();
            txtContacto.Clear();
            txtCorreo.Clear();
            txtDireccion.Clear();
            txtDireccionEnvio.Clear();
            txtCiudad.Clear();
            lblCiudad.Text = "";
            txtSector.Clear();
            txtTelefono.Clear();
            txtMovil.Clear();
            txtTipo.Clear();
            lblTipo.Text = "";
            txtEstatus.Clear();
            lblEstatus.Text = "";
            lblBalance.Text = "";

            picCliente.Image = ImagenPorDefecto();

            ExisteData = false; // inicializa variable

            lblSecuencia.Text = Busco.BuscaUltimoNumero("1");
        }

        private void BorrarRegistro(string _documento)
        {
            string queri = @"UPDATE Clientes SET Activo = 0 WHERE Documento = @A2";

            using (SqlConnection con = new SqlConnection(cnn.db))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(queri, con);
                cmd.Parameters.AddWithValue("@A2", _documento);

                cmd.ExecuteNonQuery();
                cmd.Dispose();
            }
        }

        private void Propiedades_DataGridView()
        {
            this.dgv.EnableHeadersVisualStyles = false;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.ReadOnly = true;
            this.dgv.ColumnHeadersVisible = true;
            this.dgv.RowHeadersVisible = false;

            this.dgv.Columns.Add("A", "FECHA");
            this.dgv.Columns.Add("B", "DOCUMENTO");
            this.dgv.Columns.Add("C", "DEBITO");
            this.dgv.Columns.Add("D", "CREDITO");
            this.dgv.Columns.Add("E", "BALANCE");

            DataGridViewColumn
            column = dgv.Columns[0]; column.Width = 100;
            column = dgv.Columns[1]; column.Width = 100;
            column = dgv.Columns[2]; column.Width = 100;
            column = dgv.Columns[3]; column.Width = 100;
            column = dgv.Columns[4]; column.Width = 100;

            for (int i = 2; i <= 4; i++)
                dgv.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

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

            EstiloTabControl.Aplicar(tabControl1);
            Estilo.ColorearTabs(tabControl1);

            Estilo.AplicarEstiloGrid(dgv);
            Estilo.AgregarSombra(dgv.Parent, dgv);

            Botons.EstiloBoton(btnGuardar, Colors._guardar, Color.White, 0);
            Botons.EstiloBoton(btnLimpiar, Colors._limpiar, Color.White, 0);
            Botons.EstiloBoton(btnBorrar, Colors._borrar, Color.White, 0);
            Botons.EstiloBoton(btnSalir, Colors._close, Color.White, 0);

            AsignarDrag(panelHeader);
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
