using System.Web.UI.WebControls;

namespace LibroTrueque.Utilidades
{
    /// <summary>Ayudas para llenar controles de formularios.</summary>
    public static class Formularios
    {
        // Llena una lista desplegable con una primera opción vacía (ej. "Selecciona...") y los valores dados.
        public static void LlenarLista(DropDownList lista, string[] valores, string textoInicial)
        {
            lista.Items.Clear();
            lista.Items.Add(new ListItem(textoInicial, ""));
            foreach (string valor in valores)
            {
                lista.Items.Add(new ListItem(valor, valor));
            }
        }
    }
}
