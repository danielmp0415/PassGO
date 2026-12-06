namespace Caja
{
    public partial class frmPrincipal : Form
    {
        /// <summary>True si la ventana se cerró con "Cerrar sesión" (vuelve al login en vez de salir).</summary>
        public bool CerroSesion { get; private set; }

        private MdiClient? _areaTrabajo;
        private readonly ToolStripStatusLabel _lblEstado = new();

        public frmPrincipal()
        {
            InitializeComponent();
            AplicarEstilo();
        }

        private void AplicarEstilo()
        {
            Text = "PassGO · Caja";
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1000, 680);
            BackColor = Tema.Fondo;

            // Barra de menú azul, como el botón del login.
            menuStrip1.Renderer = new Tema.RenderizadorMenu();
            menuStrip1.BackColor = Tema.Primario;
            menuStrip1.Font = Tema.FuenteMenu;
            menuStrip1.Padding = new Padding(12, 6, 12, 6);
            // Paso de impresión, entre aprobar la solicitud y entregar el pasaporte.
            var imprimirPasaporte = new ToolStripMenuItem("Imprimir Pasaporte");
            imprimirPasaporte.Click += (_, _) =>
                AbrirPantalla<frmImprimir>("Imprimir pasaporte",
                    "Busque un pasaporte aprobado, revise la vista previa e imprímalo.");
            menuStrip1.Items.Insert(menuStrip1.Items.IndexOf(entregarPasaporteToolStripMenuItem), imprimirPasaporte);

            foreach (ToolStripMenuItem item in menuStrip1.Items.OfType<ToolStripMenuItem>())
            {
                item.Padding = new Padding(10, 4, 10, 4);
                foreach (ToolStripItem sub in item.DropDownItems)
                {
                    sub.Font = Tema.FuenteMenu;
                    sub.Padding = new Padding(4, 4, 4, 4);
                }
            }

            // Nombres más claros en el menú.
            imprimirPasaporteToolStripMenuItem.Text = "Registrar Usuario";
            crearPasaporteToolStripMenuItem.Text = "Reporte";
            adultoToolStripMenuItem1.Text = "Adulto";

            // Usuario conectado y cierre de sesión, alineados a la derecha.
            var cerrarSesion = new ToolStripMenuItem("Cerrar sesión")
            {
                Alignment = ToolStripItemAlignment.Right,
                Padding = new Padding(10, 4, 10, 4),
            };
            cerrarSesion.Click += (_, _) => CerrarSesion();
            var usuario = new ToolStripLabel("👤  " + (SesionUsuario.UsuarioLogueado ?? "Invitado"))
            {
                Alignment = ToolStripItemAlignment.Right,
                Padding = new Padding(10, 4, 10, 4),
            };
            menuStrip1.Items.Add(cerrarSesion);
            menuStrip1.Items.Add(usuario);

            // Barra de estado inferior.
            var estado = new StatusStrip
            {
                BackColor = Color.White,
                SizingGrip = false,
                Font = new Font("Segoe UI", 9F),
                Padding = new Padding(12, 2, 12, 2),
            };
            _lblEstado.ForeColor = Tema.TextoSecundario;
            _lblEstado.Text = "Listo";
            var fecha = new ToolStripStatusLabel(DateTime.Now.ToString("dddd, d 'de' MMMM 'de' yyyy"))
            {
                Spring = true,
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Tema.TextoSecundario,
            };
            estado.Items.Add(_lblEstado);
            estado.Items.Add(fecha);
            Controls.Add(estado);

            // Área de trabajo (fondo del MDI) con mensaje de bienvenida.
            _areaTrabajo = Controls.OfType<MdiClient>().FirstOrDefault();
            if (_areaTrabajo != null)
            {
                _areaTrabajo.BackColor = Tema.Fondo;
                _areaTrabajo.Paint += PintarBienvenida;
                _areaTrabajo.Resize += (_, _) => _areaTrabajo.Invalidate();
            }

            MdiChildActivate += (_, _) =>
                _lblEstado.Text = ActiveMdiChild != null ? ActiveMdiChild.Text : "Listo";
        }

        private void PintarBienvenida(object? sender, PaintEventArgs e)
        {
            if (_areaTrabajo == null) return;
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            var area = _areaTrabajo.ClientRectangle;
            int cx = area.Width / 2;
            int top = Math.Max(40, area.Height / 2 - 170);

            // Tarjeta blanca detrás del contenido, como las demás pantallas.
            var rectTarjeta = new Rectangle(cx - 380, top - 36, 760, 360);
            using (var bTarjeta = new SolidBrush(Tema.Tarjeta))
            using (var pBorde = new Pen(Tema.Borde))
            {
                g.FillRectangle(bTarjeta, rectTarjeta);
                g.DrawRectangle(pBorde, rectTarjeta);
            }

            var logo = Properties.Resources.Pasaporte;
            var rectLogo = new Rectangle(cx - 60, top, 120, 115);
            g.DrawImage(logo, rectLogo);

            using var fTitulo = new Font("Bahnschrift", 26F, FontStyle.Bold);
            using var fTexto = new Font("Segoe UI", 12F);
            using var fPista = new Font("Segoe UI", 10F);
            using var bPrimario = new SolidBrush(Tema.Primario);
            using var bTexto = new SolidBrush(Tema.TextoSecundario);
            var centrado = new StringFormat { Alignment = StringAlignment.Center };

            int y = rectLogo.Bottom + 16;
            g.DrawString("PassGO · Caja", fTitulo, bPrimario, cx, y, centrado);
            y += 52;
            g.DrawString($"Bienvenido, {SesionUsuario.UsuarioLogueado ?? "usuario"}", fTexto, bTexto, cx, y, centrado);
            y += 40;
            g.DrawString("Elija una opción del menú superior para empezar:", fPista, bTexto, cx, y, centrado);
            y += 26;
            g.DrawString("Crear Solicitud  ·  Revisar Solicitud  ·  Registrar Usuario  ·  Imprimir Pasaporte  ·  Entregar Pasaporte  ·  Reporte",
                fPista, bPrimario, cx, y, centrado);
        }

        /// <summary>
        /// Abre una pantalla dentro de la ventana principal con el estilo común.
        /// Si ya está abierta, la trae al frente en vez de abrir otra copia.
        /// </summary>
        private void AbrirPantalla<T>(string titulo, string subtitulo) where T : Form, new()
        {
            var abierta = MdiChildren.OfType<T>().FirstOrDefault();
            if (abierta != null)
            {
                abierta.Activate();
                return;
            }

            var frm = new T();
            Tema.AplicarPantalla(frm, titulo, subtitulo);
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Show();
        }

        private void CerrarSesion()
        {
            var r = MessageBox.Show("¿Desea cerrar la sesión?", "Cerrar sesión",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;

            CerroSesion = true;
            SesionUsuario.UsuarioLogueado = null!;
            Close();
        }

        private void adultoToolStripMenuItem_Click(object sender, EventArgs e) =>
            AbrirPantalla<frmSolicitudAdulto>("Nueva solicitud · Adulto",
                "Complete los datos del solicitante y adjunte los documentos.");

        private void menorToolStripMenuItem_Click(object sender, EventArgs e) =>
            AbrirPantalla<frmSolicitudMenor>("Nueva solicitud · Menor",
                "Complete los datos del menor y de su tutor, y adjunte los documentos.");

        private void adultoToolStripMenuItem1_Click(object sender, EventArgs e) =>
            AbrirPantalla<frmVisualizacionAdulto>("Revisar solicitud · Adulto",
                "Busque una solicitud por su número para aprobarla o denegarla.");

        private void menorToolStripMenuItem1_Click(object sender, EventArgs e) =>
            AbrirPantalla<frmVisualizacionMenor>("Revisar solicitud · Menor",
                "Busque una solicitud por su número para aprobarla o denegarla.");

        private void imprimirPasaporteToolStripMenuItem_Click(object sender, EventArgs e) =>
            AbrirPantalla<frmUsuario>("Registrar usuario",
                "Cree la cuenta de un ciudadano para el portal web.");

        private void entregarPasaporteToolStripMenuItem_Click(object sender, EventArgs e) =>
            AbrirPantalla<frmEntrega>("Entregar pasaporte",
                "Indique el número del pasaporte que se entrega al ciudadano.");

        private void crearPasaporteToolStripMenuItem_Click(object sender, EventArgs e) =>
            AbrirPantalla<frmReporte>("Reporte de caja",
                "Cuadre de solicitudes normales y express de una fecha.");

        private void cajaToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }
    }
}
