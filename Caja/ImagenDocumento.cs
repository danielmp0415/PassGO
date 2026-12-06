using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Caja
{
    /// <summary>
    /// Carga las imágenes de los documentos (foto, cédula, acta, carta) y las prepara para enviarlas.
    /// Una foto de celular puede pesar 5–12 MB; enviada tal cual, tres de ellas en base64 superan el
    /// límite de 30 MB por petición de las APIs. Aquí se reducen a un tamaño razonable (máx. 1600 px por
    /// lado, JPEG calidad 85), que suele quedar entre 150 y 500 KB sin perder legibilidad.
    /// </summary>
    public static class ImagenDocumento
    {
        public const int LadoMaximo = 1600;
        private const long CalidadJpeg = 85L;
        public const long TamanoMaximoPdf = 10L * 1024 * 1024;

        public const string FiltroImagenes =
            "Imágenes (*.jpg; *.jpeg; *.png; *.bmp; *.gif; *.tif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.tif;*.tiff";

        /// <summary>
        /// Abre el selector de archivos, muestra la imagen elegida en el PictureBox y devuelve sus bytes
        /// ya reducidos. Devuelve null si el usuario cancela o si el archivo no es una imagen válida.
        /// </summary>
        public static byte[]? Seleccionar(PictureBox destino, string titulo)
        {
            using var dialogo = new OpenFileDialog { Title = titulo, Filter = FiltroImagenes };
            if (dialogo.ShowDialog() != DialogResult.OK)
                return null;

            try
            {
                var (bytes, vista) = Preparar(dialogo.FileName);
                MostrarEn(destino, vista);
                return bytes;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo cargar la imagen. Verifique que el archivo sea una imagen válida.\n\n" + ex.Message,
                    "Imagen no válida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
        }

        /// <summary>
        /// Lee un documento que puede ser PDF o imagen. Las imágenes se reducen; los PDF se envían tal cual
        /// si no pasan de <see cref="TamanoMaximoPdf"/>.
        /// </summary>
        public static byte[]? LeerDocumento(string ruta)
        {
            if (Path.GetExtension(ruta).Equals(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                var tamano = new FileInfo(ruta).Length;
                if (tamano > TamanoMaximoPdf)
                {
                    MessageBox.Show($"El PDF pesa {tamano / 1024.0 / 1024.0:0.#} MB. El máximo permitido es " +
                                    $"{TamanoMaximoPdf / 1024 / 1024} MB.\nPuede escanearlo con menos resolución o adjuntarlo como imagen.",
                        "Archivo demasiado grande", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
                return File.ReadAllBytes(ruta);
            }

            var (bytes, vista) = Preparar(ruta);
            vista.Dispose();
            return bytes;
        }

        /// <summary>Reduce la imagen y la convierte a JPEG. Devuelve los bytes y una copia para mostrar.</summary>
        public static (byte[] Bytes, Image Vista) Preparar(string ruta)
        {
            // Se lee a memoria para no dejar el archivo bloqueado mientras la app está abierta.
            using var flujo = new MemoryStream(File.ReadAllBytes(ruta));
            using var original = Image.FromStream(flujo, useEmbeddedColorManagement: true, validateImageData: true);

            CorregirOrientacion(original);

            double escala = Math.Min(1.0, (double)LadoMaximo / Math.Max(original.Width, original.Height));
            int ancho = Math.Max(1, (int)Math.Round(original.Width * escala));
            int alto = Math.Max(1, (int)Math.Round(original.Height * escala));

            var reducida = new Bitmap(ancho, alto, PixelFormat.Format24bppRgb);
            using (var g = Graphics.FromImage(reducida))
            {
                g.Clear(Color.White); // fondo blanco para PNG con transparencia
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.DrawImage(original, 0, 0, ancho, alto);
            }

            var codificador = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);
            using var parametros = new EncoderParameters(1);
            parametros.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, CalidadJpeg);

            using var salida = new MemoryStream();
            reducida.Save(salida, codificador, parametros);
            return (salida.ToArray(), reducida);
        }

        private static void MostrarEn(PictureBox destino, Image vista)
        {
            var anterior = destino.Image;
            destino.ImageLocation = null;
            destino.SizeMode = PictureBoxSizeMode.Zoom;
            destino.Image = vista;
            anterior?.Dispose();
        }

        /// <summary>
        /// Las fotos de celular guardan la rotación en los metadatos EXIF; sin esto saldrían de lado.
        /// </summary>
        private static void CorregirOrientacion(Image imagen)
        {
            const int Orientacion = 0x0112;
            if (!imagen.PropertyIdList.Contains(Orientacion)) return;

            var valor = imagen.GetPropertyItem(Orientacion)?.Value;
            if (valor == null || valor.Length == 0) return;

            RotateFlipType giro = valor[0] switch
            {
                2 => RotateFlipType.RotateNoneFlipX,
                3 => RotateFlipType.Rotate180FlipNone,
                4 => RotateFlipType.Rotate180FlipX,
                5 => RotateFlipType.Rotate90FlipX,
                6 => RotateFlipType.Rotate90FlipNone,
                7 => RotateFlipType.Rotate270FlipX,
                8 => RotateFlipType.Rotate270FlipNone,
                _ => RotateFlipType.RotateNoneFlipNone,
            };
            if (giro != RotateFlipType.RotateNoneFlipNone)
            {
                imagen.RotateFlip(giro);
                imagen.RemovePropertyItem(Orientacion);
            }
        }
    }
}
