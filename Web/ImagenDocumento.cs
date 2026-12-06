using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Web.UI.WebControls;
using Image = System.Drawing.Image;

namespace Web
{
    /// <summary>
    /// Prepara los archivos subidos (fotos, cédula, acta, carta, firma) antes de enviarlos a la API.
    /// Una foto de celular puede pesar 5–12 MB; enviada tal cual, en base64, varias de ellas superan
    /// el límite de 30 MB por petición de las APIs. Las imágenes se reducen (máx. 1600 px por lado,
    /// JPEG calidad 85), que suele quedar entre 150 y 500 KB sin perder legibilidad.
    /// </summary>
    public static class ImagenDocumento
    {
        public const int LadoMaximo = 1600;
        private const long CalidadJpeg = 85L;
        public const int TamanoMaximoPdfMb = 10;

        /// <summary>
        /// Lee el archivo de un FileUpload. Devuelve false con un mensaje si no es válido.
        /// Si no se subió archivo, devuelve true con <paramref name="datos"/> en null.
        /// </summary>
        public static bool TryLeer(FileUpload archivo, string nombre, bool permitirPdf,
                                   out byte[] datos, out string error)
        {
            datos = null;
            error = null;
            if (archivo == null || !archivo.HasFile)
                return true;

            bool esPdf = Path.GetExtension(archivo.FileName).Equals(".pdf", StringComparison.OrdinalIgnoreCase);
            if (esPdf)
            {
                if (!permitirPdf)
                {
                    error = $"{nombre}: debe ser una imagen (JPG, PNG…), no un PDF.";
                    return false;
                }
                if (archivo.PostedFile.ContentLength > TamanoMaximoPdfMb * 1024 * 1024)
                {
                    error = $"{nombre}: el PDF pesa más de {TamanoMaximoPdfMb} MB. Escanéelo con menos resolución o súbalo como imagen.";
                    return false;
                }
                datos = archivo.FileBytes;
                return true;
            }

            try
            {
                datos = Preparar(archivo.FileBytes);
                return true;
            }
            catch (Exception)
            {
                error = $"{nombre}: el archivo no es una imagen válida.";
                return false;
            }
        }

        /// <summary>Reduce la imagen y la convierte a JPEG.</summary>
        public static byte[] Preparar(byte[] imagen)
        {
            using (var entrada = new MemoryStream(imagen))
            using (var original = Image.FromStream(entrada, true, true))
            {
                CorregirOrientacion(original);

                double escala = Math.Min(1.0, (double)LadoMaximo / Math.Max(original.Width, original.Height));
                int ancho = Math.Max(1, (int)Math.Round(original.Width * escala));
                int alto = Math.Max(1, (int)Math.Round(original.Height * escala));

                using (var reducida = new Bitmap(ancho, alto, PixelFormat.Format24bppRgb))
                {
                    using (var g = Graphics.FromImage(reducida))
                    {
                        g.Clear(Color.White); // fondo blanco para PNG con transparencia
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.SmoothingMode = SmoothingMode.HighQuality;
                        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        g.DrawImage(original, 0, 0, ancho, alto);
                    }

                    var codificador = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);
                    using (var parametros = new EncoderParameters(1))
                    using (var salida = new MemoryStream())
                    {
                        parametros.Param[0] = new EncoderParameter(Encoder.Quality, CalidadJpeg);
                        reducida.Save(salida, codificador, parametros);
                        return salida.ToArray();
                    }
                }
            }
        }

        /// <summary>Las fotos de celular guardan la rotación en EXIF; sin esto saldrían de lado.</summary>
        private static void CorregirOrientacion(Image imagen)
        {
            const int Orientacion = 0x0112;
            if (!imagen.PropertyIdList.Contains(Orientacion)) return;

            var valor = imagen.GetPropertyItem(Orientacion)?.Value;
            if (valor == null || valor.Length == 0) return;

            RotateFlipType giro;
            switch (valor[0])
            {
                case 2: giro = RotateFlipType.RotateNoneFlipX; break;
                case 3: giro = RotateFlipType.Rotate180FlipNone; break;
                case 4: giro = RotateFlipType.Rotate180FlipX; break;
                case 5: giro = RotateFlipType.Rotate90FlipX; break;
                case 6: giro = RotateFlipType.Rotate90FlipNone; break;
                case 7: giro = RotateFlipType.Rotate270FlipX; break;
                case 8: giro = RotateFlipType.Rotate270FlipNone; break;
                default: return;
            }
            imagen.RotateFlip(giro);
            imagen.RemovePropertyItem(Orientacion);
        }
    }
}
