using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using LibroTrueque.Data;
using LibroTrueque.Models;
using LibroTrueque.Utilidades;

namespace LibroTrueque.Libros
{
    /// <summary>Lista de MIS libros con opciones para editar y eliminar.</summary>
    public partial class MisLibros : PaginaProtegida
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                CargarLibros();
        }

        // Consulta mis libros y los muestra (o el mensaje de "aún no tienes libros").
        private void CargarLibros()
        {
            List<Libro> libros = LibroDAL.ListarPorUsuario(UsuarioId);
            rptLibros.DataSource = libros;
            rptLibros.DataBind();
            rptLibros.Visible = libros.Count > 0;
            phVacio.Visible = libros.Count == 0;
        }

        // Se ejecuta al presionar un botón dentro de la lista (Eliminar).
        protected void rptLibros_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "Eliminar")
                return;

            int libroId = Convert.ToInt32(e.CommandArgument);
            string error;
            try
            {
                // La capa de datos verifica que el libro sea MÍO (UsuarioId viene de la sesión).
                error = LibroDAL.Eliminar(libroId, UsuarioId);
            }
            catch (Exception)
            {
                error = "No pudimos eliminar el libro en este momento. Intenta de nuevo.";
            }

            if (error == null)
                Master.MostrarExito("El libro fue eliminado.");
            else
                Master.MostrarError(error);

            CargarLibros();
        }
    }
}
