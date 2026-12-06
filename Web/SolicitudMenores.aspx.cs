using System;
using System.Configuration;
using System.Globalization;
using System.Data.SqlClient;
using System.Net.Http;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Newtonsoft.Json;

namespace Web
{
    public partial class SolicitudMenores : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // La solicitud se registra a nombre del ciudadano conectado: sin sesión no se puede llenar.
            if (Session["UsuarioAutenticado"] == null || !(bool)Session["UsuarioAutenticado"] || Session["Usuario"] == null)
            {
                Response.Redirect("Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            // La opción "Seleccione…" ya viene en el formulario (SolicitudMenores.aspx).
        }

        /// <summary>Edad cumplida a la fecha de hoy.</summary>
        private static int Edad(DateTime nacimiento)
        {
            int edad = DateTime.Today.Year - nacimiento.Year;
            if (nacimiento.Date > DateTime.Today.AddYears(-edad)) edad--;
            return edad;
        }

        protected async void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                lblMensaje.Text = "";
                lblError.Text = "";

                if (Session["Usuario"] == null)
                {
                    lblError.Text = "Su sesión expiró. Inicie sesión de nuevo para enviar la solicitud.";
                    return;
                }

                if (!DateTime.TryParseExact(txtFechaNacimiento.Text, new[] { "yyyy-MM-dd", "dd/MM/yyyy" },
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fechaNacimiento))
                {
                    lblError.Text = "Escriba la fecha de nacimiento del menor.";
                    return;
                }
                if (fechaNacimiento.Date > DateTime.Today)
                {
                    lblError.Text = "La fecha de nacimiento del menor no puede ser posterior a hoy.";
                    return;
                }
                if (Edad(fechaNacimiento) >= 18)
                {
                    lblError.Text = "El solicitante tiene 18 años o más. Use la solicitud para mayores de edad.";
                    return;
                }
                if (string.IsNullOrEmpty(ddlSexo.SelectedValue))
                {
                    lblError.Text = "Seleccione el sexo del menor.";
                    return;
                }
                // El país se guarda siempre como "DOM - República Dominicana", igual que en la Caja.
                string pais = Paises.Normalizar(txtPaisNacimiento.Text);
                string paisTutor = Paises.Normalizar(txtTutorPais.Text);
                if (pais == null || paisTutor == null)
                {
                    lblError.Text = pais == null
                        ? "Elija el país de nacimiento del menor de la lista (por ejemplo, «DOM - República Dominicana»)."
                        : "Elija el país de nacimiento del tutor de la lista (por ejemplo, «DOM - República Dominicana»).";
                    return;
                }
                txtPaisNacimiento.Text = pais;
                txtTutorPais.Text = paisTutor;

                if (!fuFoto.HasFile || !fuFotoActa.HasFile || !fuCartaAutorizacion.HasFile)
                {
                    lblError.Text = "Adjunte la foto del menor, el acta de nacimiento y la carta de autorización.";
                    return;
                }

                // Las imágenes se reducen antes de enviarlas (ver ImagenDocumento); la carta puede ser PDF.
                if (!ImagenDocumento.TryLeer(fuFoto, "Foto del menor", false, out byte[] foto, out string errorArchivo) ||
                    !ImagenDocumento.TryLeer(fuFotoActa, "Acta de nacimiento", false, out byte[] actaNacimiento, out errorArchivo) ||
                    !ImagenDocumento.TryLeer(fuCartaAutorizacion, "Carta de autorización", true, out byte[] cartaAutorizacion, out errorArchivo))
                {
                    lblError.Text = errorArchivo;
                    return;
                }

                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri("https://localhost:7004/");

                    var solicitud = new
                    {
                        solCedula = txtTutorCedula.Text,
                        solCorreo = txtCorreo.Text,
                        solTelefono = txtTelefono.Text,
                        solOficina = txtOficina.Text,
                        solRazon = "Solicitud para menor de edad",
                        solNombre = txtNombre.Text,
                        solApellido = txtApellido.Text,
                        solDireccion = txtDireccion.Text,
                        solFechaNacimiento = txtFechaNacimiento.Text,
                        solLugarNacimiento = txtLugarNacimiento.Text,
                        solPaisNacimiento = txtPaisNacimiento.Text,
                        solSexo = ddlSexo.SelectedValue,
                        solTipo = "Menor",
                        solFoto = foto ?? (object)DBNull.Value,
                        solActaNac = actaNacimiento ?? (object)DBNull.Value,
                        solFotoCedula = (object)DBNull.Value,
                        solMotivoRenovacion = "NA",
                        solEstado = "Pendiente",
                        usuNum = (int)Session["Usuario"],
                        empNum = (object)DBNull.Value
                    };

                    string jsonSolicitud = JsonConvert.SerializeObject(solicitud);
                    var contentSolicitud = new StringContent(jsonSolicitud, Encoding.UTF8, "application/json");
                    HttpResponseMessage response = await client.PostAsync("api/Solicitud", contentSolicitud);

                    if (!response.IsSuccessStatusCode)
                    {
                        lblError.Text = response.StatusCode == System.Net.HttpStatusCode.RequestEntityTooLarge
                            ? "Los archivos adjuntos son demasiado grandes. Use imágenes o PDF más livianos."
                            : "Error al registrar la solicitud.";
                        return;
                    }

                    string responseContent = await response.Content.ReadAsStringAsync();
                    dynamic result = JsonConvert.DeserializeObject(responseContent);
                    int solNumero = result.solNumero;

                    var datosTutor = new
                    {
                        solNumero,
                        tutNombre = txtTutorNombre.Text,
                        tutApellido = txtTutorApellido.Text,
                        tutDireccion = txtTutorDireccion.Text,
                        tutFechaNacimiento = txtTutorFechaNac.Text,
                        tutPaisNacimiento = txtTutorPais.Text,
                        tutCartaAutorizacion = cartaAutorizacion != null
                            ? Convert.ToBase64String(cartaAutorizacion)
                            : null
                    };

                    string jsonTutor = JsonConvert.SerializeObject(datosTutor);
                    var contentTutor = new StringContent(jsonTutor, Encoding.UTF8, "application/json");
                    HttpResponseMessage tutorResponse = await client.PostAsync("api/DatosTutor", contentTutor);

                    if (!tutorResponse.IsSuccessStatusCode)
                    {
                        lblError.Text = "Solicitud enviada, pero ocurrió un error al registrar el tutor.";
                        return;
                    }

                    lblMensaje.Text = $"Solicitud {solNumero} registrada. Puede seguir su estado en «Mis solicitudes».";
                    lblError.Text = "";
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "Error: " + ex.Message;
            }
        }
    }
}
