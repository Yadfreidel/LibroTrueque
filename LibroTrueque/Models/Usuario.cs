namespace LibroTrueque.Models
{
    /// <summary>Un padre registrado. (La contraseña nunca viaja en este objeto.)</summary>
    public class Usuario
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public string Telefono { get; set; }
    }
}
