using System;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Text;
using System.Drawing.Drawing2D;

namespace CapaPresentacion
{
    partial class FormInformes : Form
    {
        private System.ComponentModel.IContainer components = null;

        // Paneles
        private Panel pnlPaso1, pnlPaso2, pnlPaso3;

        // Paso 1: Menú Lateral
        private Label lblTituloP1;
        private Button btnVoluntarios, btnGestionVoluntariados, btnOrganizaciones, btnMatches;

        // Paso 2: Filtros (Panel Azul)
        private Label lblTituloP2, lblF1, lblF2, lblEstado, lblCriterio;
        private DateTimePicker dtpDesde, dtpHasta;
        private ComboBox cmbEstado;
        private TextBox txtCriterioExito;

        // EL NUEVO GRID OCULTO
        private DataGridView dgvInforme;

        // Paso 3: Personalización
        private Label lblTituloP3;
        private CheckedListBox clbCampos;
        private Button btnGenerar, btnExportarPDF, btnExportarExcel;

        private void AplicarBordeRedondeado(Control control, int radio)
        {
            if (control.Width <= 0 || control.Height <= 0) return;
            int d = Math.Min(radio, Math.Min(control.Width, control.Height) / 2);
            if (d <= 0) d = 1;

            GraphicsPath path = new GraphicsPath();
            path.StartFigure();
            path.AddArc(0, 0, d, d, 180, 90);
            path.AddArc(control.Width - d, 0, d, d, 270, 90);
            path.AddArc(control.Width - d, control.Height - d, d, d, 0, 90);
            path.AddArc(0, control.Height - d, d, d, 90, 90);
            path.CloseFigure();
            control.Region = new Region(path);
        }

        private Button CrearBotonMenu(string texto, string iconoChar)
        {
            Button b = new Button
            {
                Text = "      " + texto, // Espacio extra para que el texto no pise el icono
                Font = new Font("Segoe UI", 10.5F),
                ForeColor = Color.FromArgb(220, 220, 220),
                Dock = DockStyle.Top,
                Height = 55,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                TextImageRelation = TextImageRelation.ImageBeforeText,
                ImageAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 55, 72);

            // DIBUJO DEL ICONO
            // Segoe MDL2 Assets viene en todos los Windows 10/11 y tiene iconos nativos
            Bitmap bmp = new Bitmap(40, 40);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                // Intentamos usar Font Awesome, pero si falla, usamos Segoe MDL2 Assets como respaldo
                Font fontIcono;
                try
                {
                    fontIcono = new Font("Font Awesome 6 Free Solid", 13F, FontStyle.Bold);
                }
                catch
                {
                    fontIcono = new Font("Segoe MDL2 Assets", 13F);
                }

                // Dibujar el icono
                using (Brush brush = new SolidBrush(Color.White))
                {
                    SizeF size = g.MeasureString(iconoChar, fontIcono);
                    g.DrawString(iconoChar, fontIcono, brush, (bmp.Width - size.Width) / 2, (bmp.Height - size.Height) / 2);
                }
            }
            b.Image = bmp;

            b.MouseEnter += (s, e) => { b.ForeColor = Color.White; };
            b.MouseLeave += (s, e) => { b.ForeColor = Color.FromArgb(220, 220, 220); };

