using System;
using System.Collections.Generic;
using System.Web;
using LibroTrueque.Data;
using LibroTrueque.Models;
using LibroTrueque.Utilidades;

namespace LibroTrueque.Libros
{
    /// <summary>
    /// Catálogo: libros disponibles de OTROS padres, con búsqueda por título y grado.
    /// Los filtros viajan en la URL (Catalogo.aspx?titulo=...&amp;grado=...), así el enlace
    /// "Buscar en catálogo" de la página Necesito llega ya filtrado.
    /// </summary>
    public partial class Catalogo : PaginaProtegida
    {
        private const int MaximoResultados = 50; // igual al TOP (50) de la consulta

        // Se usa en el markup para mostrar u ocultar "Proponer intercambio".
        protected bool TengoLibrosDisponibles { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
                return;

            Formularios.LlenarLista(ddlGrado, Validador.Grados, "Todos los grados");

            // Leer y limpiar los filtros de la URL (validación en el servidor).
            string titulo = (Request.QueryString["titulo"] ?? "").Trim();
            if (titulo.Length > 150)
                titulo = titulo.Substring(0, 150);

            string grado = Request.QueryString["grado"] ?? "";
            if (!Validador.EstaEnLista(grado, Validador.Grados))
                grado = ""; // si el grado no es válido, no se filtra por grado

            txtBuscar.Text = titulo;
            ddlGrado.SelectedValue = grado;

            // ¿Tengo algún libro para ofrecer?
            TengoLibrosDisponibles = LibroDAL.ListarDisponiblesPropios(UsuarioId).Count > 0;
            phSinLibrosPropios.Visible = !TengoLibrosDisponibles;

            // Buscar (el texto va como parámetro: escribir comillas o SQL aquí no rompe nada).
            List<Libro> libros = LibroDAL.BuscarCatalogo(UsuarioId, titulo, grado);
            rptCatalogo.DataSource = libros;
            rptCatalogo.DataBind();
            phVacio.Visible = libros.Count == 0;

            if (libros.Count == MaximoResultados)
                litResultados.Text = "Se muestran los primeros " + MaximoResultados + " libros. Usa los filtros para afinar la búsqueda.";
            else if (libros.Count > 0)
                litResultados.Text = libros.Count == 1 ? "Se encontró 1 libro." : "Se encontraron " + libros.Count + " libros.";
        }

        // Al buscar, recargamos la página con los filtros en la URL.
        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            // UrlEncode convierte espacios, tildes y símbolos para que viajen bien en la URL.
            string url = "~/Libros/Catalogo.aspx?titulo=" + HttpUtility.UrlEncode(txtBuscar.Text.Trim())
                       + "&grado=" + HttpUtility.UrlEncode(ddlGrado.SelectedValue);
            Response.Redirect(url, true);
        }
    }
}
