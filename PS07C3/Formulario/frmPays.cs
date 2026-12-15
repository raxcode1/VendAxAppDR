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

namespace PS07C3
{
    public partial class frmPays : Form
    {
        public frmPays(string subtotal, string impuesto, string total)
        {
            InitializeComponent();
            AplicarEstilosModernos();

            _subtotal = subtotal;
            _impuesto = impuesto;
            _total = total;
        }

        string input = string.Empty;

        string _subtotal;
        string _impuesto;
        string _total;

        public bool EPago;
        public bool EfectivoCard;  // agregado

        public string vtaSubtotal;
        public string vtaImpuesto;
        public string vtaTotal;
        public string vtaPago;
        public string vtaDevuelta;
        public string vtaMetodoPago;

        // ===== MOVER VENTANA =====
        [DllImport("user32.dll")]
        public static extern void ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern void SendMessage(IntPtr hWnd, int wMsg, int wParam, int lParam);

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;



        private void frmPays_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;

            lblSubTotal.Text = _subtotal;
            lblImpuesto.Text = _impuesto;
            lblTotalPagar.Text = _total;

            this.Text = "VendAxAppDR - Cobro";
            btnSalir.Text = "Salir";
            btnSalir.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            button1.Visible = false;
            txtPago.ReadOnly = true;   // se escribe con el teclado de la pantalla o el fisico
            txtPago.BackColor = Color.White;
            MarcarMetodo();

            EfectivoCard = false; // agregado
        }

        private void frmPays_KeyDown(object sender, KeyEventArgs e)
        {
            // Las teclas se atienden en ProcessCmdKey
        }

