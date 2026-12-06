using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Web
{
    public partial class _Default : Page
    {
        // La raíz del sitio no tiene contenido propio: lleva al ciudadano a la portada
        // del portal, o a su página de inicio si ya inició sesión.
        protected void Page_Load(object sender, EventArgs e)
        {
            bool autenticado = Session["UsuarioAutenticado"] as bool? == true;
            Response.Redirect(autenticado ? "~/Home.aspx" : "~/Inicio.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}