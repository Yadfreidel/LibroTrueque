using System;
using System.Web.UI;

namespace LibroTrueque
{
    /// <summary>Página de inicio: explica el propósito y muestra botones según haya sesión o no.</summary>
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            bool logueado = Session["UsuarioId"] != null;
            phAccionesUsuario.Visible = logueado;
            phAccionesInvitado.Visible = !logueado;
        }
    }
}