        // Se atiende aqui y no en KeyDown: con un boton enfocado, Enter nunca llega a KeyDown.
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Back: btnBack.PerformClick(); return true;
                case Keys.Enter: btnVender.PerformClick(); return true;
                case Keys.Escape: btnSalir.PerformClick(); return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // Digitos por caracter: sirve para teclado fisico, numerico, tactil y remoto
        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            if (e.KeyChar >= '0' && e.KeyChar <= '9') { AgregarNumero(e.KeyChar.ToString()); e.Handled = true; }
            else if (e.KeyChar == '.' || e.KeyChar == ',') { AgregarNumero("."); e.Handled = true; }
            base.OnKeyPress(e);
        }

        private void MarcarMetodo()
        {
            btnCash.Text = EfectivoCard ? "Efectivo" : "✓ Efectivo";
            btnCard.Text = EfectivoCard ? "✓ Tarjeta" : "Tarjeta";
        }

        private void txtPago_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtPago_Leave(object sender, EventArgs e)
        {

        }

        private void btnCero_Click(object sender, EventArgs e)
        {
            AgregarNumero("0");
        }

        private void btnPunto_Click(object sender, EventArgs e)
        {
            AgregarNumero(".");
        }

        private void btnUno_Click(object sender, EventArgs e)
        {
            AgregarNumero("1");
        }

        private void btnDos_Click(object sender, EventArgs e)
        {
            AgregarNumero("2");

        }

        private void btnTres_Click(object sender, EventArgs e)
        {
            AgregarNumero("3");

        }

        private void btnCuatro_Click(object sender, EventArgs e)
        {
            AgregarNumero("4");

        }

        private void btnCinco_Click(object sender, EventArgs e)
        {
            AgregarNumero("5");

        }

        private void btnSeis_Click(object sender, EventArgs e)
        {
            AgregarNumero("6");

        }

        private void btnSiete_Click(object sender, EventArgs e)
        {
            AgregarNumero("7");

        }

        private void btnOcho_Click(object sender, EventArgs e)
        {
            AgregarNumero("8");

        }

        private void btnNueve_Click(object sender, EventArgs e)
        {
            AgregarNumero("9");

        }

        private void btnVender_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtPago.Text))
            {
                EPago = false;

                double pago = Convert.ToDouble(txtPago.Text);
                double Total_a_pagar = Convert.ToDouble(lblTotalPagar.Text);

                if (pago < Total_a_pagar)
                {
                    MessageBox.Show(this, "El monto recibido es menor que el total a pagar.", "POSS",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                lblDevuelta.Text = (pago - Total_a_pagar).ToString("N2");

                // Confirma el pago y regresa a la pantalla de venta
                EPago = true;
                vtaMetodoPago = EfectivoCard ? "Tarjeta" : "Efectivo";
                vtaPago = txtPago.Text;
                vtaDevuelta = (pago - Total_a_pagar).ToString("F2");
                this.Close();
            }

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            // Salir cancela el cobro; solo "Pagar" lo confirma
            EPago = false;
            vtaMetodoPago = "";
            vtaDevuelta = string.Empty;
            vtaPago = string.Empty;
            this.Close();
        }

        private void btnCash_Click(object sender, EventArgs e)
        {
            vtaMetodoPago = "Efectivo";
            EfectivoCard = false; // agregado
            MarcarMetodo();
        }

        private void btnCard_Click(object sender, EventArgs e)
        {
            // COLOCAR AQUI API D VISA / MASTERCARD
            EfectivoCard = true; // agregado
            vtaMetodoPago = "Tarjeta";
            MarcarMetodo();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (input.Length > 0)
            {
                input = input.Remove(input.Length - 1, 1); // quitamos el ultimo caracter
                txtPago.Text = input;  // actualizamos el textbox1
            }
        }

        private void AgregarNumero(string numero)
        {
            if (numero == "." && input.Contains(".")) return;
            if (input.Length >= 12) return;
            if (numero == "." && input.Length == 0) input = "0";
            input += numero; // pegamos el numero al final
            txtPago.Text = input; // mostramos en la pantalla lo que llevamos
        }





        #region

        private void AplicarEstilosModernos()
        {
            // =============================
            // FORM
            // =============================
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // =============================
            // LABELS VALORES (derecha)
            // =============================
            EstiloCaja(lblSubTotal);
            EstiloCaja(lblDescuento);
            EstiloCaja(lblImpuesto);
            EstiloCaja(lblOtros);
            EstiloCaja(lblTotalPagar, true);
            EstiloCaja(lblDevuelta, false, true);

            // =============================
            // LABELS TITULOS
            // =============================
            EstiloTitulo(label2);
            EstiloTitulo(label3);
            EstiloTitulo(label4);
            EstiloTitulo(label5);
            EstiloTitulo(label6);
            EstiloTitulo(label7);
            EstiloTitulo(label8);

            // =============================
            // HEADER
            // =============================
            label1.BackColor = Color.FromArgb(30, 144, 255);
            label1.ForeColor = Color.White;
            label1.Font = new Font("Segoe UI", 14, FontStyle.Bold);

            label9.BackColor = Color.FromArgb(30, 144, 255);

            // =============================
            // TEXTBOX
            // =============================
            txtPago.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            txtPago.BorderStyle = BorderStyle.FixedSingle;

            // =============================
            // BOTONES NUMERICOS
            // =============================
            foreach (Control c in this.Controls)
            {
                if (c is Button btn)
                {
                    EstiloBotonGeneral(btn);
                }
            }

            // BOTON PAGAR
            btnVender.BackColor = Color.FromArgb(40, 167, 69);
            btnVender.ForeColor = Color.White;
            btnVender.FlatStyle = FlatStyle.Flat;
            btnVender.FlatAppearance.BorderSize = 0;

            // BOTONES DE PAGO
            btnCash.BackColor = Color.FromArgb(0, 123, 255);
            btnCash.ForeColor = Color.White;

            btnCard.BackColor = Color.FromArgb(108, 117, 125);
            btnCard.ForeColor = Color.White;

            // BOTON SALIR
            btnSalir.BackColor = Color.FromArgb(220, 53, 69);
            btnSalir.ForeColor = Color.White;

            // BOTON BORRAR
            btnBack.BackColor = Color.FromArgb(255, 193, 7);
            btnBack.ForeColor = Color.Black;
        }

        private void EstiloCaja(Label lbl, bool destacado = false, bool negativo = false)
        {
            lbl.BackColor = Color.White;
            lbl.ForeColor = negativo ? Color.Red : Color.Black;
            lbl.Font = new Font("Segoe UI", destacado ? 14 : 12, FontStyle.Bold);
            lbl.BorderStyle = BorderStyle.FixedSingle;
            lbl.TextAlign = ContentAlignment.MiddleRight;
        }

        private void EstiloTitulo(Label lbl)
        {
            lbl.BackColor = Color.FromArgb(230, 230, 230);
            lbl.ForeColor = Color.Black;
            lbl.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        }

        private void EstiloBoton_General(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            btn.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        }

        private void EstiloBotonGeneral(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;

            btn.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            // 🎯 SOLO BOTONES NUMÉRICOS
            if (btn.Text.All(char.IsDigit) || btn.Text == ".")
            {
                btn.BackColor = Color.LightGray;
                btn.ForeColor = Color.Black;

                // Hover
                btn.MouseEnter += (s, e) =>
                {
                    btn.BackColor = Color.LightSlateGray;
                };

                btn.MouseLeave += (s, e) =>
                {
                    btn.BackColor = Color.LightGray;
                };

                // Click efecto
                btn.MouseDown += (s, e) =>
                {
                    btn.BackColor = Color.LightSlateGray;
                };

                btn.MouseUp += (s, e) =>
                {
                    btn.BackColor = Color.LightGray;
                };
            }
        }
        #endregion
    }
}
