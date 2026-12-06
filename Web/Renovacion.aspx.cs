using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Web
{
    public partial class Renovacion : Page
    {
        private const string UrlApi = "https://localhost:7004/";

        /// <summary>Años de vigencia del pasaporte renovado (igual que los emitidos en el sistema).</summary>
        private const int AniosVigencia = 6;

        private class PasaporteApi
        {
            public int pasNumero { get; set; }
            public int? solNumero { get; set; }
            public int? usuNum { get; set; }
            public string pasCodigoPais { get; set; }
            public string pasNacionalidad { get; set; }
            public DateTime? pasFechaExpedicion { get; set; }
            public DateTime? pasFechaExpiracion { get; set; }
            public string pasEstado { get; set; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UsuarioAutenticado"] == null || !(bool)Session["UsuarioAutenticado"] || Session["Usuario"] == null)
            {
                Response.Redirect("Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
                RegisterAsyncTask(new PageAsyncTask(CargarPasaportesAsync));
        }

        /// <summary>Llena la lista con los pasaportes del ciudadano conectado.</summary>
        private async Task CargarPasaportesAsync()
        {
            List<PasaporteApi> pasaportes;
            try
            {
                pasaportes = await ObtenerPasaportesDelUsuarioAsync();
            }
            catch (Exception ex)
            {
                MostrarError("No se pudieron cargar sus pasaportes: " + ex.Message);
                btnRenovar.Enabled = false;
                return;
            }

            ddlPasaporte.Items.Clear();
            if (pasaportes.Count == 0)
            {
                ddlPasaporte.Items.Add(new ListItem("No tiene pasaportes emitidos", ""));
                ddlPasaporte.Enabled = false;
                btnRenovar.Enabled = false;
                MostrarError("Para renovar necesita un pasaporte emitido. Si es su primer pasaporte, use «Solicitar pasaporte».");
                return;
            }

            foreach (var p in pasaportes)
            {
                string vence = p.pasFechaExpiracion.HasValue ? p.pasFechaExpiracion.Value.ToString("dd/MM/yyyy") : "sin fecha";
                ddlPasaporte.Items.Add(new ListItem(
                    $"Pasaporte {p.pasNumero} ({p.pasEstado ?? "sin estado"}), vence el {vence}",
                    p.pasNumero.ToString()));
            }

            // Se propone el que vence primero, que suele ser el que se quiere renovar.
            var propuesto = pasaportes.OrderBy(p => p.pasFechaExpiracion ?? DateTime.MaxValue).First();
            ddlPasaporte.SelectedValue = propuesto.pasNumero.ToString();
            Prellenar(propuesto);
        }

        protected async void ddlPasaporte_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                var seleccionado = await BuscarPasaporteSeleccionadoAsync();
                if (seleccionado != null)
                    Prellenar(seleccionado);
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo leer el pasaporte elegido: " + ex.Message);
            }
        }

        /// <summary>Copia la nacionalidad y el país del pasaporte anterior y propone las fechas del nuevo.</summary>
        private void Prellenar(PasaporteApi anterior)
        {
            txtNacionalidad.Text = anterior.pasNacionalidad ?? "";
            txtPais.Text = anterior.pasCodigoPais ?? "";
            txtFechaExpedicion.Text = DateTime.Today.ToString("yyyy-MM-dd");
            txtFechaExpiracion.Text = DateTime.Today.AddYears(AniosVigencia).ToString("yyyy-MM-dd");
        }

        protected async void btnRenovar_Click(object sender, EventArgs e)
        {
            lblResultado.Text = "";
            lblError.Text = "";
            try
            {
                if (!fuFirma.HasFile)
                {
                    MostrarError("Debe adjuntar una firma digital.");
                    return;
                }

                // La firma se reduce antes de enviarla (ver ImagenDocumento).
                if (!ImagenDocumento.TryLeer(fuFirma, "Firma digital", false, out byte[] firma, out string errorArchivo))
                {
                    MostrarError(errorArchivo);
                    return;
                }

                // Se vuelve a comprobar en el servidor que el pasaporte elegido sea del usuario.
                var anterior = await BuscarPasaporteSeleccionadoAsync();
                if (anterior == null || !anterior.solNumero.HasValue)
                {
                    MostrarError("Elija el pasaporte que desea renovar.");
                    return;
                }

                using (HttpClient client = new HttpClient { BaseAddress = new Uri(UrlApi) })
                {
                    var pasaporte = new
                    {
                        solNumero = anterior.solNumero.Value,   // la solicitud del pasaporte que se renueva
                        usuNum = (int)Session["Usuario"],
                        pasCodigoPais = txtPais.Text.Trim(),
                        pasNacionalidad = txtNacionalidad.Text.Trim(),
                        pasFechaExpedicion = txtFechaExpedicion.Text,
                        pasFechaExpiracion = txtFechaExpiracion.Text,
                        pasFirma = Convert.ToBase64String(firma),
                        pasEstado = "Renovado"
                    };

                    string json = JsonConvert.SerializeObject(pasaporte);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync("api/Pasaporte", content);

                    if (response.IsSuccessStatusCode)
                    {
                        // El pasaporte nuevo reemplaza al anterior, que deja de valer.
                        bool anulado = await AnularAsync(client, anterior.pasNumero);
                        await CargarPasaportesAsync();
                        lblError.Text = "";
                        lblResultado.Text = $"Renovación registrada a partir del pasaporte {anterior.pasNumero}. " +
                            (anulado
                                ? $"El pasaporte {anterior.pasNumero} quedó anulado; el nuevo se imprimirá en la oficina."
                                : $"No se pudo anular el pasaporte {anterior.pasNumero}: avise en la oficina al recoger el nuevo.");
                    }
                    else
                    {
                        MostrarError(response.StatusCode == System.Net.HttpStatusCode.RequestEntityTooLarge
                            ? "La imagen de la firma es demasiado grande. Use una más liviana."
                            : "No se pudo registrar la renovación (" + (int)response.StatusCode + "). Intente de nuevo.");
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarError("Error al renovar el pasaporte: " + ex.Message);
            }
        }

        /// <summary>Marca un pasaporte como anulado conservando el resto de sus datos (incluida la firma).</summary>
        private static async Task<bool> AnularAsync(HttpClient client, int pasNumero)
        {
            try
            {
                HttpResponseMessage r = await client.GetAsync($"api/Pasaporte/{pasNumero}");
                if (!r.IsSuccessStatusCode) return false;
                JObject pasaporte = JObject.Parse(await r.Content.ReadAsStringAsync());
                pasaporte["pasEstado"] = "Anulado";
                var contenido = new StringContent(pasaporte.ToString(Formatting.None), Encoding.UTF8, "application/json");
                return (await client.PutAsync($"api/Pasaporte/{pasNumero}", contenido)).IsSuccessStatusCode;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private async Task<PasaporteApi> BuscarPasaporteSeleccionadoAsync()
        {
            if (!int.TryParse(ddlPasaporte.SelectedValue, out int pasNumero))
                return null;
            var pasaportes = await ObtenerPasaportesDelUsuarioAsync();
            return pasaportes.FirstOrDefault(p => p.pasNumero == pasNumero);
        }

        private async Task<List<PasaporteApi>> ObtenerPasaportesDelUsuarioAsync()
        {
            int usuNum = (int)Session["Usuario"];
            using (HttpClient client = new HttpClient { BaseAddress = new Uri(UrlApi), Timeout = TimeSpan.FromSeconds(20) })
            {
                HttpResponseMessage response = await client.GetAsync("api/Pasaporte");
                response.EnsureSuccessStatusCode();
                string json = await response.Content.ReadAsStringAsync();
                var todos = JsonConvert.DeserializeObject<List<PasaporteApi>>(json) ?? new List<PasaporteApi>();
                // Un pasaporte anulado (por ejemplo, ya renovado) no se puede volver a renovar.
                return todos.Where(p => p.usuNum == usuNum)
                            .Where(p => !string.Equals(p.pasEstado, "Anulado", StringComparison.OrdinalIgnoreCase))
                            .OrderByDescending(p => p.pasFechaExpedicion)
                            .ToList();
            }
        }

        private void MostrarError(string mensaje)
        {
            lblResultado.Text = "";
            lblError.Text = mensaje;
        }
    }
}
