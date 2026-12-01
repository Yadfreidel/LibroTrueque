using System;
using System.Web;
using System.Web.UI;
using LibroTrueque.Utilidades;

namespace LibroTrueque.Tools
{
    /// <summary>
    /// Herramienta de desarrollo: genera "salt:hash" con el mismo algoritmo de la app.
    /// Protegida: si la petición no viene de la misma PC, responde 404 (como si no existiera).
    /// </summary>
    public partial class GenerarHash : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Request.IsLocal)
                throw new HttpException(404, "No encontrado");
        }

        protected void btnGenerar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;
            txtHash.Text = Seguridad.HashearContrasena(txtClave.Text);
        }
    }
}
