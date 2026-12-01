using System;
using System.Web.UI;

namespace LibroTrueque
{
    /// <summary>
    /// Página amigable de error (configurada en Web.config &lt;customErrors&gt;).
    /// Nunca muestra detalles técnicos al usuario.
    /// </summary>
    public partial class ErrorPage : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["codigo"] == "404")
            {
                Response.StatusCode = 404;
                lblTitulo.Text = "Página no encontrada";
                lblMensaje.Text = "La página que buscas no existe o fue movida.";
            }
        }
    }
}
