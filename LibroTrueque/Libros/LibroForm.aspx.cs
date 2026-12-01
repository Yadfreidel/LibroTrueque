using System;
using LibroTrueque.Data;
using LibroTrueque.Models;
using LibroTrueque.Utilidades;

namespace LibroTrueque.Libros
{
    /// <summary>
    /// Formulario para AGREGAR un libro (LibroForm.aspx) o EDITARLO (LibroForm.aspx?id=5).
    /// </summary>
    public partial class LibroForm : PaginaProtegida
    {
        // Id del libro que se edita (0 = es un libro nuevo).
        private int LibroId
        {
            get { return LeerEnteroDeUrl("id"); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
                return;

            // Llenar listas a partir de los valores permitidos.
            Formularios.LlenarLista(ddlGrado, Validador.Grados, "Selecciona el grado...");
            Formularios.LlenarLista(ddlEstado, Validador.EstadosFisicos, "Selecciona el estado...");
            rptMaterias.DataSource = Validador.Materias;
            rptMaterias.DataBind();

            if (LibroId > 0)
                CargarLibroParaEditar();
        }

        // Carga los datos del libro en el formulario, solo si es MÍO y sigue disponible.
        private void CargarLibroParaEditar()
        {
            Libro libro = LibroDAL.ObtenerPropio(LibroId, UsuarioId);
            if (libro == null)
            {
                // También entra aquí si alguien cambia el id en la URL por el de un libro ajeno.
                RedirigirConError("~/Libros/MisLibros.aspx", "No encontramos ese libro entre los tuyos.");
                return;
            }
            if (!libro.Disponible)
            {
                RedirigirConError("~/Libros/MisLibros.aspx", "Este libro ya fue intercambiado y no se puede editar.");
                return;
            }

            Title = "Editar libro · LibroTrueque";
            litTituloPagina.Text = "Editar libro";
            btnGuardar.Text = "Guardar cambios";

            txtTitulo.Text = libro.Titulo;
            txtMateria.Text = libro.Materia;
            txtEditorial.Text = libro.Editorial;
            if (ddlGrado.Items.FindByValue(libro.Grado) != null)
                ddlGrado.SelectedValue = libro.Grado;
            ddlEstado.SelectedValue = libro.EstadoFisico;

            if (libro.TienePendientes)
                Master.MostrarAviso("Ojo: este libro tiene propuestas de intercambio pendientes. Si cambias sus datos, los demás padres verán la información nueva.");
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            Libro libro = new Libro();
            libro.Id = LibroId;
            libro.UsuarioId = UsuarioId;          // siempre de la sesión
            libro.Titulo = txtTitulo.Text.Trim();
            libro.Materia = txtMateria.Text.Trim();
            libro.Grado = ddlGrado.SelectedValue;
            libro.Editorial = txtEditorial.Text.Trim();
            libro.EstadoFisico = ddlEstado.SelectedValue;

            // Validación en el servidor.
            string error = ValidarLibro(libro);
            if (error != null)
            {
                Master.MostrarError(error);
                return;
            }

            bool guardado;
            try
            {
                if (libro.Id == 0)
                {
                    LibroDAL.Agregar(libro);
                    guardado = true;
                }
                else
                {
                    // Devuelve false si el libro no es mío o ya fue intercambiado.
                    guardado = LibroDAL.Actualizar(libro);
                }
            }
            catch (Exception)
            {
                Master.MostrarError("No pudimos guardar el libro en este momento. Intenta de nuevo.");
                return;
            }

            if (!guardado)
            {
                Master.MostrarError("No se pudo guardar: el libro no es tuyo o ya fue intercambiado.");
                return;
            }

            RedirigirConMensaje("~/Libros/MisLibros.aspx",
                libro.Id == 0 ? "¡Libro agregado! Ya aparece en el catálogo." : "Los cambios del libro se guardaron.");
        }

        // Revisa los datos del libro. Devuelve null si todo está bien o el mensaje de error.
        private string ValidarLibro(Libro libro)
        {
            if (!Validador.EsTextoValido(libro.Titulo, 150))
                return "Escribe el título (máximo 150 caracteres).";
            if (!Validador.EsTextoValido(libro.Materia, 60))
                return "Escribe la materia (máximo 60 caracteres).";
            if (!Validador.EstaEnLista(libro.Grado, Validador.Grados))
                return "Selecciona un grado válido.";
            if (!Validador.EsTextoValido(libro.Editorial, 80))
                return "Escribe la editorial (máximo 80 caracteres).";
            if (!Validador.EstaEnLista(libro.EstadoFisico, Validador.EstadosFisicos))
                return "Selecciona un estado físico válido (Nuevo, Bueno o Usado).";
            return null;
        }
    }
}
