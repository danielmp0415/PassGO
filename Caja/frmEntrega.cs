using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic.Logging;
using Newtonsoft.Json;

namespace Caja
{
    public partial class frmEntrega : Form
    {

        public frmEntrega()
        {
            InitializeComponent();
        }

        private async void btnEntregar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtPasaporte.Text.Trim(), out int pasaporteId) || pasaporteId <= 0)
            {
                MessageBox.Show("Escriba el número del pasaporte que se entrega.", "Entregar pasaporte",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPasaporte.Focus();
                return;
            }

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7004/");

                // Paso 1: Obtener el pasaporte actual
                HttpResponseMessage response = await client.GetAsync($"api/Pasaporte/{pasaporteId}");

                if (response.IsSuccessStatusCode)
                {
                    string jsonPasaporte = await response.Content.ReadAsStringAsync();

                    // Paso 2: Deserializar
                    var pasaporte = JsonConvert.DeserializeObject<dynamic>(jsonPasaporte);

                    // Solo se entrega un pasaporte impreso, y una sola vez.
                    string estadoActual = (string)pasaporte["pasEstado"] ?? "";
                    string? impedimento =
                        Es(estadoActual, PasaporteServicio.Entregado) ? $"El pasaporte {pasaporteId} ya fue entregado." :
                        Es(estadoActual, PasaporteServicio.Anulado) ? $"El pasaporte {pasaporteId} está anulado y no puede entregarse." :
                        !Es(estadoActual, PasaporteServicio.Impreso) ? $"El pasaporte {pasaporteId} aún no se ha impreso (estado: {estadoActual}). Imprímalo en «Imprimir Pasaporte» antes de entregarlo." :
                        null;
                    if (impedimento != null)
                    {
                        MessageBox.Show(impedimento, "Entregar pasaporte", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    // Paso 3: Cambiar el estado a "Entregado"
                    pasaporte["pasEstado"] = "Entregado";

                    // Paso 4: Volver a serializar
                    var nuevoJson = JsonConvert.SerializeObject(pasaporte);
                    var content = new StringContent(nuevoJson, Encoding.UTF8, "application/json");

                    // Paso 5: Enviar PUT con el pasaporte modificado
                    var putResponse = await client.PutAsync($"api/Pasaporte/{pasaporteId}", content);

                    if (putResponse.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Pasaporte entregado exitosamente.");
                        //log.Info("Pasaporte entregado exitosamente por " + SesionUsuario.UsuarioLogueado);
                    }
                    else
                    {
                        MessageBox.Show($"Error al entregar el pasaporte: {putResponse.StatusCode}");
                    }
                }
                else
                {
                    MessageBox.Show($"No existe el pasaporte {pasaporteId}.");
                }
            }
        }

        private static bool Es(string estado, string valor) =>
            string.Equals(estado.Trim(), valor, StringComparison.OrdinalIgnoreCase);

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            txtPasaporte.Clear();
            txtPasaporte.Focus();
        }

        private void frmEntrega_Load(object sender, EventArgs e)
        {

        }
    }
}
