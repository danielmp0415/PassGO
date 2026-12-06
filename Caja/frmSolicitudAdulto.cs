using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using System.Collections;
using Newtonsoft.Json.Linq;
using System.Configuration;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;


namespace Caja
{
    public partial class frmSolicitudAdulto : Form
    {

        private IEndpointInstance _endpoint;

        public frmSolicitudAdulto()
        {
            InitializeComponent();
            // Load ya se enlaza en el diseñador; enlazarlo aquí también duplicaba la lista de países.

        }

        private async Task<JObject> ObtenerUsuarioPorCedula(string cedula)
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7004/");

                try
                {
                    HttpResponseMessage response = await client.GetAsync("api/Usuario");

                    if (response.IsSuccessStatusCode)
                    {
                        string jsonResultado = await response.Content.ReadAsStringAsync();

                        // Deserializamos el array de usuarios
                        JArray usuarios = JArray.Parse(jsonResultado);

                        // Buscamos el usuario con la cédula
                        foreach (JObject usuario in usuarios)
                        {
                            if (usuario["usuCedula"]?.ToString() == cedula)
                            {
                                return usuario; // Retorna el usuario encontrado
                            }
                        }

                        MessageBox.Show("No se encontró ningún usuario con esa cédula.");
                        return null;
                    }
                    else
                    {
                        MessageBox.Show($"Error al obtener los usuarios: {response.StatusCode}");
                        return null;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                    return null;
                }
            }
        }
        string cadena = ConfigurationManager.ConnectionStrings["ConexionBD"].ConnectionString;