            return b;
        }
        private Button CrearBotonAccion(string texto, string iconoChar, Color fondo, Color textoColor, int w, int h)
        {
            Button b = new Button
            {
                Text = "  " + texto,
                Size = new Size(w, h),
                BackColor = fondo,
                ForeColor = textoColor,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = (fondo == Color.White) ? 1 : 0;
            b.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);

            Bitmap bmp = new Bitmap(30, 30);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.TextRenderingHint = TextRenderingHint.AntiAlias;
                Font fontIcono = new Font("Font Awesome 7 Free Solid", 12F, FontStyle.Bold);
                using (Brush brush = new SolidBrush(textoColor))
                {
                    g.DrawString(iconoChar, fontIcono, brush, new PointF(2, 5));
                }
            }
            b.Image = bmp;
            b.TextImageRelation = TextImageRelation.ImageBeforeText;
            return b;
        }

        private void InitializeComponent()
        {
            this.pnlPaso1 = new Panel { Dock = DockStyle.Left, Width = 280, BackColor = Color.FromArgb(31, 41, 55) };
            this.pnlPaso2 = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(243, 244, 246), Padding = new Padding(30) };
            this.pnlPaso3 = new Panel { Dock = DockStyle.Right, Width = 350, BackColor = Color.White };

            // PASO 1: ORDEN DE CONTROLES (Para que no se muevan)
            pnlPaso1.Controls.Clear();

            // Los botones se agregan en orden INVERSO a como quieres que aparezcan
            // si usas Dock.Top. El último agregado queda ARRIBA.

            btnMatches = CrearBotonMenu("Matches", "\uf2b5");
            btnGestionVoluntariados = CrearBotonMenu("Voluntariados", "\uf46d");
            btnOrganizaciones = CrearBotonMenu("Organizaciones", "\uf1ad");
            btnVoluntarios = CrearBotonMenu("Voluntarios", "\uf0c0");

            lblTituloP1 = new Label
            {
                Text = "PASO 1: CATEGORÍA",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 70,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Al agregar en este orden, el label queda arriba y los botones debajo en orden
            pnlPaso1.Controls.Add(btnMatches);
            pnlPaso1.Controls.Add(btnGestionVoluntariados);
            pnlPaso1.Controls.Add(btnOrganizaciones);
            pnlPaso1.Controls.Add(btnVoluntarios);
            pnlPaso1.Controls.Add(lblTituloP1);

            // --- PASO 2: Filtros + Grid con Ajuste Automático ---
            lblTituloP2 = new Label { Text = "PASO 2: FILTROS INTELIGENTES", Font = new Font("Segoe UI", 14F, FontStyle.Bold), Location = new Point(30, 30), AutoSize = true };

            lblF1 = new Label { Text = "Fecha Desde", Location = new Point(35, 90), Font = new Font("Segoe UI", 9F, FontStyle.Bold), AutoSize = true };
            dtpDesde = new DateTimePicker { Location = new Point(35, 115), Width = 170 };

            lblF2 = new Label { Text = "Fecha Hasta", Location = new Point(220, 90), Font = new Font("Segoe UI", 9F, FontStyle.Bold), AutoSize = true };
            dtpHasta = new DateTimePicker { Location = new Point(220, 115), Width = 170 };

            lblEstado = new Label { Text = "Estado de Asignación", Location = new Point(35, 170), Font = new Font("Segoe UI", 9F, FontStyle.Bold), AutoSize = true };
            cmbEstado = new ComboBox { Location = new Point(35, 195), Width = 355, DropDownStyle = ComboBoxStyle.DropDownList };

            lblCriterio = new Label { Text = "Criterio de Éxito > %", Location = new Point(35, 250), Font = new Font("Segoe UI", 9F, FontStyle.Bold), AutoSize = true };
            txtCriterioExito = new TextBox { Location = new Point(35, 275), Width = 355 };

            // --- CORRECCIÓN DEL DATAGRIDVIEW ---
            dgvInforme = new DataGridView
            {
                Location = new Point(30, 320), // Posición inicial debajo de los filtros
                                               // El ancho se calcula restando márgenes, el alto se ajustará con el Anchor
                Size = new Size(pnlPaso2.Width - 60, pnlPaso2.Height - 350),
                Visible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                // ANCHOR es la clave: se estira hacia abajo y hacia los lados sin pasarse
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };

            pnlPaso2.Controls.AddRange(new Control[] { dgvInforme, lblTituloP2, lblF1, dtpDesde, lblF2, dtpHasta, lblEstado, cmbEstado, lblCriterio, txtCriterioExito });

            // --- PASO 3 ---
            lblTituloP3 = new Label { Text = "PASO 3: PERSONALIZACIÓN", Font = new Font("Segoe UI", 11F, FontStyle.Bold), Location = new Point(30, 30), AutoSize = true };
            clbCampos = new CheckedListBox { Location = new Point(30, 70), Size = new Size(290, 200), BorderStyle = BorderStyle.None };
            clbCampos.Items.AddRange(new object[] { "Nombre Completo", "Correo Electrónico", "Institución", "Horas Totales" });

            btnGenerar = CrearBotonAccion("Generar Informe", "\uf080", Color.FromArgb(43, 87, 154), Color.White, 290, 50);
            btnGenerar.Location = new Point(30, 580);
            // EVENTO PARA MOSTRAR EL GRID
            btnGenerar.Click += (s, e) => { dgvInforme.Visible = true; };

            btnExportarExcel = CrearBotonAccion("Excel", "\uf1c3", Color.White, Color.FromArgb(43, 87, 154), 140, 45);
            btnExportarExcel.Location = new Point(30, 520);

            btnExportarPDF = CrearBotonAccion("PDF", "\uf1c1", Color.White, Color.FromArgb(43, 87, 154), 140, 45);
            btnExportarPDF.Location = new Point(180, 520);

            pnlPaso3.Controls.AddRange(new Control[] { lblTituloP3, clbCampos, btnGenerar, btnExportarExcel, btnExportarPDF });

            // Form y Eventos
            this.ClientSize = new Size(1200, 700);
            this.Controls.Add(this.pnlPaso2);
            this.Controls.Add(this.pnlPaso3);
            this.Controls.Add(this.pnlPaso1);

            btnGenerar.Paint += (s, e) => AplicarBordeRedondeado(btnGenerar, 40);
            btnExportarExcel.Paint += (s, e) => AplicarBordeRedondeado(btnExportarExcel, 40);
            btnExportarPDF.Paint += (s, e) => AplicarBordeRedondeado(btnExportarPDF, 40);
        }
    }
}