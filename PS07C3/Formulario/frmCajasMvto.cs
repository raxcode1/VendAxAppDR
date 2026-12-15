using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static PS07C3.Estilo;

namespace PS07C3
{
    // ------------------------------------------------------
    // MOVIMIENTOS DE CAJA (apertura / cierre por cajero y turno)
    // Tabla: CAJASMVTO (IDMVTO, IDSUCURSAL, IDCAJA, IDCAJERO, IDTURNO,
    //                   FECHAAPERTURA, FECHACIERRE, MONTOAPERTURA, MONTOCIERRE, ACTIVO)
    // Un movimiento con FECHACIERRE = NULL es una caja abierta.
    // ------------------------------------------------------
    public partial class frmCajasMvto : Form
    {
        public frmCajasMvto()
        {
            InitializeComponent();
            InicializaUI();
        }

        bool ExisteData;          // true = hay un movimiento abierto (UPDATE), false = nueva apertura (INSERT)
        int IdMvto;               // CAJASMVTO.IDMVTO del movimiento encontrado
        string UltimaClave = "";  // sucursal|caja|cajero de la ultima busqueda, para no repetirla

        const string FormatoFecha = "dd/MM/yyyy HH:mm";
        static readonly string[] FormatosFecha = { "dd/MM/yyyy HH:mm", "d/M/yyyy H:mm", "dd/MM/yyyy", "d/M/yyyy" };

        [DllImport("user32.dll")]
        public static extern void ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern void SendMessage(IntPtr hWnd, int wMsg, int wParam, int lParam);

        private void frmCajasMvto_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;  // activamos las teclas de funciones
            this.Text = "Movimientos de Caja";

            LimpiarFormulario();
            txtSucursal.Select();
        }

