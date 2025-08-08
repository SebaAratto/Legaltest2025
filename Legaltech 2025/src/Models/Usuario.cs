namespace Legaltech2025.Models
{
    /// <summary>
    /// Representa un usuario del sistema.
    /// </summary>
    public class Usuario
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }
        public string Rol { get; set; }
        public string HashPassword { get; set; }
        public bool TwoFactorEnabled { get; set; }
    }
}
