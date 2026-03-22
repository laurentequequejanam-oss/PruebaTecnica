using System.ComponentModel.DataAnnotations;

namespace PruebaTecnica.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        public string NombreCompleto { get; set; }
        public string Correo { get; set; }
        public bool Esta_Activo { get; set; } = true;
        public bool Esta_Bloqueado { get; set; } = false;
        public int CVF { get; set; } = 0;
        public DateTime? FechaBloqueo { get; set; }
    }
}