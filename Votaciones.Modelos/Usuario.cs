using System.ComponentModel.DataAnnotations;

namespace Votaciones.Modelos
{
    public class Usuario
    {
        [Key] public int UsuarioId { get; set; }

        [Required]
        [MaxLength(10)]
        public string Cedula { get; set; }

        [Required]
        [MaxLength(100)]
        public string NombreCompleto { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        public bool Activo { get; set; }
    }
}
