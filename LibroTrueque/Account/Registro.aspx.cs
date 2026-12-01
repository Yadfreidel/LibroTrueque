using System;
using System.Web.UI;
using LibroTrueque.Data;
using LibroTrueque.Models;
using LibroTrueque.Utilidades;

namespace LibroTrueque.Account
{
    /// <summary>Registro de un padre nuevo.</summary>
    public partial class Registro : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Si ya inició sesión no tiene sentido registrarse otra vez.
            if (Session["UsuarioId"] != null)
                Response.Redirect("~/Libros/MisLibros.aspx", true);
        }

        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            // 1) Validación de los validators (también corre en el servidor).
            if (!Page.IsValid)
                return;

            string nombre = txtNombre.Text.Trim();
            string correo = txtCorreo.Text.Trim().ToLowerInvariant();
            string telefono = txtTelefono.Text.Trim();
            string contrasena = txtContrasena.Text;

            // 2) Validación manual en el servidor (por si alguien se saltó el JavaScript).
            if (!Validador.EsTextoValido(nombre, 100))
            {
                Master.MostrarError("Escribe tu nombre (máximo 100 caracteres).");
                return;
            }
            if (!Validador.EsCorreoValido(correo))
            {
                Master.MostrarError("El correo no es válido.");
                return;
            }
            if (!Validador.EsTelefonoValido(telefono))
            {
                Master.MostrarError("El teléfono debe empezar con 809, 829 u 849 y tener 10 dígitos.");
                return;
            }
            if (contrasena.Length < 8 || contrasena.Length > 100)
            {
                Master.MostrarError("La contraseña debe tener entre 8 y 100 caracteres.");
                return;
            }
            if (contrasena != txtConfirmar.Text)
            {
                Master.MostrarError("Las contraseñas no coinciden.");
                return;
            }

            // 3) Guardar en la base de datos.
            int nuevoId;
            try
            {
                if (UsuarioDAL.CorreoExiste(correo))
                {
                    Master.MostrarError("Ya existe una cuenta con ese correo. ¿Quieres iniciar sesión?");
                    return;
                }

                Usuario usuario = new Usuario();
                usuario.Nombre = nombre;
                usuario.Correo = correo;
                usuario.Telefono = Validador.FormatearTelefono(telefono);
                nuevoId = UsuarioDAL.Registrar(usuario, contrasena);
            }
            catch (Exception)
            {
                Master.MostrarError("No pudimos crear tu cuenta en este momento. Intenta de nuevo.");
                return;
            }

            if (nuevoId == 0)
            {
                Master.MostrarError("Ya existe una cuenta con ese correo. ¿Quieres iniciar sesión?");
                return;
            }

            // 4) Iniciar sesión automáticamente y llevarlo a "Mis libros".
            Session["UsuarioId"] = nuevoId;
            Session["Nombre"] = nombre;
            Session["MensajeExito"] = "¡Bienvenido(a), " + nombre + "! Tu cuenta fue creada. Ahora agrega tus libros.";
            Response.Redirect("~/Libros/MisLibros.aspx", true);
        }
    }
}
