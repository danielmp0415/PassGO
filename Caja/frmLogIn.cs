using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace Caja
{
    public partial class frmLogIn : Form
    {
        private const string UrlApi = "https://localhost:7004/";

        // Permiten arrastrar la ventana, que no tiene barra de título.
        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HT_CAPTION = 0x2;

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        private class EmpleadoLogin
        {
            public string? EmpUsuario { get; set; }
            public string? EmpClave { get; set; }
        }

        public frmLogIn()
        {
            InitializeComponent();

            // Se puede arrastrar desde el fondo y desde cualquier elemento que no sea editable.
            MouseDown += Arrastrar_MouseDown;
            foreach (Control control in Controls)
            {
                if (control is PictureBox || control is Panel || control == label2)
                    control.MouseDown += Arrastrar_MouseDown;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            // Borde fino para que la ventana sin marco se distinga del fondo.
            using var borde = new Pen(Color.FromArgb(0, 117, 214));
            e.Graphics.DrawRectangle(borde, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
        }

        private void Arrastrar_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            ReleaseCapture();
            SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
        }

        private void chkMostrarClave_CheckedChanged(object sender, EventArgs e)
        {
            txtClave.UseSystemPasswordChar = !chkMostrarClave.Checked;
        }

        private async void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string clave = txtClave.Text;

            if (usuario.Length == 0 || clave.Length == 0)
            {
                MessageBox.Show("Ingrese el usuario y la contraseña.", "Datos incompletos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                (usuario.Length == 0 ? txtUsuario : txtClave).Focus();
                return;
            }

            btnIngresar.Enabled = false;
            btnIngresar.Text = "Ingresando...";
            Cursor = Cursors.WaitCursor;

            try
            {
                using var client = new HttpClient
                {
                    BaseAddress = new Uri(UrlApi),
                    Timeout = TimeSpan.FromSeconds(15)
                };

                HttpResponseMessage response = await client.GetAsync("api/Empleado");

                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show($"El servidor respondió con un error ({(int)response.StatusCode}).\n" +
                                    "Verifique que Core e Integracion estén en ejecución.",
                        "Error del servidor", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string json = await response.Content.ReadAsStringAsync();
                var empleados = JsonConvert.DeserializeObject<List<EmpleadoLogin>>(json) ?? new List<EmpleadoLogin>();

                var empleadoValido = empleados.FirstOrDefault(emp =>
                    string.Equals(emp.EmpUsuario?.Trim(), usuario, StringComparison.OrdinalIgnoreCase) &&
                    emp.EmpClave == clave);

                if (empleadoValido == null)
                {
                    MessageBox.Show("Usuario o contraseña incorrectos.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtClave.Clear();
                    txtClave.Focus();
                    return;
                }

                SesionUsuario.UsuarioLogueado = empleadoValido.EmpUsuario!.Trim();

                var principal = new frmPrincipal();
                // Al cerrar la ventana principal termina la aplicación, salvo que se haya
                // cerrado la sesión: entonces se vuelve a mostrar el login.
                principal.FormClosed += (_, _) =>
                {
                    if (principal.CerroSesion)
                    {
                        LimpiarCampos();
                        Show();
                        Activate();
                    }
                    else
                    {
                        Close();
                    }
                };
                Hide();
                principal.Show();
            }
            catch (HttpRequestException)
            {
                MessageBox.Show($"No se pudo conectar con {UrlApi}.\n" +
                                "Verifique que Integracion (y Core) estén en ejecución.",
                    "Sin conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (TaskCanceledException)
            {
                MessageBox.Show("El servidor tardó demasiado en responder.", "Tiempo agotado",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnIngresar.Enabled = true;
                btnIngresar.Text = "&Ingresar";
                Cursor = Cursors.Default;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtClave.Clear();
            txtUsuario.Clear();
            chkMostrarClave.Checked = false;
            txtUsuario.Focus();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