        private void frmCajasMvto_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        // ------------------------------------------------------
        // SUCURSAL
        // ------------------------------------------------------
        private void txtSucursal_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F4) btnSucursal.PerformClick();
        }

        private void txtSucursal_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!SoloDigitos(e)) return;
            Txt.Avanza(e, txtCaja, txtSucursal);
        }

        private void txtSucursal_Leave(object sender, EventArgs e)
        {
            if (txtSucursal.Text.Trim() == string.Empty)
            {
                lblSucursal.Text = "";
                return;
            }

            txtSucursal.Text = Codigo(txtSucursal.Text);
            lblSucursal.Text = NombreSucursal(txtSucursal.Text) ?? "SUCURSAL NO EXISTE";

            // la caja depende de la sucursal: se vuelve a validar
            if (txtCaja.Text.Trim() != string.Empty)
                lblCaja.Text = Buscar.Cajas(txtSucursal.Text, txtCaja.Text) ?? "CAJA NO EXISTE";

            IntentarBuscarMvto();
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
                    IntentarBuscarMvto();
                    txtCaja.Focus();
                }
            }
        }

        // ------------------------------------------------------
        // CAJA
        // ------------------------------------------------------
        private void txtCaja_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F4) btnCaja.PerformClick();
        }

        private void txtCaja_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!SoloDigitos(e)) return;
            Txt.Avanza(e, txtCajero, txtCaja);
        }

        private void txtCaja_Leave(object sender, EventArgs e)
        {
            if (txtCaja.Text.Trim() == string.Empty)
            {
                lblCaja.Text = "";
                return;
            }

            txtCaja.Text = Codigo(txtCaja.Text);
            lblCaja.Text = Buscar.Cajas(txtSucursal.Text.Trim(), txtCaja.Text) ?? "CAJA NO EXISTE";

            IntentarBuscarMvto();
        }

        private void btnCaja_Click(object sender, EventArgs e)
        {
            if (NombreSucursal(txtSucursal.Text) == null)
            {
                MessageBox.Show("Primero digita una sucursal valida.", "POSS",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtSucursal.Focus();
                return;
            }

            using (frmVENCAJAS frm = new frmVENCAJAS())
            {
                frm.Sucursal = txtSucursal.Text.Trim();
                frm.SoloActivas = true;
                frm.ShowDialog();

                if (frm.EData)
                {
                    txtCaja.Text = frm.var1;
                    lblCaja.Text = frm.var2;
                    IntentarBuscarMvto();
                    txtCajero.Focus();
                }
            }
        }

        // ------------------------------------------------------
        // CAJERO
        // ------------------------------------------------------
        private void txtCajero_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F4) btnCajero.PerformClick();
        }

        private void txtCajero_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!SoloDigitos(e)) return;
            Txt.Avanza(e, txtTurno, txtCajero);
        }

        private void txtCajero_Leave(object sender, EventArgs e)
        {
            if (txtCajero.Text.Trim() == string.Empty)
            {
                lblCajero.Text = "";
                return;
            }

            lblCajero.Text = Buscar.Cajero(txtCajero.Text.Trim()) ?? "CAJERO NO EXISTE";

            IntentarBuscarMvto();
        }

        private void btnCajero_Click(object sender, EventArgs e)
        {
            using (frmVENCAJERO frm = new frmVENCAJERO())
            {
                frm.ShowDialog();

                if (frm.EData)
                {
                    txtCajero.Text = frm.var1;
                    lblCajero.Text = frm.var2;
                    IntentarBuscarMvto();
                    txtTurno.Focus();
                }
            }
        }

        // ------------------------------------------------------
        // TURNO
        // ------------------------------------------------------
        private void txtTurno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F4) btnTurno.PerformClick();
        }

        private void txtTurno_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!SoloDigitos(e)) return;
            Txt.Avanza(e, txtFechaApertura, txtTurno);
        }

        private void txtTurno_Leave(object sender, EventArgs e)
        {
            if (txtTurno.Text.Trim() == string.Empty)
            {
                lblTurno.Text = "";
                return;
            }

            lblTurno.Text = Buscar.Turnos(txtTurno.Text.Trim()) ?? "TURNO NO EXISTE";
        }

        private void btnTurno_Click(object sender, EventArgs e)
        {
            using (frmVENTURNO frm = new frmVENTURNO())
            {
                frm.ShowDialog();

                if (frm.EData)
                {
                    txtTurno.Text = frm.var1;
                    lblTurno.Text = frm.var2;
                    txtFechaApertura.Focus();
                }
            }
        }

        // ------------------------------------------------------
        // FECHAS Y MONTOS
        // ------------------------------------------------------
        private void txtFechaApertura_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.Avanza(e, txtFechaCierre, txtFechaApertura);
        }

        private void txtFechaApertura_Leave(object sender, EventArgs e)
        {
            if (txtFechaApertura.Text.Trim() == string.Empty) return;

            DateTime fecha;
            if (!LeerFecha(txtFechaApertura.Text, out fecha))
            {
                MessageBox.Show($"Fecha invalida, usa el formato {FormatoFecha}.", "POSS",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFechaApertura.Focus();
                return;
            }

            txtFechaApertura.Text = fecha.ToString(FormatoFecha);
            CalcularMontoCierre();
        }

        private void txtFechaCierre_KeyPress(object sender, KeyPressEventArgs e)
        {
            // la fecha de cierre es opcional: vacia = la caja sigue abierta
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                txtMontoApertura.Focus();
            }
        }

        private void txtFechaCierre_Leave(object sender, EventArgs e)
        {
            if (txtFechaCierre.Text.Trim() == string.Empty)
            {
                txtMontoCierre.Clear();
                return;
            }

            DateTime fecha;
            if (!LeerFecha(txtFechaCierre.Text, out fecha))
            {
                MessageBox.Show($"Fecha invalida, usa el formato {FormatoFecha}.", "POSS",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFechaCierre.Focus();
                return;
            }

            txtFechaCierre.Text = fecha.ToString(FormatoFecha);
            CalcularMontoCierre();
        }

        private void txtMontoApertura_KeyPress(object sender, KeyPressEventArgs e)
        {
            Txt.SoloNumerosConDecimal(e, txtMontoApertura, btnGuardar);
        }

        private void txtMontoApertura_Leave(object sender, EventArgs e)
        {
            if (txtMontoApertura.Text.Trim() == string.Empty) return;

            decimal monto;
            if (!LeerMonto(txtMontoApertura.Text, out monto))
            {
                MessageBox.Show("Monto invalido.", "POSS", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMontoApertura.Focus();
                return;
            }

            txtMontoApertura.Text = monto.ToString("0.00", CultureInfo.InvariantCulture);
            CalcularMontoCierre();
        }

        // ------------------------------------------------------
        // BOTONES
        // ------------------------------------------------------
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarFormulario())
                return;

            try
            {
                if (!ExisteData)
                {
                    InsertaMvto();
                }
                else
                {
                    ActualizaMvto();
                }

                string accion = txtFechaCierre.Text.Trim() == string.Empty ? "abierta" : "cerrada";
                MessageBox.Show($"Movimiento guardado. Caja {accion}.", "POSS",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar el movimiento: " + ex.Message, "POSS",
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
            if (!ExisteData || IdMvto == 0)
            {
                MessageBox.Show("No hay un movimiento abierto para borrar.", "POSS",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult dialogResult = MessageBox.Show("Deseas borrar este movimiento de caja?", "POSS",
                                                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dialogResult == DialogResult.Yes)
            {
                try
                {
                    BorrarMvto();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al borrar el movimiento: " + ex.Message, "POSS",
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

        // ------------------------------------------------------
        // METODOS
        // ------------------------------------------------------
        private bool SoloDigitos(KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                return false;
            }
            return true;
        }

        private string Codigo(string _codigo)
        {
            _codigo = _codigo.Trim();
            return _codigo.Length == 1 ? "0" + _codigo : _codigo;   // 1 -> 01
        }

        private string NombreSucursal(string _sucursal)
        {
            if (string.IsNullOrWhiteSpace(_sucursal)) return null;
            bool found;
            return Buscar.Sucursales(_sucursal.Trim(), out found);
        }

        private bool LeerFecha(string _texto, out DateTime _fecha)
        {
            return DateTime.TryParseExact(_texto.Trim(), FormatosFecha, CultureInfo.InvariantCulture,
                                          DateTimeStyles.None, out _fecha);
        }

        private bool LeerMonto(string _texto, out decimal _monto)
        {
            string t = _texto.Trim().Replace(',', '.');
            return decimal.TryParse(t, NumberStyles.Number, CultureInfo.InvariantCulture, out _monto) && _monto >= 0;
        }

        // Al tener sucursal, caja y cajero validos se busca si el cajero tiene esa caja abierta
        private void IntentarBuscarMvto()
        {
            if (NombreSucursal(txtSucursal.Text) == null) return;
            if (Buscar.Cajas(txtSucursal.Text.Trim(), txtCaja.Text.Trim()) == null) return;
            if (Buscar.Cajero(txtCajero.Text.Trim()) == null) return;

            string clave = txtSucursal.Text.Trim() + "|" + txtCaja.Text.Trim() + "|" + txtCajero.Text.Trim();
            if (clave == UltimaClave) return;   // ya se busco, no se pisan los cambios del usuario

            UltimaClave = clave;
            BuscarMvtoCaja();
        }

        private void BuscarMvtoCaja()
        {
            ExisteData = false;
            IdMvto = 0;

            string query = @"SELECT TOP 1 M.IDMVTO, M.IDTURNO, T.NOMBRE AS TURNONOMBRE,
                                    M.FECHAAPERTURA, M.MONTOAPERTURA
                               FROM CAJASMVTO M
                          LEFT JOIN TURNOS T ON M.IDTURNO = T.IDTURNO
                              WHERE M.IDSUCURSAL = @A1
                                AND M.IDCAJA     = @A2
                                AND M.IDCAJERO   = TRY_CONVERT(int, @A3)
                                AND M.ACTIVO     = 1
                                AND M.FECHACIERRE IS NULL
                           ORDER BY M.FECHAAPERTURA DESC";

            using (SqlConnection cxn = new SqlConnection(cnn.db))
            using (SqlCommand cmd = new SqlCommand(query, cxn))
            {
                cmd.Parameters.AddWithValue("@A1", txtSucursal.Text.Trim());
                cmd.Parameters.AddWithValue("@A2", txtCaja.Text.Trim());
                cmd.Parameters.AddWithValue("@A3", txtCajero.Text.Trim());
                cxn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        ExisteData = true;
                        IdMvto = Convert.ToInt32(dr["IDMVTO"]);

                        txtTurno.Text = dr["IDTURNO"].ToString();
                        lblTurno.Text = dr["TURNONOMBRE"].ToString();
                        txtFechaApertura.Text = Convert.ToDateTime(dr["FECHAAPERTURA"]).ToString(FormatoFecha);
                        txtMontoApertura.Text = Convert.ToDecimal(dr["MONTOAPERTURA"]).ToString("0.00", CultureInfo.InvariantCulture);
                        txtFechaCierre.Clear();
                        txtMontoCierre.Clear();

                        lblEstado.ForeColor = Color.FromArgb(0, 102, 180);
                        lblEstado.Text = "CAJA ABIERTA - digita la fecha de cierre para cerrarla";
                        return;
                    }
                }
            }

            // no existe: es una nueva apertura
            string turno = Buscar.TurnoDelCajero(txtCajero.Text.Trim());
            txtTurno.Text = turno ?? "";
            lblTurno.Text = turno == null ? "" : (Buscar.Turnos(turno) ?? "");
            txtFechaApertura.Text = DateTime.Now.ToString(FormatoFecha);
            txtFechaCierre.Clear();
            txtMontoApertura.Clear();
            txtMontoCierre.Clear();

            if (CajaAbiertaPorOtroCajero())
            {
                lblEstado.ForeColor = Color.FromArgb(220, 53, 69);
                lblEstado.Text = "ESTA CAJA YA ESTA ABIERTA POR OTRO CAJERO";
            }
            else
            {
                lblEstado.ForeColor = Color.FromArgb(40, 167, 69);
                lblEstado.Text = "NUEVA APERTURA";
            }
        }

        private bool CajaAbiertaPorOtroCajero()
        {
            string query = @"SELECT COUNT(*)
                               FROM CAJASMVTO
                              WHERE IDSUCURSAL = @A1
                                AND IDCAJA     = @A2
                                AND IDCAJERO  <> TRY_CONVERT(int, @A3)
                                AND ACTIVO     = 1
                                AND FECHACIERRE IS NULL";

            using (SqlConnection cxn = new SqlConnection(cnn.db))
            using (SqlCommand cmd = new SqlCommand(query, cxn))
            {
                cmd.Parameters.AddWithValue("@A1", txtSucursal.Text.Trim());
                cmd.Parameters.AddWithValue("@A2", txtCaja.Text.Trim());
                cmd.Parameters.AddWithValue("@A3", txtCajero.Text.Trim());
                cxn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        // Monto de cierre = monto de apertura + ventas de contado de ese cajero en esa caja
        // entre la apertura y el cierre (las ventas a credito no entran en efectivo a la caja)
        private void CalcularMontoCierre()
        {
            DateTime apertura, cierre;
            decimal montoApertura;

            if (!LeerFecha(txtFechaApertura.Text, out apertura) ||
                !LeerFecha(txtFechaCierre.Text, out cierre) ||
                !LeerMonto(txtMontoApertura.Text == "" ? "0" : txtMontoApertura.Text, out montoApertura))
            {
                txtMontoCierre.Clear();
                return;
            }

            string query = @"SELECT ISNULL(SUM(Total), 0)
                               FROM Ventas
                              WHERE IDSUCURSAL = @A1
                                AND IDCAJA     = @A2
                                AND UsuarioID  = TRY_CONVERT(int, @A3)
                                AND Fecha BETWEEN @A4 AND @A5
                                AND ISNULL(Estado, '') NOT LIKE 'ANUL%'
                                AND ISNULL(MetodoPago, '') NOT LIKE '%CR%'";

            decimal ventas = 0;
            try
            {
                using (SqlConnection cxn = new SqlConnection(cnn.db))
                using (SqlCommand cmd = new SqlCommand(query, cxn))
                {
                    cmd.Parameters.AddWithValue("@A1", txtSucursal.Text.Trim());
                    cmd.Parameters.AddWithValue("@A2", txtCaja.Text.Trim());
                    cmd.Parameters.AddWithValue("@A3", txtCajero.Text.Trim());
                    cmd.Parameters.AddWithValue("@A4", apertura);
                    cmd.Parameters.AddWithValue("@A5", cierre);
                    cxn.Open();
                    ventas = Convert.ToDecimal(cmd.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                // sin las ventas el monto seria incorrecto: se deja en blanco y se avisa
                txtMontoCierre.Clear();
                MessageBox.Show("No se pudieron sumar las ventas del período: " + ex.Message, "POSS",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            txtMontoCierre.Text = (montoApertura + ventas).ToString("0.00", CultureInfo.InvariantCulture);
        }

        private bool ValidarFormulario()
        {
            if (NombreSucursal(txtSucursal.Text) == null)
            {
                MessageBox.Show("La sucursal no existe. Presiona F4 para buscarla.", "POSS",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtSucursal.Focus();
                return false;
            }
            if (Buscar.Cajas(txtSucursal.Text.Trim(), txtCaja.Text.Trim()) == null)
            {
                MessageBox.Show("La caja no existe o esta inactiva. Presiona F4 para buscarla.", "POSS",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCaja.Focus();
                return false;
            }
            if (Buscar.Cajero(txtCajero.Text.Trim()) == null)
            {
                MessageBox.Show("El cajero no existe. Presiona F4 para buscarlo.", "POSS",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCajero.Focus();
                return false;
            }
            if (Buscar.Turnos(txtTurno.Text.Trim()) == null)
            {
                MessageBox.Show("El turno no existe. Presiona F4 para buscarlo.", "POSS",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTurno.Focus();
                return false;
            }

            DateTime apertura, cierre;
            if (!LeerFecha(txtFechaApertura.Text, out apertura))
            {
                MostrarMensajes("fecha de apertura");
                txtFechaApertura.Focus();
                return false;
            }
            if (txtFechaCierre.Text.Trim() != string.Empty)
            {
                if (!LeerFecha(txtFechaCierre.Text, out cierre))
                {
                    MostrarMensajes("una fecha de cierre valida");
                    txtFechaCierre.Focus();
                    return false;
                }
                if (cierre < apertura)
                {
                    MessageBox.Show("La fecha de cierre no puede ser menor que la de apertura.", "POSS",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtFechaCierre.Focus();
                    return false;
                }
            }

            decimal monto;
            if (!LeerMonto(txtMontoApertura.Text, out monto))
            {
                MostrarMensajes("monto de apertura");
                txtMontoApertura.Focus();
                return false;
            }
            if (txtFechaCierre.Text.Trim() != string.Empty)
            {
                CalcularMontoCierre();   // se recalcula al guardar para incluir las ultimas ventas
                if (txtMontoCierre.Text.Trim() == string.Empty) return false;
            }

            if (!ExisteData && CajaAbiertaPorOtroCajero())
            {
                MessageBox.Show("Esta caja ya esta abierta por otro cajero. Debe cerrarse primero.", "POSS",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCaja.Focus();
                return false;
            }

            CalcularMontoCierre();
            return true;
        }

        private void MostrarMensajes(string _mensaje)
        {
            MessageBox.Show($"Falta {_mensaje}", "POSS", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CargarParametros(SqlCommand cmd)
        {
            DateTime apertura, cierre;
            decimal montoApertura, montoCierre;

            LeerFecha(txtFechaApertura.Text, out apertura);
            LeerMonto(txtMontoApertura.Text, out montoApertura);

            cmd.Parameters.AddWithValue("@A1", txtSucursal.Text.Trim());
            cmd.Parameters.AddWithValue("@A2", txtCaja.Text.Trim());
            cmd.Parameters.AddWithValue("@A3", Convert.ToInt32(txtCajero.Text.Trim()));
            cmd.Parameters.AddWithValue("@A4", Convert.ToInt32(txtTurno.Text.Trim()));
            cmd.Parameters.AddWithValue("@A5", apertura);
            cmd.Parameters.Add("@A6", SqlDbType.DateTime).Value =
                LeerFecha(txtFechaCierre.Text, out cierre) ? (object)cierre : DBNull.Value;
            cmd.Parameters.Add("@A7", SqlDbType.Decimal).Value = montoApertura;
            cmd.Parameters.Add("@A8", SqlDbType.Decimal).Value =
                LeerMonto(txtMontoCierre.Text, out montoCierre) && txtMontoCierre.Text != ""
                    ? (object)montoCierre : DBNull.Value;
        }

        private void InsertaMvto()
        {
            string query = @"INSERT INTO CAJASMVTO (IDSUCURSAL, IDCAJA, IDCAJERO, IDTURNO,
                                                    FECHAAPERTURA, FECHACIERRE,
                                                    MONTOAPERTURA, MONTOCIERRE, ACTIVO)
                                 VALUES (@A1, @A2, @A3, @A4, @A5, @A6, @A7, @A8, 1)";

            using (SqlConnection cxn = new SqlConnection(cnn.db))
            using (SqlCommand cmd = new SqlCommand(query, cxn))
            {
                CargarParametros(cmd);
                cxn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void ActualizaMvto()
        {
            string query = @"UPDATE CAJASMVTO
                                SET IDTURNO       = @A4
                                   ,FECHAAPERTURA = @A5
                                   ,FECHACIERRE   = @A6
                                   ,MONTOAPERTURA = @A7
                                   ,MONTOCIERRE   = @A8
                              WHERE IDMVTO = @ID";

            using (SqlConnection cxn = new SqlConnection(cnn.db))
            using (SqlCommand cmd = new SqlCommand(query, cxn))
            {
                CargarParametros(cmd);
                cmd.Parameters.AddWithValue("@ID", IdMvto);
                cxn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void BorrarMvto()
        {
            // baja logica
            string query = @"UPDATE CAJASMVTO SET ACTIVO = 0 WHERE IDMVTO = @ID";

            using (SqlConnection cxn = new SqlConnection(cnn.db))
            using (SqlCommand cmd = new SqlCommand(query, cxn))
            {
                cmd.Parameters.AddWithValue("@ID", IdMvto);
                cxn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void LimpiarFormulario()
        {
            txtSucursal.Clear();   lblSucursal.Text = "";
            txtCaja.Clear();       lblCaja.Text = "";
            txtCajero.Clear();     lblCajero.Text = "";
            txtTurno.Clear();      lblTurno.Text = "";
            txtFechaApertura.Clear();
            txtFechaCierre.Clear();
            txtMontoApertura.Clear();
            txtMontoCierre.Clear();
            lblEstado.Text = "";

            ExisteData = false;   // inicializa variables
            IdMvto = 0;
            UltimaClave = "";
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
            foreach (Label lbl in new[] { lblSucursal, lblCaja, lblCajero, lblTurno, lblEstado })
                lbl.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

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

        private void frmCajasMvto_Resize(object sender, EventArgs e)
        {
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
