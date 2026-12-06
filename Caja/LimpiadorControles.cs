using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caja
{
    public static class LimpiadorControles
    {
        public static void LimpiarControlesEnPanel(Control contenedor)
        {
            foreach (Control control in contenedor.Controls)
            {
                if (control is TextBox textBox)
                    textBox.Clear();

                else if (control is ComboBox comboBox)
                    comboBox.SelectedIndex = -1;

                else if (control is PictureBox pictureBox)
                    pictureBox.Image = null;

                else if (control is DateTimePicker dateTimePicker)
                    dateTimePicker.Value = DateTime.Now;

                // Si hay contenedores dentro, aplicamos recursivamente
                else if (control.HasChildren)
                    LimpiarControlesEnPanel(control);
            }
        }
    }
}
