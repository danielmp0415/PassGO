using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Web
{
    public partial class CrearUsuario : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected async void btnCrear_Click(object sender, EventArgs e)
        {
            try
            {
                var usuario = new
                {
                    usuNombre = txtNombre.Text.Trim(),
                    usuApellido = txtApellido.Text.Trim(),
                    usuCedula = txtCedula.Text.Trim(),
                    usuClave = txtClave.Text.Trim(),
                    usuSexo = ddlSexo.SelectedValue
                };

                string json = JsonConvert.SerializeObject(usuario);
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri("https://localhost:7004/");
                    HttpResponseMessage response = await client.PostAsync("api/Usuario", content);

                    if (response.IsSuccessStatusCode)
                    {
                        Response.Redirect("Login.aspx"); // redirigir al login
                    }
                    else
                    {
                        lblMensaje.Text = "Error al crear usuario: " + response.StatusCode.ToString();
                        lblMensaje.CssClass = "aviso aviso-error";
                        lblMensaje.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error inesperado: " + ex.Message;
                lblMensaje.CssClass = "aviso aviso-error";
                lblMensaje.Visible = true;
            }
        }

    }
}
