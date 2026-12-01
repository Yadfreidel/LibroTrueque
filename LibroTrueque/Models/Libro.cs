namespace LibroTrueque.Models
{
    /// <summary>Un libro que un padre ofrece para intercambiar.</summary>
    public class Libro
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public string Titulo { get; set; }
        public string Materia { get; set; }
        public string Grado { get; set; }
        public string Editorial { get; set; }
        public string EstadoFisico { get; set; }   // Nuevo, Bueno o Usado
        public bool Disponible { get; set; }       // false = ya fue intercambiado

        // Datos extra solo para mostrar en pantalla (no son columnas de la tabla Libros)
        public string NombreDueno { get; set; }    // catálogo: quién lo ofrece
        public bool Coincide { get; set; }         // catálogo: coincide con algo que necesito
        public bool TienePendientes { get; set; }  // mis libros: tiene propuestas pendientes
    }
}
