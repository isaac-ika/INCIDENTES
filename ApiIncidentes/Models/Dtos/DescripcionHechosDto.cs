using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ApiIncidentes.Models.Dtos
{
    public class DescripcionHechosDto
    {

        [StringLength(40000, ErrorMessage = "Máximo 40000 caracteres")]
        public string? DescripcionHechos { get; set; }
    }
}
