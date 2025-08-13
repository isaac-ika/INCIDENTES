using System.ComponentModel.DataAnnotations;

namespace ApiIncidentes.Models.Dtos
{
    public class LoginRequest
    {
        [Required, MaxLength(50)]
        public string Usuario { get; set; }

        [Required, MinLength(6), MaxLength(100)]
        public string Contrasena { get; set; }

    }
}
