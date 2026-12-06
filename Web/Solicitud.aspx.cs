using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Newtonsoft.Json;

namespace Web
{
    public partial class Solicitud : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // La solicitud se registra a nombre del ciudadano conectado: sin sesión no se puede llenar.
            if (Session["UsuarioAutenticado"] == null || !(bool)Session["UsuarioAutenticado"] || Session["Usuario"] == null)
            {
                Response.Redirect("Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            // El evento ya está enlazado en Solicitud.aspx (OnSelectedIndexChanged).
            if (!IsPostBack)
                pnlTutor.Visible = false;
        }

        /// <summary>Comprueba los datos antes de enviarlos. Devuelve el mensaje de error o null si todo está bien.</summary>
        private string Validar()
        {
            if (Session["Usuario"] == null)
                return "Su sesión expiró. Inicie sesión de nuevo para enviar la solicitud.";

            var obligatorios = new[]
            {
                (txtNombre, "los nombres"), (txtApellido, "los apellidos"), (txtCedula, "la cédula"),
                (txtFechaNacimiento, "la fecha de nacimiento"), (txtLugarNacimiento, "el lugar de nacimiento"),
                (txtPaisNacimiento, "el país de nacimiento"), (txtDireccion, "la dirección"),
                (txtCorreo, "el correo electrónico"), (txtTelefono, "el teléfono"), (txtOficina, "la oficina"),
                (txtRazon, "el motivo del viaje"),
            };
            var faltan = obligatorios.Where(o => string.IsNullOrWhiteSpace(o.Item1.Text)).Select(o => o.Item2).ToList();
            if (faltan.Count > 0)
                return "Falta completar: " + string.Join(", ", faltan) + ".";

            // El país se guarda siempre como "DOM - República Dominicana", igual que en la Caja.
            string pais = Paises.Normalizar(txtPaisNacimiento.Text);
            if (pais == null)
                return "Elija el país de nacimiento de la lista (por ejemplo, «DOM - República Dominicana»).";
            txtPaisNacimiento.Text = pais;
            txtTutorPais.Text = Paises.Normalizar(txtTutorPais.Text) ?? txtTutorPais.Text.Trim();

            if (!DateTime.TryParseExact(txtFechaNacimiento.Text.Trim(), new[] { "yyyy-MM-dd", "dd/MM/yyyy" },
                    System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime nacimiento))
                return "La fecha de nacimiento no es válida.";
            if (nacimiento.Date > DateTime.Today)
                return "La fecha de nacimiento no puede ser posterior a hoy.";
            int edad = DateTime.Today.Year - nacimiento.Year;
            if (nacimiento.Date > DateTime.Today.AddYears(-edad)) edad--;
            if (edad < 18)
                return "El solicitante es menor de edad. Use la solicitud para menores, que pide los datos del tutor.";

            if (!fuFoto.HasFile || !fuFotoCedula.HasFile || !fuFotoActa.HasFile)
                return "Adjunte la foto de rostro, la foto de la cédula y el acta de nacimiento.";

            return null;
        }

        protected void ddlTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            pnlTutor.Visible = ddlTipo.SelectedValue == "Menor";
        }

        protected async void btnGuardar_Click(object sender, EventArgs e)
        {
            string invalido = Validar();
            if (invalido != null)
            {
                Label22.CssClass = "aviso aviso-error";
                Label22.Text = invalido;
                return;
            }

            // Las imágenes se reducen antes de enviarlas (ver ImagenDocumento).
            if (!ImagenDocumento.TryLeer(fuFoto, "Foto", false, out byte[] foto, out string error) ||
                !ImagenDocumento.TryLeer(fuFotoCedula, "Foto de la cédula", false, out byte[] fotoCedula, out error) ||
                !ImagenDocumento.TryLeer(fuFotoActa, "Acta de nacimiento", false, out byte[] actaNacimiento, out error))
            {
                Label22.CssClass = "aviso aviso-error";
                Label22.Text = error;
                return;
            }

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7004/");

                // Crear el objeto con los datos del solicitante
                var solicitud = new
                {
                    solCedula = txtCedula.Text,
                    solCorreo = txtCorreo.Text,
                    solTelefono = txtTelefono.Text,
                    solOficina = txtOficina.Text,
                    solRazon = txtRazon.Text,
                    solNombre = txtNombre.Text,
                    solApellido = txtApellido.Text,
                    solDireccion = txtDireccion.Text,
                    solFechaNacimiento = txtFechaNacimiento.Text,
                    solLugarNacimiento = txtLugarNacimiento.Text,
                    solPaisNacimiento = txtPaisNacimiento.Text,
                    solSexo = ddlSexo.SelectedValue,
                    solTipo = ddlTipo.SelectedValue,
                    solFoto = foto ?? (object)DBNull.Value,
                    solActaNac = actaNacimiento ?? (object)DBNull.Value,
                    solFotoCedula = fotoCedula ?? (object)DBNull.Value,
                    solMotivoRenovacion = "NA",
                    solEstado = "Pendiente",
                    usuNum = (int)Session["Usuario"],
                    empNum = 1
                };

                string json = JsonConvert.SerializeObject(solicitud);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync("api/Solicitud", content);

                if (response.IsSuccessStatusCode)
                {
                    string numero = null;
                    try { numero = (string)Newtonsoft.Json.Linq.JObject.Parse(await response.Content.ReadAsStringAsync())["solNumero"]; }
                    catch (Exception) { /* el número es informativo */ }
                    Label22.CssClass = "aviso aviso-ok";
                    Label22.Text = (numero != null ? $"Solicitud {numero} enviada. " : "Solicitud enviada. ")
                                 + "Pase por la oficina para el pago y la revisión de documentos.";
                }
                else
                {
                    Label22.CssClass = "aviso aviso-error";
                    Label22.Text = response.StatusCode == System.Net.HttpStatusCode.RequestEntityTooLarge
                        ? "Los archivos adjuntos son demasiado grandes. Use imágenes más livianas."
                        : "Error: " + response.StatusCode.ToString();
                    return; // no se guarda la copia local de una solicitud que no se registró
                }
            }




