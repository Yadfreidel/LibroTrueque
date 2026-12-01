using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using LibroTrueque.Data;
using LibroTrueque.Models;
using LibroTrueque.Utilidades;

namespace LibroTrueque.Intercambios
{
    /// <summary>
    /// Proponer.aspx?libroId=X : muestra el libro que quiero y me deja elegir cuál de los míos ofrezco.
    /// </summary>
    public partial class Proponer : PaginaProtegida
    {
        // Libro que pido (viene en la URL; el servidor siempre lo vuelve a validar).
        private int LibroSolicitadoId
        {
            get { return LeerEnteroDeUrl("libroId"); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
                return;

            // El libro debe existir, estar disponible y NO ser mío.
            Libro libro = LibroDAL.ObtenerDeCatalogo(LibroSolicitadoId, UsuarioId);
            if (libro == null)
            {
                RedirigirConError("~/Libros/Catalogo.aspx", "Ese libro no está disponible para intercambio.");
                return;
            }

            litTitulo.Text = libro.Titulo;
            litMateria.Text = libro.Materia;
            litGrado.Text = libro.Grado;
            litEditorial.Text = libro.Editorial;
            litEstado.Text = libro.EstadoFisico;
            litDueno.Text = libro.NombreDueno;

            // Mis libros disponibles para ofrecer.
            List<Libro> misLibros = LibroDAL.ListarDisponiblesPropios(UsuarioId);
            if (misLibros.Count == 0)
            {
                RedirigirConError("~/Libros/LibroForm.aspx", "Para proponer un intercambio primero agrega un libro tuyo.");
                return;
            }

            ddlMiLibro.Items.Add(new ListItem("Selecciona tu libro...", ""));
            foreach (Libro mio in misLibros)
            {
                // El texto de un ListItem se codifica automáticamente al mostrarse.
                ddlMiLibro.Items.Add(new ListItem(mio.Titulo + " (" + mio.Grado + ", " + mio.EstadoFisico + ")", mio.Id.ToString()));
            }
        }

        protected void btnProponer_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            int libroOfrecidoId;
            if (!int.TryParse(ddlMiLibro.SelectedValue, out libroOfrecidoId))
            {
                Master.MostrarError("Elige el libro que ofreces.");
                return;
            }

            string error;
            try
            {
                // Todas las reglas (disponibles, dueño correcto, sin duplicados) se validan en IntercambioDAL.
                error = IntercambioDAL.Proponer(LibroSolicitadoId, libroOfrecidoId, UsuarioId);
            }
            catch (Exception)
            {
                error = "No pudimos enviar la propuesta en este momento. Intenta de nuevo.";
            }

            if (error != null)
            {
                Master.MostrarError(error);
                return;
            }

            RedirigirConMensaje("~/Intercambios/MisIntercambios.aspx",
                "¡Propuesta enviada! Te avisaremos aquí cuando el otro padre responda.");
        }
    }
}
