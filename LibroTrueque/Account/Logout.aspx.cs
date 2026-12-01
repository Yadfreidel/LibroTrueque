using System;
using System.Web.UI;

namespace LibroTrueque.Account
{
    /// <summary>Cierra la sesión del usuario.</summary>
    public partial class Logout : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Session.Clear();    // borra los datos guardados (UsuarioId, Nombre)
            Session.Abandon();  // destruye la sesión en el servidor
            Response.Redirect("~/Account/Login.aspx?salio=1", true);
        }
    }
}
