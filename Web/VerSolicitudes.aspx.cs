using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web.UI;
using Newtonsoft.Json;

namespace Web
{
    public partial class VerSolicitudes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Verificar autenticación al cargar la página
                if (Session["UsuarioAutenticado"] == null || !(bool)Session["UsuarioAutenticado"])
                {
                    Response.Redirect("Login.aspx");
                }
            }
        }

        protected async void Button1_Click(object sender, EventArgs e)
        {
            if (Session["Usuario"] == null)
            {
                Label1.Text = "Error: No se pudo identificar al usuario. Vuelva a iniciar sesión.";
                Label1.CssClass = "resultado aviso aviso-error";
                return;
            }

            int usuarioNum = (int)Session["Usuario"];

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7004/");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(
                    new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

                try
                {
                    // Obtener todas las solicitudes
                    HttpResponseMessage response = await client.GetAsync("api/Solicitud");

                    if (response.IsSuccessStatusCode)
                    {
                        string jsonResponse = await response.Content.ReadAsStringAsync();
                        var solicitudes = JsonConvert.DeserializeObject<List<Solicitud>>(jsonResponse);

                        // Filtrar por usuNum
                        var solicitudesFiltradas = solicitudes
                            .Where(s => s.usuNum == usuarioNum)
                            .OrderByDescending(s => s.solFechaNacimiento)
                            .ToList();

                        if (solicitudesFiltradas.Any())
                        {
                            var sb = new System.Text.StringBuilder();
                            sb.AppendLine("<h3>Sus solicitudes</h3>");
                            sb.AppendLine("<table>");
                            sb.AppendLine("<tr><th>Número</th><th>Estado</th><th>Fecha de nacimiento</th><th>Tipo</th></tr>");

                            foreach (var sol in solicitudesFiltradas)
                            {
                                sb.AppendLine($"<tr><td>{sol.solNumero}</td><td>{Estado(sol.solEstado)}</td><td>{sol.solFechaNacimiento:dd/MM/yyyy}</td><td>{sol.solTipo}</td></tr>");
                            }

                            sb.AppendLine("</table>");
                            Label1.CssClass = "resultado";
                            Label1.Text = sb.ToString();
                        }
                        else
                        {
                            Label1.Text = "Todavía no tiene solicitudes. Puede crear una desde «Solicitar pasaporte».";
                            Label1.CssClass = "resultado aviso";
                        }
                    }
                    else
                    {
                        Label1.Text = "Error al cargar solicitudes. Intente nuevamente.";
                        Label1.CssClass = "resultado aviso aviso-error";
                    }
                }
                catch (Exception ex)
                {
                    Label1.Text = $"Error: {ex.Message}";
                    Label1.CssClass = "resultado aviso aviso-error";
                }
            }
        }

        /// <summary>Etiqueta de color para el estado (Pendiente, Aprobada, Denegada…).</summary>
        internal static string Estado(string estado)
        {
            string texto = string.IsNullOrWhiteSpace(estado) ? "Sin estado" : estado.Trim();
            string clase = new string(texto.ToLowerInvariant()
                .Normalize(System.Text.NormalizationForm.FormD)
                .Where(char.IsLetter).ToArray());
            return $"<span class=\"estado estado-{clase}\">{System.Web.HttpUtility.HtmlEncode(texto)}</span>";
        }

        public class Solicitud
        {
            public int solNumero { get; set; }
            public string solEstado { get; set; }
            public DateTime solFechaNacimiento { get; set; }
            public string solTipo { get; set; }
            public int? usuNum { get; set; }
            public int? empNum { get; set; }
        }
    }
}
