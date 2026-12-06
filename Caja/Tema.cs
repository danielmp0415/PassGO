using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Caja
{
    /// <summary>
    /// Estilo visual común de Caja, con los mismos colores que la pantalla de inicio de sesión.
    /// Se aplica en tiempo de ejecución, así que los diseñadores de cada formulario no cambian.
    /// </summary>
    public static class Tema
    {
        public static readonly Color Primario = Color.FromArgb(0, 117, 214);
        public static readonly Color PrimarioOscuro = Color.FromArgb(0, 92, 170);
        public static readonly Color PrimarioSuave = Color.FromArgb(230, 241, 251);
        public static readonly Color Fondo = Color.FromArgb(243, 246, 249);
        public static readonly Color Tarjeta = Color.White;
        public static readonly Color Borde = Color.FromArgb(218, 225, 233);
        public static readonly Color Texto = Color.FromArgb(31, 41, 55);
        public static readonly Color TextoSecundario = Color.FromArgb(90, 102, 118);
        public static readonly Color Peligro = Color.FromArgb(200, 40, 40);
        public static readonly Color PeligroOscuro = Color.FromArgb(160, 28, 28);
        public static readonly Color CampoSoloLectura = Color.FromArgb(246, 248, 250);

        public static readonly Font FuenteTitulo = new("Bahnschrift", 18F, FontStyle.Bold);
        public static readonly Font FuenteSubtitulo = new("Segoe UI", 10F);
        public static readonly Font FuenteEtiqueta = new("Segoe UI", 9F);
        public static readonly Font FuenteSeccion = new("Bahnschrift", 12F, FontStyle.Bold);
        public static readonly Font FuenteCampo = new("Segoe UI", 10F);
        public static readonly Font FuenteBoton = new("Segoe UI Semibold", 9.75F);
        public static readonly Font FuenteMenu = new("Segoe UI", 10F);

        private const int MargenTarjeta = 32;
        private const int AltoEncabezado = 78;
        private const int AltoMinimoBoton = 30;

        private static readonly string[] TextosSecundarios =
            { "cancelar", "limpiar", "regresar", "volver", "salir", "subir", "examinar", "buscar" };

        private static readonly string[] TextosPeligro = { "denegar", "rechazar", "eliminar", "anular" };

        public enum EstiloBoton { Primario, Secundario, Peligro }

        /// <summary>
        /// Coloca el contenido del formulario en una tarjeta blanca centrada, con título y subtítulo,
        /// y aplica el estilo a todos sus controles.
        /// </summary>
        public static void AplicarPantalla(Form form, string titulo, string subtitulo)
        {
            form.Text = titulo;
            form.BackColor = Fondo;
            form.AutoScroll = true;

            // Si el formulario ya tiene un panel que lo llena todo, ese panel se convierte en la tarjeta:
            // así el código que recorre panel1.Controls sigue funcionando igual.
            Panel tarjeta;
            var panelLleno = form.Controls.OfType<Panel>().FirstOrDefault(p => p.Dock == DockStyle.Fill);
            if (panelLleno != null)
            {
                tarjeta = panelLleno;
                tarjeta.Dock = DockStyle.None;
                tarjeta.AutoScroll = false;
            }
            else
            {
                tarjeta = new Panel();
                var hijos = form.Controls.Cast<Control>().ToArray();
                form.SuspendLayout();
                foreach (var hijo in hijos)
                {
                    var posicion = hijo.Location;
                    tarjeta.Controls.Add(hijo);
                    hijo.Location = posicion;
                }
                form.Controls.Add(tarjeta);
                form.ResumeLayout(false);
            }

            EstilizarControles(tarjeta);

            // Ajusta el contenido para que empiece en el margen, debajo del encabezado.
            var contenido = tarjeta.Controls.Cast<Control>().ToArray();
            if (contenido.Length > 0)
            {
                int minX = contenido.Min(c => c.Left);
                int minY = contenido.Min(c => c.Top);
                int maxX = contenido.Max(c => c.Right);
                int maxY = contenido.Max(c => c.Bottom);
                int dx = MargenTarjeta - minX;
                int dy = MargenTarjeta + AltoEncabezado - minY;
                foreach (var c in contenido)
                    c.Location = new Point(c.Left + dx, c.Top + dy);

                int ancho = Math.Max(maxX - minX + MargenTarjeta * 2, 420);
                tarjeta.Size = new Size(ancho, maxY - minY + AltoEncabezado + MargenTarjeta * 2);
            }

            tarjeta.BackColor = Tarjeta;
            tarjeta.Padding = Padding.Empty;
            AgregarEncabezado(tarjeta, titulo, subtitulo);
            tarjeta.Paint += (_, e) =>
            {
                using var pen = new Pen(Borde);
                e.Graphics.DrawRectangle(pen, 0, 0, tarjeta.Width - 1, tarjeta.Height - 1);
            };

            void Centrar()
            {
                const int margenExterior = 24;
                var area = form.ClientSize;
                int x = Math.Max(margenExterior, (area.Width - tarjeta.Width) / 2);
                int y = tarjeta.Height + margenExterior * 2 <= area.Height
                    ? Math.Max(margenExterior, (area.Height - tarjeta.Height) / 3)
                    : margenExterior;
                tarjeta.Location = new Point(x + form.AutoScrollPosition.X, y + form.AutoScrollPosition.Y);
                form.AutoScrollMinSize = new Size(tarjeta.Width + margenExterior * 2, tarjeta.Height + margenExterior * 2);
            }

            form.Resize += (_, _) => Centrar();
            form.Shown += (_, _) =>
            {
                // Empieza en el primer campo editable (el de más arriba) y con la pantalla desde arriba.
                var primerCampo = tarjeta.Controls.Cast<Control>()
                    .Where(c => (c is TextBox t && !t.ReadOnly) || c is ComboBox || c is DateTimePicker)
                    .Where(c => c.Enabled && c.Visible)
                    .OrderBy(c => c.Top).ThenBy(c => c.Left)
                    .FirstOrDefault();
                if (primerCampo != null)
                    form.ActiveControl = primerCampo;
                form.AutoScrollPosition = Point.Empty;
                Centrar();
            };
            Centrar();
            OrdenarTabulacion(form);
        }

        /// <summary>
        /// Ordena la tecla Tab según la posición en pantalla: de arriba abajo y, dentro de la
        /// misma fila, de izquierda a derecha. Se aplica también a los contenedores internos.
        /// </summary>
        public static void OrdenarTabulacion(Control contenedor)
        {
            const int toleranciaFila = 12; // controles casi a la misma altura cuentan como una fila
            var pendientes = contenedor.Controls.Cast<Control>().OrderBy(c => c.Top).ToList();
            int indice = 0;
            while (pendientes.Count > 0)
            {
                int topFila = pendientes[0].Top;
                var fila = pendientes.Where(c => c.Top - topFila <= toleranciaFila).OrderBy(c => c.Left).ToList();
                foreach (var c in fila)
                {
                    c.TabIndex = indice++;
                    pendientes.Remove(c);
                }
            }
            foreach (Control c in contenedor.Controls)
                if (c.HasChildren)
                    OrdenarTabulacion(c);
        }

        /// <summary>
        /// Fija un orden de Tab explícito (para pantallas con varias columnas). Los controles
        /// que no se nombran quedan después, en su orden actual.
        /// </summary>
        public static void OrdenarTabulacion(params Control[] orden)
        {
            if (orden.Length == 0) return;
            var contenedor = orden[0].Parent;
            int indice = 0;
            foreach (var c in orden)
                c.TabIndex = indice++;
            if (contenedor == null) return;
            foreach (var c in contenedor.Controls.Cast<Control>().Where(c => !orden.Contains(c)).OrderBy(c => c.TabIndex).ToList())
                c.TabIndex = indice++;
        }

        private static void AgregarEncabezado(Panel tarjeta, string titulo, string subtitulo)
        {
            var lblTitulo = new Label
            {
                AutoSize = true,
                Text = titulo,
                Font = FuenteTitulo,
                ForeColor = Primario,
                Location = new Point(MargenTarjeta - 3, MargenTarjeta - 8),
            };
            var lblSubtitulo = new Label
            {
                AutoSize = true,
                Text = subtitulo,
                Font = FuenteSubtitulo,
                ForeColor = TextoSecundario,
                Location = new Point(MargenTarjeta - 1, MargenTarjeta + 26),
            };
            var linea = new Panel
            {
                BackColor = Borde,
                Location = new Point(MargenTarjeta, MargenTarjeta + AltoEncabezado - 18),
                Size = new Size(tarjeta.Width - MargenTarjeta * 2, 1),
            };
            tarjeta.Controls.Add(lblTitulo);
            tarjeta.Controls.Add(lblSubtitulo);
            tarjeta.Controls.Add(linea);
        }

        /// <summary>Aplica colores y fuentes del tema a un contenedor y todos sus controles.</summary>
        public static void EstilizarControles(Control contenedor)
        {
            foreach (Control c in contenedor.Controls)
            {
                switch (c)
                {
                    case Button b:
                        EstilizarBoton(b, EstiloSegunTexto(b.Text));
                        break;

                    case TextBox t:
                        t.Font = FuenteCampo;
                        t.ForeColor = Texto;
                        t.BorderStyle = BorderStyle.FixedSingle;
                        t.BackColor = t.ReadOnly || !t.Enabled ? CampoSoloLectura : Color.White;
                        if (t.Name.Contains("clave", StringComparison.OrdinalIgnoreCase) ||
                            t.Name.Contains("contra", StringComparison.OrdinalIgnoreCase))
                            t.UseSystemPasswordChar = true;
                        break;

                    case ComboBox cb:
                        cb.Font = FuenteCampo;
                        cb.ForeColor = Texto;
                        break;

                    case DateTimePicker d:
                        d.Font = FuenteCampo;
                        d.CalendarTitleBackColor = Primario;
                        d.CalendarTitleForeColor = Color.White;
                        break;

                    case Label l:
                        // Las etiquetas que el diseño ya tenía grandes son títulos de sección.
                        bool esSeccion = l.Font.Size >= 11F ||
                                         l.Text.StartsWith("Datos", StringComparison.OrdinalIgnoreCase);
                        l.Font = esSeccion ? FuenteSeccion : FuenteEtiqueta;
                        l.ForeColor = esSeccion ? Primario : TextoSecundario;
                        l.BackColor = Color.Transparent;
                        break;

                    case PictureBox p:
                        p.BackColor = CampoSoloLectura;
                        p.BorderStyle = BorderStyle.FixedSingle;
                        break;

                    case Panel panel when panel.Height <= 2 || panel.Width <= 2:
                        panel.BackColor = Borde; // líneas separadoras
                        break;

                    default:
                        if (c.HasChildren)
                            EstilizarControles(c);
                        break;
                }
            }
        }

        public static void EstilizarBoton(Button b, EstiloBoton estilo = EstiloBoton.Primario)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.Font = FuenteBoton;
            b.Cursor = Cursors.Hand;
            b.UseVisualStyleBackColor = false;
            if (b.Height < AltoMinimoBoton)
            {
                // Crece hacia arriba y abajo por igual para no tapar lo que tiene debajo.
                int extra = AltoMinimoBoton - b.Height;
                b.Top -= extra / 2;
                b.Height = AltoMinimoBoton;
            }

            if (estilo == EstiloBoton.Secundario)
            {
                b.BackColor = Color.White;
                b.ForeColor = Primario;
                b.FlatAppearance.BorderColor = Primario;
                b.FlatAppearance.BorderSize = 1;
                b.FlatAppearance.MouseOverBackColor = PrimarioSuave;
                b.FlatAppearance.MouseDownBackColor = Color.FromArgb(205, 226, 247);
            }
            else if (estilo == EstiloBoton.Peligro)
            {
                b.BackColor = Peligro;
                b.ForeColor = Color.White;
                b.FlatAppearance.BorderSize = 0;
                b.FlatAppearance.MouseOverBackColor = PeligroOscuro;
                b.FlatAppearance.MouseDownBackColor = PeligroOscuro;
            }
            else
            {
                b.BackColor = Primario;
                b.ForeColor = Color.White;
                b.FlatAppearance.BorderSize = 0;
                b.FlatAppearance.MouseOverBackColor = PrimarioOscuro;
                b.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 74, 140);
            }
        }

        private static EstiloBoton EstiloSegunTexto(string texto)
        {
            var t = texto.Replace("&", "").ToLowerInvariant();
            if (TextosPeligro.Any(t.Contains)) return EstiloBoton.Peligro;
            if (TextosSecundarios.Any(t.Contains)) return EstiloBoton.Secundario;
            return EstiloBoton.Primario;
        }

        /// <summary>Colores de la barra de menú y sus desplegables.</summary>
        public class ColoresMenu : ProfessionalColorTable
        {
            public override Color MenuStripGradientBegin => Primario;
            public override Color MenuStripGradientEnd => Primario;
            public override Color MenuItemSelected => PrimarioSuave;
            public override Color MenuItemSelectedGradientBegin => PrimarioOscuro;
            public override Color MenuItemSelectedGradientEnd => PrimarioOscuro;
            public override Color MenuItemPressedGradientBegin => PrimarioOscuro;
            public override Color MenuItemPressedGradientEnd => PrimarioOscuro;
            public override Color MenuItemBorder => Color.Transparent;
            public override Color MenuBorder => Borde;
            public override Color ToolStripDropDownBackground => Color.White;
            public override Color ImageMarginGradientBegin => Color.White;
            public override Color ImageMarginGradientMiddle => Color.White;
            public override Color ImageMarginGradientEnd => Color.White;
            public override Color SeparatorDark => Borde;
            public override Color StatusStripGradientBegin => Color.White;
            public override Color StatusStripGradientEnd => Color.White;
        }

        /// <summary>
        /// Renderizador del menú: texto blanco en la barra azul y texto oscuro en los desplegables.
        /// </summary>
        public class RenderizadorMenu : ToolStripProfessionalRenderer
        {
            public RenderizadorMenu() : base(new ColoresMenu()) { RoundedEdges = false; }

            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
            {
                bool enBarra = e.Item.Owner is MenuStrip;
                e.TextColor = enBarra ? Color.White : (e.Item.Selected ? Primario : Texto);
                base.OnRenderItemText(e);
            }

            protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
            {
                e.ArrowColor = e.Item?.Owner is MenuStrip ? Color.White : Texto;
                base.OnRenderArrow(e);
            }
        }
    }
}
