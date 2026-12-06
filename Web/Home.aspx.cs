using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Web
{
    public partial class Home : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //string nombreUsuario = Session["UsuarioNombre"]?.ToString();
        }

        //protected void Button2_Click(object sender, EventArgs e)
        //{
        //    //Session["Usuario"] = "Hola";
        //    txtUsuario.Text = Session["Usuario"].ToString();
        //}
    }
}