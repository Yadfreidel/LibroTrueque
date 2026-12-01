using System;
using System.Web.UI;

namespace LibroTrueque
{
    /// <summary>
    /// Plantilla común de todas las páginas: cabecera, menú, alertas y pie.
    /// </summary>
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // El menú cambia según haya o no un usuario en la sesión.
            bool logueado = Session["UsuarioId"] != null;
            phMenuUsuario.Visible = logueado;
            phMenuInvitado.Visible = !logueado;

            if (logueado)
            {
                // Label NO codifica el texto, por eso usamos HtmlEncode (evita XSS).
                lblNombreUsuario.Text = Server.HtmlEncode((string)Session["Nombre"]);
            }

            // Mensajes guardados antes de una redirección (se muestran una sola vez).
            if (Session["MensajeExito"] != null)
            {
                MostrarExito((string)Session["MensajeExito"]);
                Session.Remove("MensajeExito");
            }
            if (Session["MensajeError"] != null)
            {
                MostrarError((string)Session["MensajeError"]);
                Session.Remove("MensajeError");
            }
        }

        // Muestra una alerta verde.
        public void MostrarExito(string mensaje)
        {
            MostrarAlerta(mensaje, "alerta alerta-exito");
        }

        // Muestra una alerta roja.
        public void MostrarError(string mensaje)
        {
            MostrarAlerta(mensaje, "alerta alerta-error");
        }

        // Muestra una alerta amarilla (advertencia).
        public void MostrarAviso(string mensaje)
        {
            MostrarAlerta(mensaje, "alerta alerta-aviso");
        }

        private void MostrarAlerta(string mensaje, string claseCss)
        {
            pnlAlerta.Visible = true;
            pnlAlerta.CssClass = claseCss;
            lblAlerta.Text = Server.HtmlEncode(mensaje);
        }
    }
}
