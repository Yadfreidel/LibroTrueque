namespace LibroTrueque.Models
{
    /// <summary>Un libro que un padre está buscando.</summary>
    public class LibroNecesitado
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public string Titulo { get; set; }
        public string Materia { get; set; }
        public string Grado { get; set; }
    }
}
