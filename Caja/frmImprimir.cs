using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Drawing.Text;
using System.Globalization;
using System.Text;
using Newtonsoft.Json.Linq;

namespace Caja
{
    /// <summary>
    /// Imprime la página de datos de un pasaporte aprobado y lo marca como «Impreso»,
    /// que es el estado que pide la entrega.
    /// </summary>
    public partial class frmImprimir : Form
    {
        // Libreta ID-3: 125 × 88 mm. La impresora trabaja en centésimas de pulgada.
        private const float AnchoMm = 125f, AltoMm = 88f;
        private static readonly SizeF TamanoImpreso = new(AnchoMm / 25.4f * 100f, AltoMm / 25.4f * 100f);

        private JObject? _pasaporte;
        private JObject? _solicitud;
        private Image? _foto;
        private Image? _firma;

        public frmImprimir()
        {
            InitializeComponent();
            btnImprimir.Enabled = false;
        }

        private int Numero => (int?)_pasaporte?["pasNumero"] ?? 0;

        private async void btnBuscar_Click(object sender, EventArgs e) => await BuscarAsync();

        private async Task BuscarAsync()
        {
            Limpiar();
            if (!int.TryParse(txtPasaporte.Text.Trim(), out int numero) || numero <= 0)
            {
                MessageBox.Show("Escriba el número del pasaporte que va a imprimir.", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPasaporte.Focus();
                return;
            }

            try
            {
                UseWaitCursor = true;
                using var client = PasaporteServicio.CrearCliente();
                _pasaporte = await PasaporteServicio.ObtenerAsync(client, $"api/Pasaporte/{numero}");
                if (_pasaporte == null)
                {
                    MessageBox.Show($"No existe el pasaporte {numero}.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if ((int?)_pasaporte["solNumero"] is int sol)
                    _solicitud = await PasaporteServicio.ObtenerAsync(client, $"api/Solicitud/{sol}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo consultar el pasaporte: " + ex.Message, Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            finally
            {
                UseWaitCursor = false;
            }

            _foto = Imagen(_solicitud?["solFoto"]);
            _firma = Imagen(_pasaporte["pasFirma"]);
            MostrarVista();
        }

        /// <summary>Dibuja la vista previa y explica qué se puede hacer según el estado.</summary>
        private void MostrarVista()
        {
            if (_pasaporte == null) return;

            var vista = new Bitmap(1250, 880);
            using (var g = Graphics.FromImage(vista))
                DibujarPagina(g, new RectangleF(0, 0, vista.Width, vista.Height));
            pbVista.Image?.Dispose();
            pbVista.Image = vista;

            string estado = (string?)_pasaporte["pasEstado"] ?? "sin estado";
            if (PasaporteServicio.EstaEn(_pasaporte, PasaporteServicio.Entregado))
                lblEstado.Text = $"Estado: {estado}. Este pasaporte ya se entregó y no se vuelve a imprimir.";
            else if (PasaporteServicio.EstaEn(_pasaporte, PasaporteServicio.Anulado))
                lblEstado.Text = $"Estado: {estado}. Un pasaporte anulado no se imprime.";
            else if (PasaporteServicio.EstaEn(_pasaporte, PasaporteServicio.Impreso))
                lblEstado.Text = $"Estado: {estado}. Ya se imprimió; puede reimprimirlo si la impresión salió mal.";
            else
                lblEstado.Text = $"Estado: {estado}. Revise los datos y pulse Imprimir.";

            btnImprimir.Enabled = PasaporteServicio.FaltaImprimir(_pasaporte) ||
                                  PasaporteServicio.EstaEn(_pasaporte, PasaporteServicio.Impreso);
        }

        private async void btnImprimir_Click(object sender, EventArgs e)
        {
            if (_pasaporte == null)
            {
                MessageBox.Show("Busque primero el pasaporte.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (PasaporteServicio.EstaEn(_pasaporte, PasaporteServicio.Impreso) &&
                MessageBox.Show($"El pasaporte {Numero} ya se imprimió. ¿Desea reimprimirlo?", Text,
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            using var documento = CrearDocumento();
            using var dialogo = new PrintDialog { Document = documento, UseEXDialog = true, AllowSomePages = false };
            if (dialogo.ShowDialog(this) != DialogResult.OK) return;

            await ImprimirAsync(documento);
        }

        private PrintDocument CrearDocumento()
        {
            var documento = new PrintDocument { DocumentName = $"Pasaporte {Numero}" };
            documento.PrintPage += (_, e) =>
            {
                var origen = e.MarginBounds.Location;
                DibujarPagina(e.Graphics!, new RectangleF(origen.X, origen.Y, TamanoImpreso.Width, TamanoImpreso.Height));
                e.HasMorePages = false;
            };
            return documento;
        }

        /// <summary>Envía el documento a la impresora y deja el pasaporte en «Impreso».</summary>
        private async Task ImprimirAsync(PrintDocument documento)
        {
            try
            {
                documento.Print();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo imprimir: " + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (PasaporteServicio.EstaEn(_pasaporte!, PasaporteServicio.Impreso))
            {
                MessageBox.Show($"Pasaporte {Numero} reimpreso.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string estadoAnterior = (string?)_pasaporte!["pasEstado"] ?? "";
            bool marcado;
            try
            {
                using var client = PasaporteServicio.CrearCliente();
                marcado = await PasaporteServicio.CambiarEstadoAsync(client, _pasaporte, PasaporteServicio.Impreso);
            }
            catch (Exception)
            {
                marcado = false;
            }

            if (marcado)
            {
                MessageBox.Show($"Pasaporte {Numero} impreso. Ya puede entregarse en «Entregar Pasaporte».", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                _pasaporte["pasEstado"] = estadoAnterior;
                MessageBox.Show("El pasaporte se imprimió, pero no se pudo marcar como impreso. Pulse Imprimir otra vez.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            MostrarVista();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Limpiar();
            txtPasaporte.Clear();
            txtPasaporte.Focus();
        }

        private void Limpiar()
        {
            _pasaporte = null;
            _solicitud = null;
            _foto?.Dispose();
            _foto = null;
            _firma?.Dispose();
            _firma = null;
            pbVista.Image?.Dispose();
            pbVista.Image = null;
            btnImprimir.Enabled = false;
            lblEstado.Text = "Busque un pasaporte para ver cómo quedará impreso.";
        }

        // ---------------------------------------------------------------- dibujo de la página de datos

        /// <summary>
        /// Dibuja la página de datos en el rectángulo dado. Las medidas van en milímetros de la libreta,
        /// así la misma rutina sirve para la vista previa (píxeles) y para la impresora.
        /// </summary>
        private void DibujarPagina(Graphics g, RectangleF area)
        {
            float mm = area.Width / AnchoMm;
            RectangleF R(float x, float y, float w, float h) => new(area.X + x * mm, area.Y + y * mm, w * mm, h * mm);
            Font Fuente(string familia, float alto, FontStyle estilo = FontStyle.Regular) => new(familia, alto * mm, estilo, GraphicsUnit.World);

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            var p = _pasaporte!;
            var s = _solicitud;
            var (codigo, pais) = Paises.Separar((string?)p["pasCodigoPais"] + " - " + (string?)p["pasNacionalidad"]);
            string nacionalidad = (string?)p["pasNacionalidad"] ?? pais;

            // Fondo con un guilloche suave y franja superior.
            using (var fondo = new SolidBrush(Color.FromArgb(244, 247, 251))) g.FillRectangle(fondo, area);
            using (var linea = new Pen(Color.FromArgb(26, 0, 117, 214), 0.25f * mm))
                for (float i = -AltoMm; i < AnchoMm; i += 3.2f)
                    g.DrawBezier(linea, R(i, 88, 0, 0).Location, R(i + 20, 50, 0, 0).Location,
                        R(i + 40, 40, 0, 0).Location, R(i + 70, 0, 0, 0).Location);
            using (var franja = new SolidBrush(Tema.Primario)) g.FillRectangle(franja, R(0, 0, AnchoMm, 11));

            using (var fTitulo = Fuente("Bahnschrift", 4.2f, FontStyle.Bold))
            using (var fPais = Fuente("Bahnschrift", 3.2f))
            {
                g.DrawString("PASAPORTE · PASSPORT", fTitulo, Brushes.White, R(5, 2.6f, 80, 6).Location);
                var derecha = new StringFormat { Alignment = StringAlignment.Far };
                g.DrawString(nacionalidad.ToUpper(CultureInfo.CurrentCulture), fPais, Brushes.White, R(5, 3.4f, 115, 6), derecha);
            }

            // Foto y firma.
            var marcoFoto = R(5, 15, 32, 40);
            using (var blanco = new SolidBrush(Color.White)) g.FillRectangle(blanco, marcoFoto);
            if (_foto != null) DibujarCubriendo(g, _foto, marcoFoto);
            using (var borde = new Pen(Tema.Borde, 0.3f * mm)) g.DrawRectangle(borde, marcoFoto.X, marcoFoto.Y, marcoFoto.Width, marcoFoto.Height);

            using var fEtiqueta = Fuente("Segoe UI", 1.9f);
            using var fValor = Fuente("Segoe UI Semibold", 3.1f);
            using var bEtiqueta = new SolidBrush(Tema.TextoSecundario);
            using var bValor = new SolidBrush(Color.FromArgb(16, 42, 76));

            void Campo(float x, float y, string etiqueta, string? valor)
            {
                g.DrawString(etiqueta, fEtiqueta, bEtiqueta, R(x, y, 0, 0).Location);
                g.DrawString(string.IsNullOrWhiteSpace(valor) ? "—" : valor, fValor, bValor, R(x, y + 2.3f, 0, 0).Location);
            }

            g.DrawString("Firma del titular / Holder's signature", fEtiqueta, bEtiqueta, R(5, 57, 0, 0).Location);
            if (_firma != null) g.DrawImage(_firma, Ajustar(_firma.Size, R(5, 60, 32, 8)));

            DateTime? nacimiento = PasaporteServicio.Fecha(s?["solFechaNacimiento"]);
            DateTime? expedicion = PasaporteServicio.Fecha(p["pasFechaExpedicion"]);
            DateTime? vence = PasaporteServicio.Fecha(p["pasFechaExpiracion"]);
            string sexo = ((string?)s?["solSexo"] ?? "").Trim().ToUpperInvariant();

            Campo(42, 14, "Tipo / Type", "P");
            Campo(62, 14, "Código / Code", codigo);
            Campo(86, 14, "Pasaporte Nº / Passport No.", Numero.ToString("D9"));
            Campo(42, 22.5f, "Apellidos / Surname", ((string?)s?["solApellido"])?.ToUpper(CultureInfo.CurrentCulture));
            Campo(42, 31, "Nombres / Given names", ((string?)s?["solNombre"])?.ToUpper(CultureInfo.CurrentCulture));
            Campo(42, 39.5f, "Nacionalidad / Nationality", nacionalidad);
            Campo(42, 48, "Fecha de nacimiento / Date of birth", nacimiento?.ToString("dd/MM/yyyy"));
            Campo(98, 48, "Sexo / Sex", sexo);
            Campo(42, 56.5f, "Lugar de nacimiento / Place of birth", (string?)s?["solLugarNacimiento"]);
            Campo(42, 65f - 0.5f, "Expedición / Issue", expedicion?.ToString("dd/MM/yyyy"));
            Campo(75, 65f - 0.5f, "Vencimiento / Expiry", vence?.ToString("dd/MM/yyyy"));

            // Zona de lectura mecánica (MRZ), dos líneas de 44 caracteres.
            using (var blanco = new SolidBrush(Color.White)) g.FillRectangle(blanco, R(0, 72, AnchoMm, 16));
            var (linea1, linea2) = Mrz(codigo, (string?)s?["solApellido"], (string?)s?["solNombre"], Numero, nacimiento, sexo, vence);
            using var fMrz = Fuente("Consolas", 3.9f);
            g.DrawString(linea1, fMrz, Brushes.Black, R(4, 74, 0, 0).Location);
            g.DrawString(linea2, fMrz, Brushes.Black, R(4, 80.5f, 0, 0).Location);
        }

        private static void DibujarCubriendo(Graphics g, Image imagen, RectangleF destino)
        {
            // Recorta la foto para llenar el marco sin deformarla.
            float escala = Math.Max(destino.Width / imagen.Width, destino.Height / imagen.Height);
            float w = destino.Width / escala, h = destino.Height / escala;
            var origen = new RectangleF((imagen.Width - w) / 2, (imagen.Height - h) / 2, w, h);
            g.DrawImage(imagen, destino, origen, GraphicsUnit.Pixel);
        }

        private static RectangleF Ajustar(Size tamano, RectangleF caja)
        {
            float escala = Math.Min(caja.Width / tamano.Width, caja.Height / tamano.Height);
            return new RectangleF(caja.X, caja.Y, tamano.Width * escala, tamano.Height * escala);
        }

        private static Image? Imagen(JToken? valor)
        {
            string? base64 = valor?.Type == JTokenType.String ? (string?)valor : null;
            if (string.IsNullOrEmpty(base64)) return null;
            try
            {
                using var ms = new MemoryStream(Convert.FromBase64String(base64));
                using var original = Image.FromStream(ms);
                return new Bitmap(original);
            }
            catch (Exception)
            {
                return null; // un archivo que no es imagen (p. ej. PDF) no se dibuja
            }
        }

        // ---------------------------------------------------------------- MRZ (ICAO 9303, TD3)

        internal static (string Linea1, string Linea2) Mrz(string codigo, string? apellidos, string? nombres,
            int numero, DateTime? nacimiento, string sexo, DateTime? vence)
        {
            string pais = Relleno(MrzTexto(codigo), 3);
            string nombre = MrzTexto(apellidos) + "<<" + MrzTexto(nombres);
            string linea1 = Relleno("P<" + pais + nombre, 44);

            string num = Relleno(numero.ToString("D9"), 9);
            string fnac = nacimiento?.ToString("yyMMdd") ?? "<<<<<<";
            string fexp = vence?.ToString("yyMMdd") ?? "<<<<<<";
            string sx = sexo == "M" || sexo == "F" ? sexo : "<";
            string personal = new('<', 14);

            string parte1 = num + Digito(num);
            string parte2 = fnac + Digito(fnac);
            string parte3 = fexp + Digito(fexp);
            string parte4 = personal + Digito(personal);
            string compuesto = Digito(parte1 + parte2 + parte3 + parte4);
            string linea2 = parte1 + pais + parte2 + sx + parte3 + parte4 + compuesto;
            return (linea1, linea2);
        }

        /// <summary>Letras sin tildes en mayúscula; espacios y guiones pasan a «&lt;».</summary>
        private static string MrzTexto(string? texto)
        {
            var sb = new StringBuilder();
            foreach (char c in (texto ?? "").Trim().Normalize(NormalizationForm.FormD))
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
                char m = char.ToUpperInvariant(c);
                if (m is >= 'A' and <= 'Z' or >= '0' and <= '9') sb.Append(m);
                else if (m is ' ' or '-' or '\'') sb.Append('<');
            }
            return sb.ToString();
        }

        private static string Relleno(string texto, int largo) =>
            texto.Length >= largo ? texto[..largo] : texto + new string('<', largo - texto.Length);

        /// <summary>Dígito de control: pesos 7-3-1; letras A=10 … Z=35; «&lt;» vale 0.</summary>
        private static string Digito(string datos)
        {
            int[] pesos = { 7, 3, 1 };
            int suma = 0;
            for (int i = 0; i < datos.Length; i++)
            {
                char c = datos[i];
                int valor = char.IsDigit(c) ? c - '0' : c is >= 'A' and <= 'Z' ? c - 'A' + 10 : 0;
                suma += valor * pesos[i % 3];
            }
            return (suma % 10).ToString();
        }
    }
}
