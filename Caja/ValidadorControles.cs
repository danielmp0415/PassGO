using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caja
{
    public static class ValidadorControles
    {
        public static bool ValidarControlesEnPanel(Panel panel, out string mensaje)
        {
            foreach (Control control in panel.Controls)
            {
                if (control is TextBox textBox && string.IsNullOrWhiteSpace(textBox.Text))
                {
                    mensaje = $"El campo '{textBox.Name}' está vacío.";
                    textBox.Focus();
                    return false;
                }

                if (control is ComboBox comboBox && comboBox.SelectedIndex == -1)
                {
                    mensaje = $"Debe seleccionar una opción en '{comboBox.Name}'.";
                    comboBox.Focus();
                    return false;
                }

                if (control is PictureBox pictureBox && pictureBox.Image == null)
                {
                    mensaje = $"Debe seleccionar una imagen en '{pictureBox.Name}'.";
                    pictureBox.Focus();
                    return false;
                }
            }

            mensaje = string.Empty;
            return true;
        }
    }
}
