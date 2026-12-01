using System;

namespace LibroTrueque.Models
{
    /// <summary>Una propuesta de intercambio: un libro mío por un libro de otro padre.</summary>
    public class Intercambio
    {
        public int Id { get; set; }
        public int LibroSolicitadoId { get; set; }
        public int LibroOfrecidoId { get; set; }
        public int SolicitanteId { get; set; }
        public string Estado { get; set; }          // Pendiente, Aceptado o Rechazado
        public DateTime Fecha { get; set; }
        public DateTime? FechaRespuesta { get; set; }

        // Datos extra para mostrar en "Mis intercambios"
        public string TituloSolicitado { get; set; }
        public string TituloOfrecido { get; set; }
        public string NombreOtroPadre { get; set; }   // la otra persona del intercambio
        public string TelefonoOtroPadre { get; set; } // SOLO viene lleno si Estado = Aceptado
    }
}
