using System.ComponentModel.DataAnnotations;

namespace ApiIncidentes.Models.Dtos
{
    public class RefreshRequest
    {
        [Required]
        public string RefreshToken { get; set; }
    }
}