        private async void btnAceptar_Click(object sender, EventArgs e)
        {
        

            if (!ValidarAntesDeEnviar()) return;

            string cedula = txtCedula.Text.Trim();
            var usuario = await ObtenerUsuarioPorCedula(cedula);
            if (usuario == null) return;

            string? motivoInvalido = await PasaporteServicio.ValidarMotivoAsync(Convert.ToInt32(usuario["usuNum"]),
                txtNombre.Text.Trim(), txtApellido.Text.Trim(), dtpFechaNacimiento.Value.Date,
                cbMotivoRenovacion.SelectedItem?.ToString());
            if (motivoInvalido != null)
            {
                MessageBox.Show(motivoInvalido, "Motivo de la solicitud", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7004/");

                // Validaciones mínimas
                if (cbSexo.SelectedItem == null)
                {
                    MessageBox.Show("Debe seleccionar el sexo.");
                    return;
                }



                string fotoBase64 = Convert.ToBase64String(foto);
                string fotoCedulaBase64 = Convert.ToBase64String(fotoCedula);
                string actaNacimientoBase64 = Convert.ToBase64String(actaNacimiento);

                // Crear objeto con los datos (rellena con tus valores reales)

                var nuevaSolicitud = new
                {
                    solCedula = txtCedula.Text,
                    solCorreo = txtCorreo.Text,
                    solTelefono = txtTelefono.Text,
                    solOficina = txtOficina.Text,
                    solRazon = txtRazon.Text,
                    solNombre = txtNombre.Text,
                    solApellido = txtApellido.Text,
                    solDireccion = txtDireccion.Text,
                    solFechaNacimiento = dtpFechaNacimiento.Value.ToString("yyyy-MM-dd"),  // DateTimePicker
                    solLugarNacimiento = txtLugarNacimiento.Text,
                    solPaisNacimiento = Paises.Normalizar(cbPaisNacimiento.Text),
                    solSexo = cbSexo.SelectedItem.ToString(),
                    solTipo = cbTipo.SelectedItem.ToString(),
                    solFoto = fotoBase64,           // base64 de imagen (puede ser desde un OpenFileDialog)
                    solActaNac = actaNacimientoBase64,
                    solFotoCedula = fotoCedulaBase64,
                    solMotivoRenovacion = cbMotivoRenovacion.SelectedItem.ToString(),
                    solEstado = "Enviada",
                    usuNum = Convert.ToInt32(usuario["usuNum"]),// tengoq ue ver como lo manejo
                    empNum = (object)DBNull.Value // tengoq ue ver como lo manejo
                };

                var json = JsonConvert.SerializeObject(nuevaSolicitud);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response;
                try
                {
                    client.Timeout = TimeSpan.FromMinutes(2);
                    response = await client.PostAsync("api/Solicitud", content);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se pudo enviar la solicitud: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (response.IsSuccessStatusCode)
                {
                    // La respuesta incluye las imágenes en base64: no se muestra entera.
                    string resultado = await response.Content.ReadAsStringAsync();
                    string numero = NumeroSolicitud(resultado);
                    MessageBox.Show("Solicitud enviada con éxito." + (numero != "" ? $"\nNúmero de solicitud: {numero}" : ""),
                        "Solicitud enviada", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    //// aqui pa borrar todo 
                    //foreach (Control ctrl in panel1.Controls)
                    //{
                    //    if (ctrl is TextBox)
                    //    {
                    //        ((TextBox)ctrl).Clear();
                    //    }
                    //    else if (ctrl is ComboBox)
                    //    {
                    //        // Establece el índice seleccionado en -1 (ninguna selección)
                    //        ((ComboBox)ctrl).SelectedIndex = -1;
                    //    }
                    //    else if (ctrl is PictureBox)
                    //    {
                    //        // Limpia la imagen del PictureBox
                    //        ((PictureBox)ctrl).Image = null;
                    //    }
                    //    else if (ctrl is DateTimePicker)
                    //    {
                    //        // Establece la fecha actual
                    //        ((DateTimePicker)ctrl).Value = DateTime.Now;
                    //    }
                    //    // Si el control contiene otros controles, los recorre recursivamente

                    //}

                }
                else
                {
                    MessageBox.Show(MensajeErrorEnvio(response), "Error al enviar la solicitud",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return; // sin solicitud no se genera factura
                }
            }

            string tipoSolicitud = cbTipo.SelectedItem?.ToString();
            int montoFactura = tipoSolicitud == "Normal" ? 1500 : 2000;

            var result = MessageBox.Show("¿Desea generar una factura?", "Generar Factura", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                // Generate the invoice
                GenerarFactura(tipoSolicitud, montoFactura);
            }
            LimpiadorControles.LimpiarControlesEnPanel(panel1);

        }


        private void GenerarFactura(string tipoSolicitud, int montoFactura)
        {
            // Create a SaveFileDialog to specify where to save the PDF
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "PDF Files (*.pdf)|*.pdf";
                saveFileDialog.Title = "Guardar Factura";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = saveFileDialog.FileName;

                    // Generate the PDF using iText
                    using (var writer = new iText.Kernel.Pdf.PdfWriter(filePath))
                    {
                        var pdf = new iText.Kernel.Pdf.PdfDocument(writer);
                        var document = new iText.Layout.Document(pdf);

                        // Set up a bold font
                        var boldFont = iText.Kernel.Font.PdfFontFactory.CreateFont(iText.IO.Font.Constants.StandardFonts.HELVETICA_BOLD);

                        // Add business-style invoice content
                        document.Add(new iText.Layout.Element.Paragraph("Factura")
                            .SetFont(boldFont)
                            .SetFontSize(20));
                        document.Add(new iText.Layout.Element.Paragraph($"Fecha: {DateTime.Now:yyyy-MM-dd}"));
                        document.Add(new iText.Layout.Element.Paragraph($"Nombre: {txtNombre.Text} {txtApellido.Text}"));
                        document.Add(new iText.Layout.Element.Paragraph($"Cédula: {txtCedula.Text}"));
                        document.Add(new iText.Layout.Element.Paragraph($"Correo: {txtCorreo.Text}"));
                        document.Add(new iText.Layout.Element.Paragraph($"Teléfono: {txtTelefono.Text}"));
                        document.Add(new iText.Layout.Element.Paragraph($"Tipo de Solicitud: {tipoSolicitud}"));
                        document.Add(new iText.Layout.Element.Paragraph($"Monto: ${montoFactura}"));

                        document.Close();
                    }

                    // Open the Windows print dialog
                    System.Diagnostics.Process.Start("explorer.exe", filePath);
                }
            }
        }

        private byte[] foto, fotoCedula, actaNacimiento;

        /// <summary>Comprueba los datos obligatorios antes de enviar, para no fallar a mitad del envío.</summary>
        private bool ValidarAntesDeEnviar()
        {
            string? falta =
                string.IsNullOrWhiteSpace(txtCedula.Text) ? "la cédula" :
                Paises.Normalizar(cbPaisNacimiento.Text) == null ? "el país de nacimiento (elíjalo de la lista)" :
                cbSexo.SelectedItem == null ? "el sexo" :
                cbTipo.SelectedItem == null ? "el tipo de solicitud" :
                cbMotivoRenovacion.SelectedItem == null ? "el motivo" :
                foto == null || pbFoto.Image == null ? "la foto del solicitante" :
                fotoCedula == null || pbFotoCedula.Image == null ? "la foto de la cédula" :
                actaNacimiento == null || pbActaNacimiento.Image == null ? "el acta de nacimiento" :
                null;

            if (falta != null)
            {
                MessageBox.Show($"Falta {falta}.", "Datos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private static string MensajeErrorEnvio(HttpResponseMessage response) =>
            response.StatusCode == System.Net.HttpStatusCode.RequestEntityTooLarge
                ? "Los archivos adjuntos son demasiado grandes para enviarlos. Use imágenes o PDF más livianos."
                : $"El servidor respondió con un error ({(int)response.StatusCode} {response.ReasonPhrase}).";

        private static string NumeroSolicitud(string json)
        {
            try { return JObject.Parse(json)["solNumero"]?.ToString() ?? ""; }
            catch { return ""; }
        }


        private async void frmSolicitudAdulto_Load(object sender, EventArgs e)
        {
            cbPaisNacimiento.Items.AddRange(Paises.Lista());
            // Escribiendo "Rep" o "DOM" se sugiere el país.
            cbPaisNacimiento.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cbPaisNacimiento.AutoCompleteSource = AutoCompleteSource.ListItems;
            var endpointConfiguration = new EndpointConfiguration("WindowsFormClient");
            var transport = endpointConfiguration.UseTransport<LearningTransport>();
            transport.StorageDirectory(@"C:\NServiceBusQueues");

            endpointConfiguration.UseSerialization<SystemJsonSerializer>();

            var routing = transport.Routing();
            routing.RouteToEndpoint(typeof(ApiRequestCommand), "ApiDispatcher");

            _endpoint = await Endpoint.Start(endpointConfiguration);

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiadorControles.LimpiarControlesEnPanel(panel1);
            txtCedula.Focus();

        }

        private void btnFoto_Click(object sender, EventArgs e)
        {
            var imagen = ImagenDocumento.Seleccionar(pbFoto, "Seleccionar foto del solicitante");
            if (imagen != null)
                foto = imagen;
        }

        private void btnActaNacimiento_Click(object sender, EventArgs e)
        {
            var imagen = ImagenDocumento.Seleccionar(pbActaNacimiento, "Seleccionar acta de nacimiento");
            if (imagen != null)
                actaNacimiento = imagen;
        }

        private void btnFotoCedula_Click(object sender, EventArgs e)
        {
            var imagen = ImagenDocumento.Seleccionar(pbFotoCedula, "Seleccionar foto de la cédula");
            if (imagen != null)
                fotoCedula = imagen;
        }

        private void cbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
