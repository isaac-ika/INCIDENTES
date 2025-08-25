using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ApiIncidentes.Models.Dtos;

public class UbicacionDto : IValidatableObject
{
   
    [JsonPropertyName("urbanaBandera")]
    public bool UrbanaBandera { get; set; }

    [JsonPropertyName("coordenadasBandera")]
    public bool CoordenadasBandera { get; set; }

    [JsonPropertyName("tramoCarreteraBandera")]
    public bool TramoCarreteraBandera { get; set; }

  
    [Required, RegularExpression(@"^[A-Za-z0-9 ]+$"), StringLength(100)]
    public string? Estado { get; set; }

    [Required, RegularExpression(@"^[A-Za-z0-9 ]+$"), StringLength(100)]
    public string? Municipio { get; set; }

    [RegularExpression(@"^[A-Za-z0-9 ]*$"), StringLength(100)]
    public string? Localidad { get; set; }

    [RegularExpression(@"^[A-Za-z0-9 ]*$"), StringLength(30)]
    public string? LocalidadManual { get; set; }

    [RegularExpression(@"^[A-Za-z0-9 ]*$"), StringLength(100)]
    public string? Colonia { get; set; }

    [RegularExpression(@"^[A-Za-z0-9 ]*$"), StringLength(30)]
    public string? ColoniaManual { get; set; }

    [RegularExpression(@"^[A-Za-z0-9 ]*$"), StringLength(100)]
    public string? Calle { get; set; }

    [RegularExpression(@"^[A-Za-z0-9 ]*$"), StringLength(60)]
    public string? CalleManual { get; set; }

    [RegularExpression(@"^[A-Za-z0-9 ]*$"), StringLength(100)]
    public string? EntreCalle { get; set; }

    [RegularExpression(@"^[A-Za-z0-9 ]*$"), StringLength(60)]
    public string? EntreCalleManual { get; set; }

    [JsonPropertyName("yCalle")]
    public string? YCalle { get; set; }

    [JsonPropertyName("YCalleManual")]
    public string? YCalleManual { get; set; }

    
    [RegularExpression(@"^[A-Za-z0-9 ]*$"), StringLength(5)]
    public string? NoExt { get; set; }

    [RegularExpression(@"^[A-Za-z0-9 ]*$"), StringLength(5)]
    public string? NoInt { get; set; }

    [RegularExpression(@"^\d{1,5}$", ErrorMessage = "Código postal de 5 dígitos")]
    public string? CP { get; set; }

    [JsonPropertyName("Referencias")]
    public string? Referencias { get; set; }

   
    [StringLength(50)]
    public string? TipoUbicacion { get; set; }

    [Range(14.540833, 32.718333)]
    public decimal? Latitud { get; set; }

    [RegularExpression(@"^-?\d+(\.\d{1,6})?$")]
    public decimal? LongitudCoord { get; set; }

   
    [StringLength(50)]
    public string? Tramo { get; set; }

    [RegularExpression(@"^(?:0|[1-9]\d{0,4})(?:\.\d{1,3})?$")]
    [JsonPropertyName("kilometro")]
    public string? Kilometro { get; set; }

    
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
       
        if (UrbanaBandera)
        {
            if (string.IsNullOrWhiteSpace(Localidad) && string.IsNullOrWhiteSpace(LocalidadManual))
                yield return new ValidationResult("Localidad o LocalidadManual es obligatoria.",
                    new[] { nameof(Localidad), nameof(LocalidadManual) });

            if (string.IsNullOrWhiteSpace(Colonia) && string.IsNullOrWhiteSpace(ColoniaManual))
                yield return new ValidationResult("Colonia o ColoniaManual es obligatoria.",
                    new[] { nameof(Colonia), nameof(ColoniaManual) });

            if (string.IsNullOrWhiteSpace(Calle) && string.IsNullOrWhiteSpace(CalleManual))
                yield return new ValidationResult("Calle o CalleManual es obligatoria.",
                    new[] { nameof(Calle), nameof(CalleManual) });

            if (string.IsNullOrWhiteSpace(EntreCalle) && string.IsNullOrWhiteSpace(EntreCalleManual))
                yield return new ValidationResult("EntreCalle o EntreCalleManual es obligatoria.",
                    new[] { nameof(EntreCalle), nameof(EntreCalleManual) });

            if (string.IsNullOrWhiteSpace(YCalle) && string.IsNullOrWhiteSpace(YCalleManual))
                yield return new ValidationResult("YCalle o YCalleManual es obligatoria.",
                    new[] { nameof(YCalle), nameof(YCalleManual) });
        }

      
        if (CoordenadasBandera)
        {
            if (Latitud == null)
                yield return new ValidationResult(
                    "Latitud es obligatoria cuando CoordenadasBandera es true.",
                    new[] { nameof(Latitud) });

            if (LongitudCoord == null)
                yield return new ValidationResult(
                    "LongitudCoord es obligatoria cuando CoordenadasBandera es true.",
                    new[] { nameof(LongitudCoord) });
        }

      
        if (TramoCarreteraBandera)
        {
            if (string.IsNullOrWhiteSpace(Tramo))
                yield return new ValidationResult(
                    "Tramo es obligatorio cuando TramoCarreteraBandera es true.",
                    new[] { nameof(Tramo) });

            if (string.IsNullOrWhiteSpace(Kilometro))
                yield return new ValidationResult(
                    "Kilometro es obligatorio cuando TramoCarreteraBandera es true.",
                    new[] { nameof(Kilometro) });
        }
    }
}
