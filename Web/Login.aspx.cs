using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web.UI;
using Newtonsoft.Json;
using System.Web;
using System.Web.UI.WebControls;

namespace Web
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // "Salir" en la barra superior lleva a Login.aspx?salir=1: se cierra la sesión.
            if (!IsPostBack && Request.QueryString["salir"] == "1")
            {
                Session.Clear();
                lblResultado.CssClass = "aviso aviso-ok";
                lblResultado.Text = "Cerró la sesión. Hasta pronto.";
            }
        }

        protected async void btnLogin_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string clave = txtClave.Text.Trim();

            // Validación básica
            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(clave))
            {
                lblResultado.CssClass = "aviso aviso-error";
                lblResultado.Text = "Por favor ingrese usuario y clave.";
                return;
            }

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7004/");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(
                    new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

                try
                {
                    // Obtener todos los usuarios
                    HttpResponseMessage response = await client.GetAsync("api/Usuario");

                    if (response.IsSuccessStatusCode)
                    {
                        string jsonResponse = await response.Content.ReadAsStringAsync();
                        var usuarios = JsonConvert.DeserializeObject<List<Usuario>>(jsonResponse);

                        var usuarioEncontrado = usuarios.FirstOrDefault(u =>
                            u.usuCedula.Equals(usuario, StringComparison.OrdinalIgnoreCase) &&
                            u.usuClave == clave);

                        if (usuarioEncontrado != null)
                        {
                            // Guardar información del usuario en sesión
                            Session["UsuarioAutenticado"] = true;
                            Session["Usuario"] = usuarioEncontrado.usuNum;

                            // Redirigir correctamente sin cortar el proceso
                            Response.Redirect("Home.aspx", false);
                            Context.ApplicationInstance.CompleteRequest();
                            return;
                        }
                        else
                        {
                            lblResultado.CssClass = "aviso aviso-error";
                            lblResultado.Text = "Credenciales incorrectas. Por favor intente nuevamente.";
                        }
                    }
                    else
                    {
                        string errorDetails = await response.Content.ReadAsStringAsync();
                        lblResultado.CssClass = "aviso aviso-error";
                        lblResultado.Text = $"Error al conectar con el servicio. Código: {response.StatusCode}";
                    }
                }
                catch (HttpRequestException httpEx)
                {
                    lblResultado.CssClass = "aviso aviso-error";
                    lblResultado.Text = $"Error de conexión: {httpEx.Message}";
                }
                catch (Exception ex)
                {
                    lblResultado.CssClass = "aviso aviso-error";
                    lblResultado.Text = $"Error inesperado: {ex.Message}";
                }
            }
        }

        public class Usuario
        {
            public int usuNum { get; set; }
            public string usuNombre { get; set; }
            public string usuApellido { get; set; }
            public string usuCedula { get; set; }
            public string usuClave { get; set; }
            public string usuSexo { get; set; }
            public List<object> pasaportes { get; set; }
            public List<object> solicituds { get; set; }
        }
    }
}
