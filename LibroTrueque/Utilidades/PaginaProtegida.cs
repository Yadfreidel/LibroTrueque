using System;
using System.Web.UI;

namespace LibroTrueque.Utilidades
{
    /// <summary>
    /// Clase base para las páginas que requieren haber iniciado sesión.
    /// Las páginas protegidas heredan de esta clase en vez de heredar de Page.
    /// Antes de que la página haga cualquier cosa (OnInit) revisamos la sesión;
    /// si no hay usuario logueado, lo mandamos al Login.
    /// </summary>
    public class PaginaProtegida : Page
    {
        protected override void OnInit(EventArgs e)
        {
            if (Session["UsuarioId"] == null)
            {
                Response.Redirect("~/Account/Login.aspx", true); // true = detiene aquí la página
            }
            base.OnInit(e);
        }

        // Id del usuario logueado, SIEMPRE tomado de la sesión del servidor (nunca de la URL o el formulario).
        protected int UsuarioId
        {
            get { return (int)Session["UsuarioId"]; }
        }

        // Guarda un mensaje de éxito para mostrarlo en la siguiente página y redirige a ella.
        protected void RedirigirConMensaje(string url, string mensaje)
        {
            Session["MensajeExito"] = mensaje;
            Response.Redirect(url, true);
        }

        // Igual que el anterior, pero el mensaje se muestra como error (rojo).
        protected void RedirigirConError(string url, string mensaje)
        {
            Session["MensajeError"] = mensaje;
            Response.Redirect(url, true);
        }

        // Lee un número entero de la URL (?id=5). Devuelve 0 si no viene o no es un número.
        protected int LeerEnteroDeUrl(string nombre)
        {
            int valor;
            if (int.TryParse(Request.QueryString[nombre], out valor) && valor > 0)
                return valor;
            return 0;
        }
    }
}
