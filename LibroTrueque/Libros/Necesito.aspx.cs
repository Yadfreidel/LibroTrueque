using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using LibroTrueque.Data;
using LibroTrueque.Models;
using LibroTrueque.Utilidades;

namespace LibroTrueque.Libros
{
    /// <summary>Lista de libros que necesito: agregar, ver y eliminar.</summary>
    public partial class Necesito : PaginaProtegida
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
                return;

            Formularios.LlenarLista(ddlGrado, Validador.Grados, "Selecciona el grado...");
            rptMaterias.DataSource = Validador.Materias;
            rptMaterias.DataBind();
            CargarLista();
        }

        // Consulta y muestra mi lista de libros necesitados.
        private void CargarLista()
        {
            List<LibroNecesitado> lista = NecesitadoDAL.Listar(UsuarioId);
            rptNecesitados.DataSource = lista;
            rptNecesitados.DataBind();
            rptNecesitados.Visible = lista.Count > 0;
            phVacio.Visible = lista.Count == 0;
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            LibroNecesitado n = new LibroNecesitado();
            n.UsuarioId = UsuarioId;
            n.Titulo = txtTitulo.Text.Trim();
            n.Materia = txtMateria.Text.Trim();
            n.Grado = ddlGrado.SelectedValue;

            // Validación en el servidor.
            if (!Validador.EsTextoValido(n.Titulo, 150))
            {
                Master.MostrarError("Escribe el título (máximo 150 caracteres).");
                return;
            }
            if (!Validador.EsTextoValido(n.Materia, 60))
            {
                Master.MostrarError("Escribe la materia (máximo 60 caracteres).");
                return;
            }
            if (!Validador.EstaEnLista(n.Grado, Validador.Grados))
            {
                Master.MostrarError("Selecciona un grado válido.");
                return;
            }

            try
            {
                NecesitadoDAL.Agregar(n);
            }
            catch (Exception)
            {
                Master.MostrarError("No pudimos guardar el libro en este momento. Intenta de nuevo.");
                return;
            }

            // Limpiar el formulario y recargar la lista.
            txtTitulo.Text = "";
            txtMateria.Text = "";
            ddlGrado.SelectedIndex = 0;
            Master.MostrarExito("Se agregó \"" + n.Titulo + "\" a tu lista.");
            CargarLista();
        }

        protected void rptNecesitados_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "Eliminar")
                return;

            int id = Convert.ToInt32(e.CommandArgument);
            try
            {
                // Solo borra si el registro es del usuario logueado.
                if (NecesitadoDAL.Eliminar(id, UsuarioId))
                    Master.MostrarExito("Se quitó el libro de tu lista.");
                else
                    Master.MostrarError("No encontramos ese libro en tu lista.");
            }
            catch (Exception)
            {
                Master.MostrarError("No pudimos eliminar el libro en este momento. Intenta de nuevo.");
            }
            CargarLista();
        }
    }
}
