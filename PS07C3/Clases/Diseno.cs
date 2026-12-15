/*using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
*/
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PS07C3
 
{
    public class Estilo
    {
        public class Colors
        {
            public static Color _save = Color.FromArgb(46, 204, 113);  // forecolor blanco
            public static Color _clean = Color.FromArgb(52, 152, 219); // Azul
            public static Color _delete = Color.FromArgb(231, 76, 60); // Rojo Alerta
            public static Color _close = Color.FromArgb(127, 140, 141); // forecolor blanco

            public static Color _guardar = Color.FromArgb(23, 162, 184);  // forecolor blanco
            public static Color _limpiar = Color.FromArgb(40, 167, 69);// forecolor blanco
            public static Color _borrar = Color.FromArgb(220, 53, 69); // forecolor blanco
            public static Color _salir = Color.FromArgb(52, 58, 64);  // forecolor blanco

            public static Color _edit = Color.FromArgb(111, 66, 193); // Color.FromArgb(255, 193, 7);
            public static Color _buscar = Color.FromArgb(37, 99, 235);

            public static Color _red = Color.Red;
        }

        public static void ColorearTabs(TabControl tab)
        {
            Color[] paleta = new Color[]
            {
                Color.FromArgb(0,123,255),
                Color.FromArgb(40,167,69),
                Color.FromArgb(255,193,7),
                Color.FromArgb(220,53,69)
            };

            for (int i = 0; i < tab.TabPages.Count; i++)
            {
                tab.TabPages[i].Tag = paleta[i % paleta.Length];
            }
        }

        public class Botons
        {
            [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
            public static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect,
            int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

            public static void EstiloBoton(Button btn, Color color, Color letraColor, int _negrita)
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0; // siempre 0 
                btn.BackColor = color;
                btn.ForeColor = letraColor;
                if (_negrita == 1) btn.Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold);
                if (_negrita == 0) btn.Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Regular);
                btn.Cursor = Cursors.Hand;
                btn.TabStop = true;

                // Método para aplicar bordes redondeados
                void AplicarRegion()
                {
                    btn.Region = Region.FromHrgn(
                        CreateRoundRectRgn(0, 0, btn.Width, btn.Height, 10, 10)
                    );
                }

                AplicarRegion();

                btn.Resize += (s, e) => AplicarRegion();

                Color original = color;
                Color hover = ControlPaint.Light(original);
                Color focus = ControlPaint.Dark(original);

                // Hover
                btn.MouseEnter += (s, e) =>
                {
                    if (!btn.Focused)
                    {
                        btn.BackColor = hover;
                        AplicarRegion(); // importante
                    }
                };

                btn.MouseLeave += (s, e) =>
                {
                    if (!btn.Focused)
                    {
                        btn.BackColor = original;
                        AplicarRegion(); // importante
                    }
                };

                // Focus
                btn.Enter += (s, e) =>
                {
                    btn.BackColor = focus;

                    // NO usar BorderSize 
                    // Simular borde con color más oscuro
                    AplicarRegion(); // clave
                };

                btn.Leave += (s, e) =>
                {
                    btn.BackColor = original;
                    AplicarRegion(); // clave
                };
            }
        }

        public static void AplicarEstiloGrid(DataGridView dgv)
        {
            dgv.BorderStyle = BorderStyle.None;
            dgv.BackgroundColor = Color.White;
            dgv.EnableHeadersVisualStyles = false;

            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(0, 6, 0, 6);
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold);

            dgv.DefaultCellStyle.SelectionBackColor = Color.Cyan;
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgv.RowTemplate.Height = 28;
        }

        /// <summary>
        /// Reduce el formulario completo (posiciones, letras y columnas) hasta que quepa en la pantalla.
        /// Mide el contenido y no la ventana: Windows ya la recorta al tamaño de la pantalla.
        /// </summary>
        public static void AjustarAPantalla(Form f)
        {
            Rectangle area = Screen.FromPoint(Cursor.Position).WorkingArea;
            int ancho = 0, alto = 0;
            foreach (Control c in f.Controls)
            {
                ancho = Math.Max(ancho, c.Right + 8);
                alto = Math.Max(alto, c.Bottom + 8);
            }

            Size borde = f.Size - f.ClientSize;
            float factor = Math.Min(1f, Math.Min((area.Width - 16f - borde.Width) / ancho,
                                                 (area.Height - 16f - borde.Height) / alto));

            f.SuspendLayout();
            if (factor < 1f)
            {
                f.AutoScaleMode = AutoScaleMode.None;   // evita que WinForms vuelva a escalar al cambiar las letras
                EscalarContenido(f, new SizeF(factor, factor));
            }
            f.ClientSize = new Size((int)(ancho * factor), (int)(alto * factor));
            f.ResumeLayout(true);

            f.Location = new Point(area.Left + (area.Width - f.Width) / 2,
                                   area.Top + (area.Height - f.Height) / 2);
        }

        /// <summary>Escala los controles de un contenedor, sus letras y las columnas de las grillas.</summary>
        public static void EscalarContenido(Control raiz, SizeF factor)
        {
            // Primero se leen todas las letras: las heredadas del padre se reducirian dos veces.
            var fuentes = new List<KeyValuePair<Control, Font>>();
            Recolectar(raiz, fuentes);
            float letra = Math.Min(factor.Width, factor.Height);

            foreach (Control c in raiz.Controls) c.Scale(factor);
            foreach (var par in fuentes)
            {
                Font o = par.Value;
                par.Key.Font = new Font(o.FontFamily, Math.Max(6f, o.Size * letra), o.Style, o.Unit);

                DataGridView dgv = par.Key as DataGridView;
                if (dgv == null) continue;
                foreach (DataGridViewColumn col in dgv.Columns)
                    if (col.Visible) col.Width = Math.Max(col.MinimumWidth, (int)(col.Width * factor.Width));
            }
        }

        private static void Recolectar(Control padre, List<KeyValuePair<Control, Font>> lista)
        {
            foreach (Control c in padre.Controls)
            {
                lista.Add(new KeyValuePair<Control, Font>(c, c.Font));
                Recolectar(c, lista);
            }
        }

        /// <summary>Rectángulo con esquinas redondeadas (equivale a border-radius en CSS).</summary>
        public static GraphicsPath RutaRedondeada(Rectangle rect, int radio)
        {
            int d = radio * 2;
            GraphicsPath ruta = new GraphicsPath();
            ruta.AddArc(rect.X, rect.Y, d, d, 180, 90);
            ruta.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            ruta.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            ruta.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            ruta.CloseFigure();
            return ruta;
        }

        /// <summary>Recorta un control con esquinas redondeadas (suaviza paneles tipo "card").</summary>
        public static void Redondear(Control control, int radio)
        {
            if (control.Width == 0 || control.Height == 0) return;

            Region anterior = control.Region;
            using (GraphicsPath ruta = RutaRedondeada(new Rectangle(Point.Empty, control.Size), radio))
            {
                control.Region = new Region(ruta);
            }
            anterior?.Dispose();
        }

        /// <summary>Sombra difusa debajo de un rectángulo (equivale a box-shadow en CSS).</summary>
        public static void DibujarSombra(Graphics g, Rectangle rect, int radio)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            for (int i = 1; i <= 10; i++)
            {
                Rectangle capa = rect;
                capa.Inflate(i, i);
                capa.Offset(0, 6);

                using (GraphicsPath ruta = RutaRedondeada(capa, radio + i))
                using (SolidBrush brocha = new SolidBrush(Color.FromArgb(7, 0, 0, 0)))
                {
                    g.FillPath(brocha, ruta);
                }
            }
        }

        /// <summary>
        /// Renderer para MenuStrip: barra oscura con texto blanco y
        /// submenús blancos con resaltado azul claro.
        /// </summary>
        public class MenuModerno : ToolStripProfessionalRenderer
        {
            public static readonly Color FondoBarra    = Color.FromArgb(30, 41, 59);    // slate-800
            public static readonly Color HoverBarra    = Color.FromArgb(51, 65, 85);    // slate-700
            public static readonly Color HoverSubmenu  = Color.FromArgb(219, 234, 254); // blue-100
            public static readonly Color TextoSubmenu  = Color.FromArgb(15, 23, 42);
            public static readonly Color TextoInactivo = Color.FromArgb(148, 163, 184);

            public MenuModerno() : base(new ColoresMenu())
            {
                RoundedEdges = false;
            }

            /// <summary>Aplica el estilo completo a un MenuStrip.</summary>
            public static void Aplicar(MenuStrip menu)
            {
                menu.Renderer = new MenuModerno();
                menu.BackColor = FondoBarra;
                menu.Font = new Font("Segoe UI", 10F);
                menu.Padding = new Padding(10, 6, 0, 6);
            }

            protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
            {
                ToolStripItem item = e.Item;
                if (!item.Enabled) return;

                Rectangle rect = new Rectangle(Point.Empty, item.Size);

                if (item.IsOnDropDown)
                {
                    if (!item.Selected) return;
                    rect.Inflate(-4, 0);
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    using (GraphicsPath ruta = RutaRedondeada(rect, 4))
                    using (SolidBrush brocha = new SolidBrush(HoverSubmenu))
                    {
                        e.Graphics.FillPath(brocha, ruta);
                    }
                }
                else if (item.Selected || item.Pressed)
                {
                    using (SolidBrush brocha = new SolidBrush(HoverBarra))
                    {
                        e.Graphics.FillRectangle(brocha, rect);
                    }
                }
            }

            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
            {
                if (!e.Item.Enabled)
                    e.TextColor = TextoInactivo;
                else
                    e.TextColor = e.Item.IsOnDropDown ? TextoSubmenu : Color.White;

                base.OnRenderItemText(e);
            }

            protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
            {
                e.ArrowColor = e.Item.IsOnDropDown ? TextoSubmenu : Color.White;
                base.OnRenderArrow(e);
            }

            private class ColoresMenu : ProfessionalColorTable
            {
                public override Color MenuStripGradientBegin => FondoBarra;
                public override Color MenuStripGradientEnd => FondoBarra;
                public override Color ToolStripDropDownBackground => Color.White;
                public override Color ImageMarginGradientBegin => Color.White;
                public override Color ImageMarginGradientMiddle => Color.White;
                public override Color ImageMarginGradientEnd => Color.White;
                public override Color MenuBorder => Color.FromArgb(226, 232, 240);
                public override Color MenuItemBorder => Color.Transparent;
                public override Color SeparatorDark => Color.FromArgb(226, 232, 240);
                public override Color SeparatorLight => Color.White;
            }
        }

        public static void AgregarSombra(Control parent, Control control)
        {
            Panel sombra = new Panel
            {
                Size = control.Size,
                Location = new Point(control.Left + 3, control.Top + 3),
                BackColor = Color.FromArgb(40, 0, 0, 0)
            };

            parent.Controls.Add(sombra);
            sombra.SendToBack(); // importante

            // Mantener sincronizado si el control se mueve
            control.LocationChanged += (s, e) =>
            {
                sombra.Location = new Point(control.Left + 3, control.Top + 3);
            };

            control.SizeChanged += (s, e) =>
            {
                sombra.Size = control.Size;
            };
        }
    }

    public class tabCtrl
    {
        public static class EstiloTabControl
        {
            // Guardar hover por cada TabControl
            private static Dictionary<TabControl, int> hoverIndex = new Dictionary<TabControl, int>();

            public static void Aplicar(TabControl tab)
            {
                tab.DrawMode = TabDrawMode.OwnerDrawFixed;
                tab.Padding = new Point(20, 8);

                tab.DrawItem += Tab_DrawItem;
                tab.MouseMove += Tab_MouseMove;
                tab.MouseLeave += Tab_MouseLeave;

                hoverIndex[tab] = -1;
            }

            private static void Tab_MouseMove(object sender, MouseEventArgs e)
            {
                TabControl tab = sender as TabControl;

                for (int i = 0; i < tab.TabPages.Count; i++)
                {
                    if (tab.GetTabRect(i).Contains(e.Location))
                    {
                        if (hoverIndex[tab] != i)
                        {
                            hoverIndex[tab] = i;
                            tab.Invalidate();
                        }
                        return;
                    }
                }

                hoverIndex[tab] = -1;
            }

            private static void Tab_MouseLeave(object sender, EventArgs e)
            {
                TabControl tab = sender as TabControl;
                hoverIndex[tab] = -1;
                tab.Invalidate();
            }

            private static GraphicsPath GetRoundedPath(Rectangle rect, int radius)
            {
                GraphicsPath path = new GraphicsPath();

                path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
                path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
                path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
                path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);

                path.CloseFigure();
                return path;
            }

            private static void Tab_DrawItem(object sender, DrawItemEventArgs e)
            {
                TabControl tab = sender as TabControl;
                TabPage page = tab.TabPages[e.Index];

                Rectangle rect = tab.GetTabRect(e.Index);
                rect.Inflate(-2, -2);

                bool isSelected = tab.SelectedIndex == e.Index;
                bool isHover = hoverIndex.ContainsKey(tab) && hoverIndex[tab] == e.Index;

                Color fondo = Color.FromArgb(230, 230, 230);
                Color texto = Color.Black;

                if (isSelected)
                    fondo = Color.White;
                else if (isHover)
                    fondo = Color.FromArgb(210, 225, 245);

                using (GraphicsPath path = GetRoundedPath(rect, 10))
                using (SolidBrush brush = new SolidBrush(fondo))
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.FillPath(brush, path);
                }

                // Línea activa tipo Chrome
                if (isSelected)
                {
                    using (Pen pen = new Pen(Color.FromArgb(0, 120, 215), 3))
                    {
                        e.Graphics.DrawLine(
                            pen,
                            rect.Left + 10,
                            rect.Bottom - 2,
                            rect.Right - 10,
                            rect.Bottom - 2
                        );
                    }
                }

                TextRenderer.DrawText(
                    e.Graphics,
                    page.Text,
                    tab.Font,
                    rect,
                    texto,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                );
            }
        }
    }

}