using System;
using System.Web.UI;
using LibroTrueque.Data;
using LibroTrueque.Models;
using LibroTrueque.Utilidades;

namespace LibroTrueque.Account
{
    /// <summary>Inicio de sesión con correo y contraseña.</summary>
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UsuarioId"] != null)
                Response.Redirect("~/Libros/MisLibros.aspx", true);

            if (!IsPostBack && Request.QueryString["salio"] == "1")
                Master.MostrarExito("Cerraste sesión. ¡Hasta pronto!");
        }

        protected void btnEntrar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            string correo = txtCorreo.Text.Trim().ToLowerInvariant();
            string contrasena = txtContrasena.Text;

            // Validación en el servidor.
            if (!Validador.EsCorreoValido(correo) || string.IsNullOrEmpty(contrasena))
            {
                Master.MostrarError("Correo o contraseña incorrectos.");
                return;
            }

            Usuario usuario;
            try
            {
                usuario = UsuarioDAL.Login(correo, contrasena);
            }
            catch (Exception)
            {
                Master.MostrarError("No pudimos conectarnos en este momento. Intenta de nuevo.");
                return;
            }

            // Mensaje genérico: no decimos si falló el correo o la contraseña
            // (así nadie puede averiguar qué correos están registrados).
            if (usuario == null)
            {
                Master.MostrarError("Correo o contraseña incorrectos.");
                return;
            }

            // Guardamos en la sesión del servidor quién es el usuario.
            Session["UsuarioId"] = usuario.Id;
            Session["Nombre"] = usuario.Nombre;
            Response.Redirect("~/Libros/MisLibros.aspx", true);
        }
    }
}