            try
            {
                string connStr = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string query = @"INSERT INTO Solicitud (
                SOL_CEDULA, SOL_CORREO, SOL_TELEFONO, SOL_OFICINA, SOL_RAZON,
                SOL_NOMBRE, SOL_APELLIDO, SOL_DIRECCION, SOL_FECHA_NACIMIENTO, SOL_LUGAR_NACIMIENTO,
                SOL_PAIS_NACIMIENTO, SOL_SEXO, SOL_TIPO, SOL_FOTO, SOL_FOTO_CEDULA, SOL_ACTA_NAC,
                SOL_ESTADO)
                VALUES (
                @Cedula, @Correo, @Telefono, @Oficina, @Razon,
                @Nombre, @Apellido, @Direccion, @FechaNacimiento, @LugarNacimiento,
                @PaisNacimiento, @Sexo, @Tipo, @Foto, @FotoCedula, @FotoActa,
                @Estado);

                SELECT SCOPE_IDENTITY();"; // ← Aquí devolvemos el ID generado

                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@Cedula", txtCedula.Text);
                    cmd.Parameters.AddWithValue("@Correo", txtCorreo.Text);
                    cmd.Parameters.AddWithValue("@Telefono", txtTelefono.Text);
                    cmd.Parameters.AddWithValue("@Oficina", txtOficina.Text);
                    cmd.Parameters.AddWithValue("@Razon", txtRazon.Text);
                    cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                    cmd.Parameters.AddWithValue("@Apellido", txtApellido.Text);
                    cmd.Parameters.AddWithValue("@Direccion", txtDireccion.Text);
                    cmd.Parameters.AddWithValue("@FechaNacimiento", LeerFecha(txtFechaNacimiento.Text));
                    cmd.Parameters.AddWithValue("@LugarNacimiento", txtLugarNacimiento.Text);
                    cmd.Parameters.AddWithValue("@PaisNacimiento", txtPaisNacimiento.Text);
                    cmd.Parameters.AddWithValue("@Sexo", ddlSexo.SelectedValue);
                    cmd.Parameters.AddWithValue("@Tipo", ddlTipo.SelectedValue);
                    cmd.Parameters.AddWithValue("@Estado", "Pendiente");

                    // Tipo explícito: con AddWithValue, un DBNull se envía como nvarchar y SQL Server
                    // rechaza convertirlo a varbinary cuando el usuario no sube alguna imagen.
                    cmd.Parameters.Add("@Foto", SqlDbType.VarBinary, -1).Value = (object)foto ?? DBNull.Value;
                    cmd.Parameters.Add("@FotoCedula", SqlDbType.VarBinary, -1).Value = (object)fotoCedula ?? DBNull.Value;
                    cmd.Parameters.Add("@FotoActa", SqlDbType.VarBinary, -1).Value = (object)actaNacimiento ?? DBNull.Value;

                    int solNumero = Convert.ToInt32(cmd.ExecuteScalar()); // ← ahora sí correcto

                    // Si es Menor, insertar tutor
                    if (ddlTipo.SelectedValue == "Menor")
                    {
                        string tutorQuery = @"INSERT INTO Datos_Tutor (
                    SOL_NUMERO, TUT_NOMBRE, TUT_APELLIDO, TUT_DIRECCION, TUT_FECHA_NACIMIENTO, TUT_PAIS_NACIMIENTO)
                    VALUES (
                    @SolNum, @TutNombre, @TutApellido, @TutDireccion, @TutFechaNacimiento, @TutPais)";

                        SqlCommand tutorCmd = new SqlCommand(tutorQuery, conn);
                        tutorCmd.Parameters.AddWithValue("@SolNum", solNumero);
                        tutorCmd.Parameters.AddWithValue("@TutNombre", txtTutorNombre.Text);
                        tutorCmd.Parameters.AddWithValue("@TutApellido", txtTutorApellido.Text);
                        tutorCmd.Parameters.AddWithValue("@TutDireccion", txtTutorDireccion.Text);
                        tutorCmd.Parameters.AddWithValue("@TutFechaNacimiento", LeerFecha(txtTutorFechaNac.Text));
                        tutorCmd.Parameters.AddWithValue("@TutPais", txtTutorPais.Text);

                        tutorCmd.ExecuteNonQuery();
                    }

                }
            }
            catch (Exception)
            {
            }
        }


        /// <summary>
        /// Los campos de fecha del navegador (TextMode="Date") envían yyyy-MM-dd; se acepta también dd/MM/yyyy.
        /// </summary>
        private static DateTime LeerFecha(string texto) =>
            DateTime.ParseExact(texto.Trim(), new[] { "yyyy-MM-dd", "dd/MM/yyyy" },
                System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None);

        protected void ddlTipo_SelectedIndexChanged1(object sender, EventArgs e)
        {
            if (ddlTipo.SelectedValue == "Menor")
            {
                pnlTutor.Visible = true;
            }
            else
            {
                pnlTutor.Visible = false;
            }
        }
    }
}