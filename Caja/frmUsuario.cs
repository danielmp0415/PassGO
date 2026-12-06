using Newtonsoft.Json;
using NServiceBus;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using Microsoft.Data.SqlClient;


namespace Caja
{
    public partial class frmUsuario : Form
    {
        private IEndpointInstance _endpoint;

        public frmUsuario()
        {
            InitializeComponent();
            Load += frmUsuario_Load;
        }

        private async void frmUsuario_Load(object sender, EventArgs e)
        {
            var endpointConfiguration = new EndpointConfiguration("WindowsFormClient");
            var transport = endpointConfiguration.UseTransport<LearningTransport>();
            transport.StorageDirectory(@"C:\NServiceBusQueues");

            endpointConfiguration.UseSerialization<SystemJsonSerializer>();

            var routing = transport.Routing();
            routing.RouteToEndpoint(typeof(ApiRequestCommand), "ApiDispatcher");

            _endpoint = await Endpoint.Start(endpointConfiguration);
        }
        string cadena = ConfigurationManager.ConnectionStrings["ConexionBD"].ConnectionString;

        private async void btnEnviar_Click(object sender, EventArgs e)
        {
            var command = new ApiRequestCommand
            {
                Method = "POST",
                Url = "https://localhost:7004/api/Usuario",
                BodyJson = System.Text.Json.JsonSerializer.Serialize(new
                {
                    usuNombre = txtNombre.Text,
                    usuApellido = txtApellido.Text,
                    usuCedula = txtCedula.Text,
                    usuClave = txtClave.Text,
                    usuSexo = cbSexo.SelectedItem?.ToString()
                })
            };

            await _endpoint.Send(command);
            MessageBox.Show("📤 Solicitud enviada al dispatcher.");
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SP_InsertarUsuario", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@USU_NOMBRE", txtNombre.Text);
                    cmd.Parameters.AddWithValue("@USU_APELLIDO", txtApellido.Text);
                    cmd.Parameters.AddWithValue("@USU_CEDULA", txtCedula.Text);
                    cmd.Parameters.AddWithValue("@USU_CLAVE", txtClave.Text);
                    cmd.Parameters.AddWithValue("@USU_SEXO", cbSexo.SelectedItem?.ToString());

                    cmd.ExecuteNonQuery();
                }
            }

            LimpiadorControles.LimpiarControlesEnPanel(this);
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiadorControles.LimpiarControlesEnPanel(this);
        }
    }
}
