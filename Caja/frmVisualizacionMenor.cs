using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Caja
{
    public partial class frmVisualizacionMenor : Form
    {
        public frmVisualizacionMenor()
        {
            InitializeComponent();
            // Tab: búsqueda, columna del menor, columna del tutor y al final los botones.
            Load += (_, _) => Tema.OrdenarTabulacion(txtIdSolicitud, btnCargar, txtCedula, txtCorreo, txtTelefono,
                txtOficina, txtRazon, txtNombre, txtApellido, txtDireccion, dtpFechaNacimiento, txtLugarNacimiento,
                txtPaisNacimiento, txtSexo, txtTipo, txtMotivoRenovacion, txtNombreTutor, txtApellidoTutor,
                txtDireccionTutor, dtpFechaNacimientoTutor, txtPaisTutor, txtCartaAutorizacion,
                btnAprobar, btnDenegar, btnCancelar);
            txtCartaAutorizacion.DoubleClick += txtCartaAutorizacion_DoubleClick;
        }

        private async Task<JObject?> ObtenerUsuarioPorCedula(string cedula)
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

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiadorControles.LimpiarControlesEnPanel(panel1);
            txtIdSolicitud.Focus();
        }

        private async void btnAprobar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtIdSolicitud.Text, out int solicitudId))
            {
                MessageBox.Show("Cargue primero una solicitud con un número válido.");
                return;
            }

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7004/");

                // Paso 1: Obtener la solicitud actual
                HttpResponseMessage response = await client.GetAsync($"api/Solicitud/{solicitudId}");

                if (response.IsSuccessStatusCode)
                {
                    string jsonSolicitud = await response.Content.ReadAsStringAsync();

                    // Paso 2: Deserializar
                    var solicitud = JsonConvert.DeserializeObject<dynamic>(jsonSolicitud);

                    // Paso 3: Cambiar el estado
                    solicitud.solEstado = "Aprobada"; // igual que en adultos: el panel y los reportes cuentan "Aprobada"

                    // Paso 4: Volver a serializar
                    var nuevoJson = JsonConvert.SerializeObject(solicitud);
                    var content = new StringContent(nuevoJson, Encoding.UTF8, "application/json");

                    // Paso 5: Enviar PUT con la solicitud modificada
                    var putResponse = await client.PutAsync($"api/Solicitud/{solicitudId}", content);

                    if (putResponse.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Solicitud aprobada exitosamente.");

                        // Crear el objeto pasaporte
                        // 1. Obtener la cédula desde la solicitud
                        // La solicitud ya trae el usuario que la hizo; si no, se busca por la cédula.
                        int usuNum;
                        if (solicitud.usuNum != null && (int)solicitud.usuNum > 0)
                        {
                            usuNum = (int)solicitud.usuNum;
                        }
                        else
                        {
                            var usuario = await ObtenerUsuarioPorCedula(solicitud.solCedula.ToString());
                            if (usuario == null)
                            {
                                MessageBox.Show("No se encontró el usuario de la solicitud; no se creó el pasaporte.");
                                return;
                            }
                            usuNum = Convert.ToInt32(usuario["usuNum"]);
                        }

                        // El país viene como "DOM - Dominicana"; si no trae guion se usa el texto completo.
                        string[] partesPais = txtPaisNacimiento.Text.Split('-');
                        string codigoPais = partesPais[0].Trim();
                        string nacionalidad = partesPais.Length > 1 ? partesPais[1].Trim() : partesPais[0].Trim();

                        var nuevoPasaporte = new
                        {
                            solNumero = solicitudId,
                            usuNum = usuNum,
                            pasCodigoPais = codigoPais,
                            pasNacionalidad = nacionalidad,
                            pasFechaExpedicion = DateTime.Now.ToString("yyyy-MM-dd"),
                            pasFechaExpiracion = DateTime.Now.AddYears(10).ToString("yyyy-MM-dd"),
                            // La firma se agrega después; enviar un texto que no es base64 hace que la API responda 400.
                            pasEstado = "Por imprimir"
                        };

                        // 4. Serializar y enviar el pasaporte
                        var pasaporteJson = JsonConvert.SerializeObject(nuevoPasaporte);
                        var pasaporteContent = new StringContent(pasaporteJson, Encoding.UTF8, "application/json");

                        HttpResponseMessage pasaporteResponse = await client.PostAsync("api/Pasaporte", pasaporteContent);

                        if (pasaporteResponse.IsSuccessStatusCode)
                        {
                            string mensajePasaporte = "Pasaporte creado exitosamente.";
                            if (PasaporteServicio.EsRenovacion((string?)solicitud.solMotivoRenovacion))
                            {
                                // Una renovación reemplaza al pasaporte anterior: el viejo deja de valer.
                                try
                                {
                                    var anulados = await PasaporteServicio.AnularAnterioresAsync(client, usuNum,
                                        (string)solicitud.solNombre, (string)solicitud.solApellido,
                                        PasaporteServicio.Fecha((JToken)solicitud.solFechaNacimiento) ?? DateTime.MinValue, solicitudId);
                                    if (anulados.Count > 0)
                                        mensajePasaporte += Environment.NewLine + $"Por ser una renovación se anuló el pasaporte anterior ({string.Join(", ", anulados)}).";
                                }
                                catch (Exception ex)
                                {
                                    mensajePasaporte += Environment.NewLine + "No se pudo anular el pasaporte anterior: " + ex.Message;
                                }
                            }
                            MessageBox.Show(mensajePasaporte);
                        }
                        else
                        {
                            MessageBox.Show($"Error al crear el pasaporte: {pasaporteResponse.StatusCode}");
                        }


                        foreach (System.Windows.Forms.Control ctrl in panel1.Controls)
                        {
                            if (ctrl is System.Windows.Forms.TextBox tb)
                            {
                                bool eraReadOnly = tb.ReadOnly;
                                tb.ReadOnly = false;
                                tb.Clear();
                                tb.ReadOnly = eraReadOnly;
                            }
                            else if (ctrl is System.Windows.Forms.PictureBox pic)
                            {
                                pic.Image = null;
                            }
                            else if (ctrl is System.Windows.Forms.DateTimePicker dtp)
                            {
                                dtp.Value = DateTime.Now;
                            }
                        }

                    }
                    else
                    {
                        MessageBox.Show($"Error al aprobar la solicitud: {putResponse.StatusCode}");
                    }
                }
                else
                {
                    MessageBox.Show("No se pudo obtener la solicitud.");
                }
            }
        }

        private async void btnDenegar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtIdSolicitud.Text, out int solicitudId))
            {
                MessageBox.Show("Cargue primero una solicitud con un número válido.");
                return;
            }

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7004/");

                // Paso 1: Obtener la solicitud actual
                HttpResponseMessage response = await client.GetAsync($"api/Solicitud/{solicitudId}");

                if (response.IsSuccessStatusCode)
                {
                    string jsonSolicitud = await response.Content.ReadAsStringAsync();

                    // Paso 2: Deserializar
                    var solicitud = JsonConvert.DeserializeObject<dynamic>(jsonSolicitud);

                    // Paso 3: Cambiar el estado a Denegada
                    solicitud.solEstado = "Denegada";

                    // Paso 4: Volver a serializar
                    var nuevoJson = JsonConvert.SerializeObject(solicitud);
                    var content = new StringContent(nuevoJson, Encoding.UTF8, "application/json");

                    // Paso 5: Enviar PUT con la solicitud modificada
                    var putResponse = await client.PutAsync($"api/Solicitud/{solicitudId}", content);

                    if (putResponse.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Solicitud denegada exitosamente.");
                        foreach (System.Windows.Forms.Control ctrl in panel1.Controls)
                        {
                            if (ctrl is System.Windows.Forms.TextBox tb)
                            {
                                bool eraReadOnly = tb.ReadOnly;
                                tb.ReadOnly = false;
                                tb.Clear();
                                tb.ReadOnly = eraReadOnly;
                            }
                            else if (ctrl is System.Windows.Forms.PictureBox pic)
                            {
                                pic.Image = null;
                            }
                            else if (ctrl is System.Windows.Forms.DateTimePicker dtp)
                            {
                                dtp.Value = DateTime.Now;
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show($"Error al denegar la solicitud: {putResponse.StatusCode}");
                    }
                }
                else
                {
                    MessageBox.Show("No se pudo obtener la solicitud.");
                }

                LimpiadorControles.LimpiarControlesEnPanel(panel1);
            }
        }

        private async void btnCargar_Click(object sender, EventArgs e)
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7004/");

                // ID ingresado por el usuario
                int idSolicitud;
                if (!int.TryParse(txtIdSolicitud.Text, out idSolicitud))
                {
                    MessageBox.Show("Ingrese un ID válido.");
                    return;
                }

                // Realizar la petición GET
                HttpResponseMessage response = await client.GetAsync($"api/Solicitud/{idSolicitud}");

                if (response.IsSuccessStatusCode)
                {
                    var jsonRespuesta = await response.Content.ReadAsStringAsync();

                    // Definir clase para deserializar la respuesta (ajústala según el modelo real del backend)
                    var solicitud = JsonConvert.DeserializeObject<dynamic>(jsonRespuesta);

                    // Llenar campos (esto depende del modelo exacto del JSON que recibas)
                    txtNombre.Text = solicitud.solNombre;
                    txtApellido.Text = solicitud.solApellido;
                    txtCorreo.Text = solicitud.solCorreo;
                    txtTelefono.Text = solicitud.solTelefono;
                    txtOficina.Text = solicitud.solOficina;
                    txtRazon.Text = solicitud.solRazon;
                    txtCedula.Text = solicitud.solCedula;
                    txtDireccion.Text = solicitud.solDireccion;
                    txtLugarNacimiento.Text = solicitud.solLugarNacimiento;
                    txtPaisNacimiento.Text = solicitud.solPaisNacimiento;
                    txtSexo.Text = solicitud.solSexo;
                    txtTipo.Text = solicitud.solTipo;
                    txtMotivoRenovacion.Text = solicitud.solMotivoRenovacion;
                    dtpFechaNacimiento.Value = DateTime.Parse((string)solicitud.solFechaNacimiento);
                    dtpFechaNacimiento.Enabled = false;

                    // Mostrar imágenes (opcional si vienen en base64)
                    pbFoto.Image = ImagenDesdeBase64(solicitud.solFoto);

                    pbFotoCedula.Image = ImagenDesdeBase64(solicitud.solFotoCedula);

                    pbActaNacimiento.Image = ImagenDesdeBase64(solicitud.solActaNac);
                }
                else
                {
                    MessageBox.Show($"No se encontró la solicitud. Código: {response.StatusCode}");
                    return;
                }
            }


            // Datos del tutor. api/DatosTutor/{id} busca por número de TUTOR, no de solicitud,
            // así que se trae la lista y se filtra por la solicitud.
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7004/");

                try
                {
                    int solNumero = int.Parse(txtIdSolicitud.Text);

                    HttpResponseMessage response = await client.GetAsync("api/DatosTutor");
                    if (!response.IsSuccessStatusCode)
                    {
                        MessageBox.Show($"No se pudieron obtener los datos del tutor ({(int)response.StatusCode}).");
                        return;
                    }

                    var tutores = JArray.Parse(await response.Content.ReadAsStringAsync());
                    var tutor = tutores.Children<JObject>()
                        .Where(x => (int?)x["solNumero"] == solNumero)
                        .OrderByDescending(x => (int?)x["tutNumero"])
                        .FirstOrDefault();

                    if (tutor == null)
                    {
                        MessageBox.Show("Esta solicitud no tiene datos de tutor registrados.");
                        return;
                    }

                    txtNombreTutor.Text = (string?)tutor["tutNombre"];
                    txtApellidoTutor.Text = (string?)tutor["tutApellido"];
                    txtDireccionTutor.Text = (string?)tutor["tutDireccion"];
                    txtPaisTutor.Text = (string?)tutor["tutPaisNacimiento"];
                    if (DateTime.TryParse((string?)tutor["tutFechaNacimiento"], out var fechaTutor))
                        dtpFechaNacimientoTutor.Value = fechaTutor;

                    MostrarCarta((string?)tutor["tutCartaAutorizacion"]);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al obtener los datos del tutor: " + ex.Message);
                }
            }
        }

        private byte[]? _carta;

        /// <summary>Indica qué se adjuntó como carta; con doble clic se abre con el visor del sistema.</summary>
        private void MostrarCarta(string? base64)
        {
            _carta = string.IsNullOrEmpty(base64) ? null : Convert.FromBase64String(base64);
            if (_carta == null || _carta.Length == 0)
            {
                txtCartaAutorizacion.Text = "No se adjuntó carta";
                return;
            }
            string tipo = EsPdf(_carta) ? "PDF" : "Imagen";
            txtCartaAutorizacion.Text = $"{tipo} adjunto ({_carta.Length / 1024.0:0.#} KB). Doble clic para abrir.";
        }

        private static bool EsPdf(byte[] datos) =>
            datos.Length > 4 && datos[0] == '%' && datos[1] == 'P' && datos[2] == 'D' && datos[3] == 'F';

        private void txtCartaAutorizacion_DoubleClick(object? sender, EventArgs e)
        {
            if (_carta == null || _carta.Length == 0) return;
            try
            {
                string ruta = Path.Combine(Path.GetTempPath(),
                    $"carta_solicitud_{txtIdSolicitud.Text.Trim()}{(EsPdf(_carta) ? ".pdf" : ".jpg")}");
                File.WriteAllBytes(ruta, _carta);
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(ruta) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo abrir la carta: " + ex.Message);
            }
        }

        /// <summary>
        /// Convierte base64 en imagen. Se copia a un Bitmap porque GDI+ necesita el flujo abierto
        /// mientras la imagen exista, y aquí el MemoryStream se cierra enseguida.
        /// </summary>
        private static Image? ImagenDesdeBase64(object? valor)
        {
            string? base64 = valor?.ToString();
            if (string.IsNullOrEmpty(base64)) return null;
            using var ms = new MemoryStream(Convert.FromBase64String(base64));
            using var original = Image.FromStream(ms);
            return new Bitmap(original);
        }
    }
}
