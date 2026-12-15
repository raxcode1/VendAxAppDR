namespace PS07C3
{
    partial class frmMenu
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMenu));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.configuracionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.usuarioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.infociaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tipoDocumentoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sucursalesAlmToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.puntoDeVentaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aperturaDeCajaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cierreDeCajaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reporteDeVentaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.movimientosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cajaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.inventarioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.alimentosYBebidasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.consultaInventarioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.consultaPorSucursalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.categoriasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblHora = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.pnlCuerpo = new System.Windows.Forms.Panel();
            this.pnlBienvenida = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblBienvenida = new System.Windows.Forms.Label();
            this.lblIndicacion = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.flpInfo = new System.Windows.Forms.FlowLayoutPanel();
            this.Nombre = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.Sucursal = new System.Windows.Forms.Label();
            this.lblSucursal = new System.Windows.Forms.Label();
            this.lblAtajo = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlCuerpo.SuspendLayout();
            this.pnlBienvenida.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.flpInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.configuracionToolStripMenuItem,
            this.puntoDeVentaToolStripMenuItem,
            this.inventarioToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1350, 43);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // configuracionToolStripMenuItem
            // 
            this.configuracionToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.usuarioToolStripMenuItem,
            this.infociaToolStripMenuItem,
            this.tipoDocumentoToolStripMenuItem,
            this.sucursalesAlmToolStripMenuItem,
            this.salirToolStripMenuItem});
            this.configuracionToolStripMenuItem.Name = "configuracionToolStripMenuItem";
            this.configuracionToolStripMenuItem.Padding = new System.Windows.Forms.Padding(12, 4, 12, 4);
            this.configuracionToolStripMenuItem.Size = new System.Drawing.Size(151, 37);
            this.configuracionToolStripMenuItem.Text = "Configuración";
            // 
            // usuarioToolStripMenuItem
            // 
            this.usuarioToolStripMenuItem.Name = "usuarioToolStripMenuItem";
            this.usuarioToolStripMenuItem.Size = new System.Drawing.Size(336, 34);
            this.usuarioToolStripMenuItem.Text = "Usuario";
            this.usuarioToolStripMenuItem.Click += new System.EventHandler(this.usuarioToolStripMenuItem_Click);
            // 
            // infociaToolStripMenuItem
            // 
            this.infociaToolStripMenuItem.Name = "infociaToolStripMenuItem";
            this.infociaToolStripMenuItem.Size = new System.Drawing.Size(336, 34);
            this.infociaToolStripMenuItem.Text = "Información de la compañía";
            // 
            // tipoDocumentoToolStripMenuItem
            // 
            this.tipoDocumentoToolStripMenuItem.Name = "tipoDocumentoToolStripMenuItem";
            this.tipoDocumentoToolStripMenuItem.Size = new System.Drawing.Size(336, 34);
            this.tipoDocumentoToolStripMenuItem.Text = "Tipo Documento";
            // 
            // sucursalesAlmToolStripMenuItem
            // 
            this.sucursalesAlmToolStripMenuItem.Name = "sucursalesAlmToolStripMenuItem";
            this.sucursalesAlmToolStripMenuItem.Size = new System.Drawing.Size(336, 34);
            this.sucursalesAlmToolStripMenuItem.Text = "Sucursales / Almacenes";
            this.sucursalesAlmToolStripMenuItem.Click += new System.EventHandler(this.sucursalesAlmToolStripMenuItem_Click);
            // 
            // salirToolStripMenuItem
            // 
            this.salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            this.salirToolStripMenuItem.Size = new System.Drawing.Size(336, 34);
            this.salirToolStripMenuItem.Text = "Cerrar sesión";
            this.salirToolStripMenuItem.Click += new System.EventHandler(this.salirToolStripMenuItem_Click);
            // 
            // puntoDeVentaToolStripMenuItem
            // 
            this.puntoDeVentaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aperturaDeCajaToolStripMenuItem,
            this.cierreDeCajaToolStripMenuItem,
            this.reporteDeVentaToolStripMenuItem,
            this.movimientosToolStripMenuItem,
            this.cajaToolStripMenuItem});
            this.puntoDeVentaToolStripMenuItem.Name = "puntoDeVentaToolStripMenuItem";
            this.puntoDeVentaToolStripMenuItem.Padding = new System.Windows.Forms.Padding(12, 4, 12, 4);
            this.puntoDeVentaToolStripMenuItem.Size = new System.Drawing.Size(160, 37);
            this.puntoDeVentaToolStripMenuItem.Text = "Punto de venta";
            this.puntoDeVentaToolStripMenuItem.Click += new System.EventHandler(this.puntoDeVentaToolStripMenuItem_Click);
            // 
            // aperturaDeCajaToolStripMenuItem
            // 
            this.aperturaDeCajaToolStripMenuItem.Name = "aperturaDeCajaToolStripMenuItem";
            this.aperturaDeCajaToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.aperturaDeCajaToolStripMenuItem.Text = "Apertura de Caja";
            this.aperturaDeCajaToolStripMenuItem.Click += new System.EventHandler(this.aperturaDeCajaTopStripMenuItem_Click);
            // 
            // cierreDeCajaToolStripMenuItem
            // 
            this.cierreDeCajaToolStripMenuItem.Name = "cierreDeCajaToolStripMenuItem";
            this.cierreDeCajaToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.cierreDeCajaToolStripMenuItem.Text = "Cierre de Caja";
            // 
            // reporteDeVentaToolStripMenuItem
            // 
            this.reporteDeVentaToolStripMenuItem.Name = "reporteDeVentaToolStripMenuItem";
            this.reporteDeVentaToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.reporteDeVentaToolStripMenuItem.Text = "Reporte de Venta";
            // 
            // movimientosToolStripMenuItem
            // 
            this.movimientosToolStripMenuItem.Name = "movimientosToolStripMenuItem";
            this.movimientosToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.movimientosToolStripMenuItem.Text = "Movimientos";
            // 
            // cajaToolStripMenuItem
            // 
            this.cajaToolStripMenuItem.Name = "cajaToolStripMenuItem";
            this.cajaToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.cajaToolStripMenuItem.Text = "Caja";
            this.cajaToolStripMenuItem.Click += new System.EventHandler(this.cajaToolStripMenuItem_Click);
            // 
            // inventarioToolStripMenuItem
            // 
            this.inventarioToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.alimentosYBebidasToolStripMenuItem,
            this.consultaInventarioToolStripMenuItem,
            this.consultaPorSucursalToolStripMenuItem,
            this.categoriasToolStripMenuItem});
            this.inventarioToolStripMenuItem.Name = "inventarioToolStripMenuItem";
            this.inventarioToolStripMenuItem.Padding = new System.Windows.Forms.Padding(12, 4, 12, 4);
            this.inventarioToolStripMenuItem.Size = new System.Drawing.Size(119, 37);
            this.inventarioToolStripMenuItem.Text = "Inventario";
            // 
            // alimentosYBebidasToolStripMenuItem
            // 
            this.alimentosYBebidasToolStripMenuItem.Name = "alimentosYBebidasToolStripMenuItem";
            this.alimentosYBebidasToolStripMenuItem.Size = new System.Drawing.Size(286, 34);
            this.alimentosYBebidasToolStripMenuItem.Text = "Alimentos y Bebidas";
            // 
            // consultaInventarioToolStripMenuItem
            // 
            this.consultaInventarioToolStripMenuItem.Name = "consultaInventarioToolStripMenuItem";
            this.consultaInventarioToolStripMenuItem.Size = new System.Drawing.Size(286, 34);
            this.consultaInventarioToolStripMenuItem.Text = "Consulta Inventario";
            this.consultaInventarioToolStripMenuItem.Click += new System.EventHandler(this.consultaInventarioToolStripMenuItem_Click);
            // 
            // consultaPorSucursalToolStripMenuItem
            // 
            this.consultaPorSucursalToolStripMenuItem.Name = "consultaPorSucursalToolStripMenuItem";
            this.consultaPorSucursalToolStripMenuItem.Size = new System.Drawing.Size(286, 34);
            this.consultaPorSucursalToolStripMenuItem.Text = "Consulta por Sucursal";
            // 
            // categoriasToolStripMenuItem
            // 
            this.categoriasToolStripMenuItem.Name = "categoriasToolStripMenuItem";
            this.categoriasToolStripMenuItem.Size = new System.Drawing.Size(286, 34);
            this.categoriasToolStripMenuItem.Text = "Categorías";
            this.categoriasToolStripMenuItem.Click += new System.EventHandler(this.categoriasToolStripMenuItem_Click);
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblTitulo);
            this.pnlHeader.Controls.Add(this.lblSubtitulo);
            this.pnlHeader.Controls.Add(this.lblHora);
            this.pnlHeader.Controls.Add(this.lblFecha);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 43);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1350, 114);
            this.pnlHeader.TabIndex = 1;
            this.pnlHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlHeader_Paint);
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTitulo.Location = new System.Drawing.Point(33, 15);
            this.lblTitulo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(317, 45);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Mi Tienda Preferida";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(38, 66);
            this.lblSubtitulo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(139, 28);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Panel principal";
            // 
            // lblHora
            // 
            this.lblHora.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHora.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold);
            this.lblHora.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblHora.Location = new System.Drawing.Point(942, 15);
            this.lblHora.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHora.Name = "lblHora";
            this.lblHora.Size = new System.Drawing.Size(375, 45);
            this.lblHora.TabIndex = 2;
            this.lblHora.Text = "00:00:00";
            this.lblHora.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblFecha
            // 
            this.lblFecha.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFecha.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblFecha.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblFecha.Location = new System.Drawing.Point(792, 63);
            this.lblFecha.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(525, 30);
            this.lblFecha.TabIndex = 3;
            this.lblFecha.Text = "dd/mm/yyyy";
            this.lblFecha.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlCuerpo
            // 
            this.pnlCuerpo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.pnlCuerpo.Controls.Add(this.pnlBienvenida);
            this.pnlCuerpo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCuerpo.Location = new System.Drawing.Point(0, 157);
            this.pnlCuerpo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlCuerpo.Name = "pnlCuerpo";
            this.pnlCuerpo.Size = new System.Drawing.Size(1350, 629);
            this.pnlCuerpo.TabIndex = 2;
            this.pnlCuerpo.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlCuerpo_Paint);
            this.pnlCuerpo.Resize += new System.EventHandler(this.pnlCuerpo_Resize);
            // 
            // pnlBienvenida
            // 
            this.pnlBienvenida.BackColor = System.Drawing.Color.White;
            this.pnlBienvenida.Controls.Add(this.pictureBox1);
            this.pnlBienvenida.Controls.Add(this.lblBienvenida);
            this.pnlBienvenida.Controls.Add(this.lblIndicacion);
            this.pnlBienvenida.Location = new System.Drawing.Point(330, 78);
            this.pnlBienvenida.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlBienvenida.Name = "pnlBienvenida";
            this.pnlBienvenida.Size = new System.Drawing.Size(690, 480);
            this.pnlBienvenida.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(120, 18);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(450, 255);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // lblBienvenida
            // 
            this.lblBienvenida.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold);
            this.lblBienvenida.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblBienvenida.Location = new System.Drawing.Point(15, 282);
            this.lblBienvenida.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBienvenida.Name = "lblBienvenida";
            this.lblBienvenida.Size = new System.Drawing.Size(660, 51);
            this.lblBienvenida.TabIndex = 1;
            this.lblBienvenida.Text = "¡Bienvenido!";
            this.lblBienvenida.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblIndicacion
            // 
            this.lblIndicacion.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblIndicacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblIndicacion.Location = new System.Drawing.Point(15, 333);
            this.lblIndicacion.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblIndicacion.Name = "lblIndicacion";
            this.lblIndicacion.Size = new System.Drawing.Size(660, 66);
            this.lblIndicacion.TabIndex = 2;
            this.lblIndicacion.Text = "Selecciona una opción del menú superior para comenzar.";
            this.lblIndicacion.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.pnlFooter.Controls.Add(this.flpInfo);
            this.pnlFooter.Controls.Add(this.lblAtajo);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 786);
            this.pnlFooter.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1350, 54);
            this.pnlFooter.TabIndex = 3;
            // 
            // flpInfo
            // 
            this.flpInfo.AutoSize = true;
            this.flpInfo.Controls.Add(this.Nombre);
            this.flpInfo.Controls.Add(this.lblNombre);
            this.flpInfo.Controls.Add(this.Sucursal);
            this.flpInfo.Controls.Add(this.lblSucursal);
            this.flpInfo.Dock = System.Windows.Forms.DockStyle.Left;
            this.flpInfo.Location = new System.Drawing.Point(0, 0);
            this.flpInfo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.flpInfo.Name = "flpInfo";
            this.flpInfo.Padding = new System.Windows.Forms.Padding(21, 14, 0, 0);
            this.flpInfo.Size = new System.Drawing.Size(396, 54);
            this.flpInfo.TabIndex = 0;
            this.flpInfo.WrapContents = false;
            // 
            // Nombre
            // 
            this.Nombre.AutoSize = true;
            this.Nombre.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Nombre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.Nombre.Location = new System.Drawing.Point(21, 14);
            this.Nombre.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.Nombre.Name = "Nombre";
            this.Nombre.Size = new System.Drawing.Size(76, 25);
            this.Nombre.TabIndex = 0;
            this.Nombre.Text = "Usuario:";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNombre.ForeColor = System.Drawing.Color.White;
            this.lblNombre.Location = new System.Drawing.Point(103, 14);
            this.lblNombre.Margin = new System.Windows.Forms.Padding(0, 0, 42, 0);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(81, 25);
            this.lblNombre.TabIndex = 1;
            this.lblNombre.Text = "Nombre";
            // 
            // Sucursal
            // 
            this.Sucursal.AutoSize = true;
            this.Sucursal.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Sucursal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.Sucursal.Location = new System.Drawing.Point(226, 14);
            this.Sucursal.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.Sucursal.Name = "Sucursal";
            this.Sucursal.Size = new System.Drawing.Size(81, 25);
            this.Sucursal.TabIndex = 2;
            this.Sucursal.Text = "Sucursal:";
            // 
            // lblSucursal
            // 
            this.lblSucursal.AutoSize = true;
            this.lblSucursal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSucursal.ForeColor = System.Drawing.Color.White;
            this.lblSucursal.Location = new System.Drawing.Point(313, 14);
            this.lblSucursal.Margin = new System.Windows.Forms.Padding(0);
            this.lblSucursal.Name = "lblSucursal";
            this.lblSucursal.Size = new System.Drawing.Size(83, 25);
            this.lblSucursal.TabIndex = 3;
            this.lblSucursal.Text = "Sucursal";
            // 
            // lblAtajo
            // 
            this.lblAtajo.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblAtajo.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblAtajo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblAtajo.Location = new System.Drawing.Point(1050, 0);
            this.lblAtajo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAtajo.Name = "lblAtajo";
            this.lblAtajo.Padding = new System.Windows.Forms.Padding(0, 0, 21, 0);
            this.lblAtajo.Size = new System.Drawing.Size(300, 54);
            this.lblAtajo.TabIndex = 1;
            this.lblAtajo.Text = "Esc: cerrar sesión";
            this.lblAtajo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // frmMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1350, 840);
            this.Controls.Add(this.pnlCuerpo);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.KeyPreview = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MinimumSize = new System.Drawing.Size(1129, 752);
            this.Name = "frmMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Menú principal";
            this.Load += new System.EventHandler(this.frmMenu_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmMenu_KeyDown);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlCuerpo.ResumeLayout(false);
            this.pnlBienvenida.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            this.flpInfo.ResumeLayout(false);
            this.flpInfo.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem configuracionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem usuarioToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem infociaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tipoDocumentoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem puntoDeVentaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem inventarioToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sucursalesAlmToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salirToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aperturaDeCajaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cierreDeCajaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reporteDeVentaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem movimientosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cajaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem alimentosYBebidasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem consultaInventarioToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem consultaPorSucursalToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem categoriasToolStripMenuItem;
        private System.Windows.Forms.Timer timer1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblHora;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Panel pnlCuerpo;
        private System.Windows.Forms.Panel pnlBienvenida;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblBienvenida;
        private System.Windows.Forms.Label lblIndicacion;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.FlowLayoutPanel flpInfo;
        private System.Windows.Forms.Label Nombre;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label Sucursal;
        private System.Windows.Forms.Label lblSucursal;
        private System.Windows.Forms.Label lblAtajo;
    }
}
