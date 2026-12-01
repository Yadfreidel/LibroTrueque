using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using LibroTrueque.Data;
using LibroTrueque.Models;
using LibroTrueque.Utilidades;

namespace LibroTrueque.Intercambios
{
    /// <summary>Propuestas recibidas (aceptar / rechazar) y enviadas (cancelar).</summary>
    public partial class MisIntercambios : PaginaProtegida
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                CargarIntercambios();
        }

        // Consulta y muestra las dos listas.
        private void CargarIntercambios()
        {
            List<Intercambio> recibidas = IntercambioDAL.ListarRecibidas(UsuarioId);
            rptRecibidas.DataSource = recibidas;
            rptRecibidas.DataBind();
            phRecibidasVacio.Visible = recibidas.Count == 0;

            int pendientes = 0;
            foreach (Intercambio i in recibidas)
            {
                if (i.Estado == "Pendiente")
                    pendientes++;
            }
            litPendientesRecibidas.Text = pendientes > 0 ? "(" + pendientes + " pendientes)" : "";

            List<Intercambio> enviadas = IntercambioDAL.ListarEnviadas(UsuarioId);
            rptEnviadas.DataSource = enviadas;
            rptEnviadas.DataBind();
            phEnviadasVacio.Visible = enviadas.Count == 0;
        }

        // Botones Aceptar / Rechazar de las propuestas recibidas.
        protected void rptRecibidas_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int intercambioId = Convert.ToInt32(e.CommandArgument);
            try
            {
                if (e.CommandName == "Aceptar")
                {
                    // Transacción: cambia estado, marca ambos libros como intercambiados y rechaza las demás.
                    string error = IntercambioDAL.Aceptar(intercambioId, UsuarioId);
                    if (error == null)
                        Master.MostrarExito("¡Intercambio aceptado! Abajo verás el teléfono del otro padre para coordinar la entrega.");
                    else
                        Master.MostrarError(error);
                }
                else if (e.CommandName == "Rechazar")
                {
                    if (IntercambioDAL.Rechazar(intercambioId, UsuarioId))
                        Master.MostrarExito("Rechazaste la propuesta. Tu libro sigue disponible en el catálogo.");
                    else
                        Master.MostrarError("Esta propuesta ya no está pendiente o no te pertenece.");
                }
            }
            catch (Exception)
            {
                Master.MostrarError("No pudimos responder la propuesta en este momento. Intenta de nuevo.");
            }
            CargarIntercambios();
        }

        // Botón Cancelar de las propuestas enviadas.
        protected void rptEnviadas_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "Cancelar")
                return;

            int intercambioId = Convert.ToInt32(e.CommandArgument);
            try
            {
                if (IntercambioDAL.Cancelar(intercambioId, UsuarioId))
                    Master.MostrarExito("Cancelaste la propuesta.");
                else
                    Master.MostrarError("Esta propuesta ya fue respondida y no se puede cancelar.");
            }
            catch (Exception)
            {
                Master.MostrarError("No pudimos cancelar la propuesta en este momento. Intenta de nuevo.");
            }
            CargarIntercambios();
        }
    }
}
