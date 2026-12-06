using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web.UI;
using Newtonsoft.Json;

namespace Web
{
    public partial class MisPasaportes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["UsuarioAutenticado"] == null || !(bool)Session["UsuarioAutenticado"])
                {
                    Response.Redirect("Login.aspx");
                }
            }
        }

        protected async void btnConsultar_Click(object sender, EventArgs e)
        {
            if (Session["Usuario"] == null)
            {
                lblResultado.Text = "Error: No se pudo identificar al usuario. Vuelva a iniciar sesión.";
                lblResultado.CssClass = "resultado aviso aviso-error";
                return;
            }

            int usuarioNum = (int)Session["Usuario"];

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7004/");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

                try
                {
                    HttpResponseMessage response = await client.GetAsync("api/Pasaporte");

                    if (response.IsSuccessStatusCode)
                    {
                        string jsonResponse = await response.Content.ReadAsStringAsync();
                        var pasaportes = JsonConvert.DeserializeObject<List<Pasaporte>>(jsonResponse);

                        var misPasaportes = pasaportes
                            .Where(p => p.usuNum == usuarioNum)
                            .OrderByDescending(p => p.pasFechaExpedicion)
                            .ToList();

                        if (misPasaportes.Any())
                        {
                            var sb = new System.Text.StringBuilder();
                            sb.AppendLine("<h3>Pasaportes emitidos</h3>");
                            sb.AppendLine("<table>");
                            sb.AppendLine("<tr><th>Solicitud</th><th>Nacionalidad</th><th>País</th><th>Expedición</th><th>Expiración</th><th>Estado</th></tr>");

                            foreach (var p in misPasaportes)
                            {
                                sb.AppendLine($"<tr><td>{p.solNumero}</td><td>{p.pasNacionalidad}</td><td>{p.pasCodigoPais}</td><td>{p.pasFechaExpedicion:dd/MM/yyyy}</td><td>{p.pasFechaExpiracion:dd/MM/yyyy}</td><td>{VerSolicitudes.Estado(p.pasEstado)}</td></tr>");
                            }

                            sb.AppendLine("</table>");
                            lblResultado.CssClass = "resultado";
                            lblResultado.Text = sb.ToString();
                        }
                        else
                        {
                            lblResultado.Text = "Todavía no tiene pasaportes emitidos. Aparecerán aquí cuando su solicitud sea aprobada.";
                            lblResultado.CssClass = "resultado aviso";
                        }
                    }
                    else
                    {
                        lblResultado.Text = "Error al obtener los datos. Intente nuevamente.";
                        lblResultado.CssClass = "resultado aviso aviso-error";
                    }
                }
                catch (Exception ex)
                {
                    lblResultado.Text = "Error: " + ex.Message;
                    lblResultado.CssClass = "resultado aviso aviso-error";
                }
            }
        }

        public class Pasaporte
        {
            public int solNumero { get; set; }
            public int usuNum { get; set; }
            public string pasCodigoPais { get; set; }
            public string pasNacionalidad { get; set; }
            public DateTime pasFechaExpedicion { get; set; }
            public DateTime pasFechaExpiracion { get; set; }
            public string pasFirma { get; set; }
            public string pasEstado { get; set; }
        }
    }
}
