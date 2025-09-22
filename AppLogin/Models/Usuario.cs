namespace AppLogin.Models
{
    public class Usuario
    {
        public int IdUsuario{ get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Clave { get; set; } = string.Empty;
    }
}
