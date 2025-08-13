using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ApiIncidentes.Models.Dtos
{
    public class UbicacionDto
    {
        [RegularExpression(@"^[A-Za-z0-9 ]+$", ErrorMessage = "Solo letras, números y espacios")]
        [StringLength(100)]
        public string? Estado { get; set; }

        [RegularExpression(@"^[A-Za-z0-9 ]+$", ErrorMessage = "Solo letras, números y espacios")]
        [StringLength(100)]
        public string? Municipio { get; set; }

        [RegularExpression(@"^[A-Za-z0-9 ]*$", ErrorMessage = "Solo letras, números y espacios")]
        [StringLength(100)]
        public string? Localidad { get; set; }

        public string? LocalidadManual { get; set; }
        public string? Colonia { get; set; }
        public string? ColoniaManual { get; set; }
        public string? Calle { get; set; }
        public string? CalleManual { get; set; }
        public string? NoExt { get; set; }
        public string? EntreCalle { get; set; }
        public string? EntreCalleManual { get; set; }
        public string? NoInt { get; set; }

        [JsonPropertyName("yCalle")]
        public string? YCalle { get; set; }
        public string? YCalleManual { get; set; }

        [RegularExpression(@"^\d{1,5}$", ErrorMessage = "Código postal de 1 a 5 dígitos")]
        public string? CP { get; set; }

        public string? Referencias { get; set; }

        [StringLength(50, ErrorMessage = "Máximo 50 caracteres")]
        public string? TipoUbicacion { get; set; }

        [Range(14.540833, 32.718333, ErrorMessage = "Latitud fuera de rango para México")]
        public decimal? Latitud { get; set; }

        [RegularExpression(@"^-?\d+(\.\d{1,6})?$", ErrorMessage = "Hasta 6 decimales")]
        public decimal? LongitudCoord { get; set; }

        public string? Tramo { get; set; }
        public string? Kilometro { get; set; }
    }
}
