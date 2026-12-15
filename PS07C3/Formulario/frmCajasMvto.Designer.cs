namespace PS07C3
{
    partial class frmCajasMvto
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.btnMinimizar = new System.Windows.Forms.Button();
            this.btnMaximizar = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnBorrar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtSucursal = new System.Windows.Forms.TextBox();
            this.btnSucursal = new System.Windows.Forms.Button();
            this.lblSucursal = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtCaja = new System.Windows.Forms.TextBox();
            this.btnCaja = new System.Windows.Forms.Button();
            this.lblCaja = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtCajero = new System.Windows.Forms.TextBox();
            this.btnCajero = new System.Windows.Forms.Button();
            this.lblCajero = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtTurno = new System.Windows.Forms.TextBox();
            this.btnTurno = new System.Windows.Forms.Button();
            this.lblTurno = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtFechaApertura = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtFechaCierre = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtMontoApertura = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtMontoCierre = new System.Windows.Forms.TextBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.Controls.Add(this.lblTitulo);
            this.panelHeader.Controls.Add(this.btnMinimizar);
            this.panelHeader.Controls.Add(this.btnMaximizar);
            this.panelHeader.Controls.Add(this.btnCerrar);
            this.panelHeader.Controls.Add(this.btnGuardar);
            this.panelHeader.Controls.Add(this.btnLimpiar);
            this.panelHeader.Controls.Add(this.btnBorrar);
            this.panelHeader.Controls.Add(this.btnSalir);
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1000, 124);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitulo
            // 
            this.lblTitulo.BackColor = System.Drawing.Color.CornflowerBlue;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(16, 20);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(440, 56);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Movtos de Cajas";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnMinimizar
            // 
            this.btnMinimizar.Location = new System.Drawing.Point(864, 4);
            this.btnMinimizar.Name = "btnMinimizar";
            this.btnMinimizar.Size = new System.Drawing.Size(40, 32);
            this.btnMinimizar.TabIndex = 20;
            this.btnMinimizar.TabStop = false;
            this.btnMinimizar.Text = "_";
            this.btnMinimizar.UseVisualStyleBackColor = true;
            // 
            // btnMaximizar
            // 
            this.btnMaximizar.Location = new System.Drawing.Point(908, 4);
            this.btnMaximizar.Name = "btnMaximizar";
            this.btnMaximizar.Size = new System.Drawing.Size(40, 32);
            this.btnMaximizar.TabIndex = 21;
            this.btnMaximizar.TabStop = false;
            this.btnMaximizar.Text = "[]";
            this.btnMaximizar.UseVisualStyleBackColor = true;
            // 
            // btnCerrar
            // 
            this.btnCerrar.Location = new System.Drawing.Point(952, 4);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(40, 32);
            this.btnCerrar.TabIndex = 22;
            this.btnCerrar.TabStop = false;
            this.btnCerrar.Text = "X";
            this.btnCerrar.UseVisualStyleBackColor = true;
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(472, 44);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(120, 72);
            this.btnGuardar.TabIndex = 8;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(600, 44);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(120, 72);
            this.btnLimpiar.TabIndex = 9;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnBorrar
            // 
            this.btnBorrar.Location = new System.Drawing.Point(728, 44);
            this.btnBorrar.Name = "btnBorrar";
            this.btnBorrar.Size = new System.Drawing.Size(120, 72);
            this.btnBorrar.TabIndex = 10;
            this.btnBorrar.Text = "Borrar";
            this.btnBorrar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnBorrar.UseVisualStyleBackColor = true;
            this.btnBorrar.Click += new System.EventHandler(this.btnBorrar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(856, 44);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(120, 72);
            this.btnSalir.TabIndex = 11;
            this.btnSalir.Text = "Salir";
            this.btnSalir.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Khaki;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(16, 144);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(220, 28);
            this.label1.TabIndex = 40;
            this.label1.Text = "Digita Numero de Sucursal";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSucursal
            // 
            this.txtSucursal.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSucursal.Location = new System.Drawing.Point(244, 144);
            this.txtSucursal.MaxLength = 3;
            this.txtSucursal.Name = "txtSucursal";
            this.txtSucursal.Size = new System.Drawing.Size(160, 30);
            this.txtSucursal.TabIndex = 1;
            this.txtSucursal.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSucursal_KeyPress);
            this.txtSucursal.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSucursal_KeyDown);
            this.txtSucursal.Leave += new System.EventHandler(this.txtSucursal_Leave);
            // 
            // btnSucursal
            // 
            this.btnSucursal.Location = new System.Drawing.Point(410, 144);
            this.btnSucursal.Name = "btnSucursal";
            this.btnSucursal.Size = new System.Drawing.Size(40, 30);
            this.btnSucursal.TabIndex = 50;
            this.btnSucursal.TabStop = false;
            this.btnSucursal.Text = "...";
            this.btnSucursal.UseVisualStyleBackColor = true;
            this.btnSucursal.Click += new System.EventHandler(this.btnSucursal_Click);
            // 
            // lblSucursal
            // 
            this.lblSucursal.BackColor = System.Drawing.Color.Khaki;
            this.lblSucursal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblSucursal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSucursal.Location = new System.Drawing.Point(458, 144);
            this.lblSucursal.Name = "lblSucursal";
            this.lblSucursal.Size = new System.Drawing.Size(518, 30);
            this.lblSucursal.TabIndex = 70;
            this.lblSucursal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Khaki;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(16, 184);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(220, 28);
            this.label2.TabIndex = 41;
            this.label2.Text = "Digita Numero de Caja";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtCaja
            // 
            this.txtCaja.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCaja.Location = new System.Drawing.Point(244, 184);
            this.txtCaja.MaxLength = 2;
            this.txtCaja.Name = "txtCaja";
            this.txtCaja.Size = new System.Drawing.Size(160, 30);
            this.txtCaja.TabIndex = 2;
            this.txtCaja.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCaja_KeyPress);
            this.txtCaja.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCaja_KeyDown);
            this.txtCaja.Leave += new System.EventHandler(this.txtCaja_Leave);
            // 
            // btnCaja
            // 
            this.btnCaja.Location = new System.Drawing.Point(410, 184);
            this.btnCaja.Name = "btnCaja";
            this.btnCaja.Size = new System.Drawing.Size(40, 30);
            this.btnCaja.TabIndex = 51;
            this.btnCaja.TabStop = false;
            this.btnCaja.Text = "...";
            this.btnCaja.UseVisualStyleBackColor = true;
            this.btnCaja.Click += new System.EventHandler(this.btnCaja_Click);
            // 
            // lblCaja
            // 
            this.lblCaja.BackColor = System.Drawing.Color.Khaki;
            this.lblCaja.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblCaja.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCaja.Location = new System.Drawing.Point(458, 184);
            this.lblCaja.Name = "lblCaja";
            this.lblCaja.Size = new System.Drawing.Size(518, 30);
            this.lblCaja.TabIndex = 71;
            this.lblCaja.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Khaki;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(16, 224);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(220, 28);
            this.label3.TabIndex = 42;
            this.label3.Text = "Cajero";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtCajero
            // 
            this.txtCajero.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCajero.Location = new System.Drawing.Point(244, 224);
            this.txtCajero.MaxLength = 6;
            this.txtCajero.Name = "txtCajero";
            this.txtCajero.Size = new System.Drawing.Size(160, 30);
            this.txtCajero.TabIndex = 3;
            this.txtCajero.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCajero_KeyPress);
            this.txtCajero.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCajero_KeyDown);
            this.txtCajero.Leave += new System.EventHandler(this.txtCajero_Leave);
            // 
            // btnCajero
            // 
            this.btnCajero.Location = new System.Drawing.Point(410, 224);
            this.btnCajero.Name = "btnCajero";
            this.btnCajero.Size = new System.Drawing.Size(40, 30);
            this.btnCajero.TabIndex = 52;
            this.btnCajero.TabStop = false;
            this.btnCajero.Text = "...";
            this.btnCajero.UseVisualStyleBackColor = true;
            this.btnCajero.Click += new System.EventHandler(this.btnCajero_Click);
            // 
            // lblCajero
            // 
            this.lblCajero.BackColor = System.Drawing.Color.Khaki;
            this.lblCajero.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblCajero.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCajero.Location = new System.Drawing.Point(458, 224);
            this.lblCajero.Name = "lblCajero";
            this.lblCajero.Size = new System.Drawing.Size(518, 30);
            this.lblCajero.TabIndex = 72;
            this.lblCajero.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Khaki;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(16, 264);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(220, 28);
            this.label4.TabIndex = 43;
            this.label4.Text = "Turno";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTurno
            // 
            this.txtTurno.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTurno.Location = new System.Drawing.Point(244, 264);
            this.txtTurno.MaxLength = 2;
            this.txtTurno.Name = "txtTurno";
            this.txtTurno.Size = new System.Drawing.Size(160, 30);
            this.txtTurno.TabIndex = 4;
            this.txtTurno.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTurno_KeyPress);
            this.txtTurno.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTurno_KeyDown);
            this.txtTurno.Leave += new System.EventHandler(this.txtTurno_Leave);
            // 
            // btnTurno
            // 
            this.btnTurno.Location = new System.Drawing.Point(410, 264);
            this.btnTurno.Name = "btnTurno";
            this.btnTurno.Size = new System.Drawing.Size(40, 30);
            this.btnTurno.TabIndex = 53;
            this.btnTurno.TabStop = false;
            this.btnTurno.Text = "...";
            this.btnTurno.UseVisualStyleBackColor = true;
            this.btnTurno.Click += new System.EventHandler(this.btnTurno_Click);
            // 
            // lblTurno
            // 
            this.lblTurno.BackColor = System.Drawing.Color.Khaki;
            this.lblTurno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTurno.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTurno.Location = new System.Drawing.Point(458, 264);
            this.lblTurno.Name = "lblTurno";
            this.lblTurno.Size = new System.Drawing.Size(518, 30);
            this.lblTurno.TabIndex = 73;
            this.lblTurno.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Khaki;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(16, 304);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(220, 28);
            this.label5.TabIndex = 44;
            this.label5.Text = "Fecha Apertura de Caja";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtFechaApertura
            // 
            this.txtFechaApertura.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtFechaApertura.Location = new System.Drawing.Point(244, 304);
            this.txtFechaApertura.MaxLength = 16;
            this.txtFechaApertura.Name = "txtFechaApertura";
            this.txtFechaApertura.Size = new System.Drawing.Size(200, 30);
            this.txtFechaApertura.TabIndex = 5;
            this.txtFechaApertura.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFechaApertura_KeyPress);
            this.txtFechaApertura.Leave += new System.EventHandler(this.txtFechaApertura_Leave);
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.Khaki;
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label6.Location = new System.Drawing.Point(16, 344);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(220, 28);
            this.label6.TabIndex = 45;
            this.label6.Text = "Fecha Cierre de Caja";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtFechaCierre
            // 
            this.txtFechaCierre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtFechaCierre.Location = new System.Drawing.Point(244, 344);
            this.txtFechaCierre.MaxLength = 16;
            this.txtFechaCierre.Name = "txtFechaCierre";
            this.txtFechaCierre.Size = new System.Drawing.Size(200, 30);
            this.txtFechaCierre.TabIndex = 6;
            this.txtFechaCierre.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFechaCierre_KeyPress);
            this.txtFechaCierre.Leave += new System.EventHandler(this.txtFechaCierre_Leave);
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.Khaki;
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label7.Location = new System.Drawing.Point(16, 384);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(220, 28);
            this.label7.TabIndex = 46;
            this.label7.Text = "Monto Apertura de Caja";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtMontoApertura
            // 
            this.txtMontoApertura.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtMontoApertura.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMontoApertura.Location = new System.Drawing.Point(244, 384);
            this.txtMontoApertura.MaxLength = 15;
            this.txtMontoApertura.Name = "txtMontoApertura";
            this.txtMontoApertura.Size = new System.Drawing.Size(200, 30);
            this.txtMontoApertura.TabIndex = 7;
            this.txtMontoApertura.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMontoApertura_KeyPress);
            this.txtMontoApertura.Leave += new System.EventHandler(this.txtMontoApertura_Leave);
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.Khaki;
            this.label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label8.Location = new System.Drawing.Point(16, 424);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(220, 28);
            this.label8.TabIndex = 47;
            this.label8.Text = "Monto Cierre de Caja";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtMontoCierre
            // 
            this.txtMontoCierre.BackColor = System.Drawing.Color.Khaki;
            this.txtMontoCierre.ReadOnly = true;
            this.txtMontoCierre.TabStop = false;
            this.txtMontoCierre.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtMontoCierre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMontoCierre.Location = new System.Drawing.Point(244, 424);
            this.txtMontoCierre.MaxLength = 15;
            this.txtMontoCierre.Name = "txtMontoCierre";
            this.txtMontoCierre.Size = new System.Drawing.Size(200, 30);
            this.txtMontoCierre.TabIndex = 60;
            // 
            // lblEstado
            // 
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblEstado.ForeColor = System.Drawing.Color.FromArgb(0, 102, 180);
            this.lblEstado.Location = new System.Drawing.Point(458, 304);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(518, 30);
            this.lblEstado.TabIndex = 80;
            this.lblEstado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // frmCajasMvto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 474);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtSucursal);
            this.Controls.Add(this.btnSucursal);
            this.Controls.Add(this.lblSucursal);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtCaja);
            this.Controls.Add(this.btnCaja);
            this.Controls.Add(this.lblCaja);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtCajero);
            this.Controls.Add(this.btnCajero);
            this.Controls.Add(this.lblCajero);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtTurno);
            this.Controls.Add(this.btnTurno);
            this.Controls.Add(this.lblTurno);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtFechaApertura);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtFechaCierre);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtMontoApertura);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtMontoCierre);
            this.Controls.Add(this.lblEstado);
            this.Name = "frmCajasMvto";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmCajasMvto";
            this.Load += new System.EventHandler(this.frmCajasMvto_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmCajasMvto_KeyDown);
            this.Resize += new System.EventHandler(this.frmCajasMvto_Resize);
            this.panelHeader.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Button btnMinimizar;
        private System.Windows.Forms.Button btnMaximizar;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnBorrar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSucursal;
        private System.Windows.Forms.Button btnSucursal;
        private System.Windows.Forms.Label lblSucursal;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtCaja;
        private System.Windows.Forms.Button btnCaja;
        private System.Windows.Forms.Label lblCaja;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtCajero;
        private System.Windows.Forms.Button btnCajero;
        private System.Windows.Forms.Label lblCajero;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtTurno;
        private System.Windows.Forms.Button btnTurno;
        private System.Windows.Forms.Label lblTurno;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtFechaApertura;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtFechaCierre;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtMontoApertura;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtMontoCierre;
        private System.Windows.Forms.Label lblEstado;
    }
}
