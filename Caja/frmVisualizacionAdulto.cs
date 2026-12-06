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
using Microsoft.VisualBasic.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NServiceBus.Logging;

namespace Caja
{
    public partial class frmVisualizacionAdulto : Form
    {
        public frmVisualizacionAdulto()
        {
            InitializeComponent();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiadorControles.LimpiarControlesEnPanel(panel1);
            txtIdSolicitud.Focus();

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
                    solicitud.solEstado = "Aprobada";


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
                                MessageBox.Show("La solicitud quedó aprobada, pero no se encontró su usuario y no se creó el pasaporte.");
                                return;
                            }
                            usuNum = Convert.ToInt32(usuario["usuNum"]);
                        }

                        // El país viene como "DOM - Dominicana": el código va en PAS_CODIGO_PAIS (máx. 10
                        // caracteres) y el nombre en PAS_NACIONALIDAD. Con el texto completo la base de datos
                        // rechazaba el pasaporte (error 500).
                        string[] partesPais = txtPaisNacimiento.Text.Split('-');
                        string codigoPais = partesPais[0].Trim();
                        string nacionalidad = partesPais.Length > 1 ? partesPais[1].Trim() : partesPais[0].Trim();
                        if (codigoPais.Length > 10) codigoPais = codigoPais.Substring(0, 10);

                        var nuevoPasaporte = new
                        {
                            solNumero = solicitudId,
                            usuNum = usuNum,
                            pasCodigoPais = codigoPais,
                            pasNacionalidad = nacionalidad,
                            pasFechaExpedicion = DateTime.Now.ToString("yyyy-MM-dd"),
                            pasFechaExpiracion = DateTime.Now.AddYears(10).ToString("yyyy-MM-dd"),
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
                        //log.Warn($"Error al aprobar solicitud ID {solicitudId}. Status: {putResponse.StatusCode}");

                    }
                }
                else
                {
                    MessageBox.Show("No se pudo obtener la solicitud.");
                    //log.Warn($"Error al obtener la solicitud ID {solicitudId}");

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
                        //log.Warn($"Error al denegar la  solicitud ID {solicitudId}. Status: {putResponse.StatusCode}");

                    }
                }
                else
                {
                    MessageBox.Show("No se pudo obtener la solicitud.");
                    //log.Warn($"No se pudo obtener la solicitud ID {solicitudId}");

                }

            }
            LimpiadorControles.LimpiarControlesEnPanel(panel1);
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
                }
            }
        }
    }
}
