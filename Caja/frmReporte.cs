using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace Caja
{
    public partial class frmReporte : Form
    {
        public frmReporte()
        {
            InitializeComponent();
        }

        private async void btnGenerar_Click(object sender, EventArgs e)
        {
            DateTime fechaSeleccionada = dtpFecha.Value.Date;
            string fechaFormatoAPI = fechaSeleccionada.ToString("yyyy-MM-dd");

            int totalNormal = 0;
            int totalExpress = 0;

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7004/");
                HttpResponseMessage response = await client.GetAsync("api/Solicitud");

                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var solicitudes = JsonConvert.DeserializeObject<List<dynamic>>(json);

                    foreach (var solicitud in solicitudes)
                    {
                        string fechaNacStr = solicitud.solFechaNacimiento.ToString();
                        string tipo = solicitud.solTipo.ToString();

                        if (DateTime.TryParse(fechaNacStr, out DateTime fechaNac) &&
                            fechaNac.Date == fechaSeleccionada)
                        {
                            if (tipo == "Normal")
                            {
                                totalNormal++;
                            }
                            else if (tipo == "Express")
                            {
                                totalExpress++;
                            }
                        }
                    }

                    int montoNormal = totalNormal * 1500;
                    int montoExpress = totalExpress * 2000;

                    lblSolicitudNormal.Text = $"{totalNormal} x 1500 = {montoNormal}";
                    lblSolicitudesExpress.Text = $"{totalExpress} x 2000 = {montoExpress}";
                }
                else
                {
                    MessageBox.Show("Error al obtener solicitudes: " + response.StatusCode);
                }
            }
        }
    }
}
