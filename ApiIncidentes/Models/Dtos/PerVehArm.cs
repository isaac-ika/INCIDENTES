using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ApiIncidentes.Models.Dtos
{
    public class PerVehArm
    {
        [JsonPropertyName("personas")]
        public List<PersonaItem> Personas { get; set; } = new();

        [JsonPropertyName("vehiculos")]
        public List<VehiculoItem> Vehiculos { get; set; } = new();

        [JsonPropertyName("armas")]
        public List<ArmaItem> Armas { get; set; } = new();

        public class PersonaItem
        {
            [RegularExpression(@"^$|^(CON VIDA|SIN VIDA)$")]
            [JsonPropertyName("condicion")]
            public string? Condicion { get; set; }

            [RegularExpression(@"^$|^(SI|NO)$")]
            [JsonPropertyName("lesiones")]
            public string? Lesiones { get; set; }

            [RegularExpression(@"^$|^[A-Za-zÁÉÍÓÚáéíóúÑñ\s]{2,30}$")]
            [JsonPropertyName("apaterno")]
            public string? Apaterno { get; set; }

            [RegularExpression(@"^$|^[A-Za-zÁÉÍÓÚáéíóúÑñ\s]{2,30}$")]
            [JsonPropertyName("amaterno")]
            public string? Amaterno { get; set; }

            [RegularExpression(@"^$|^[A-Za-zÁÉÍÓÚáéíóúÑñ\s]{2,30}$")]
            [JsonPropertyName("nombres")]
            public string? Nombres { get; set; }

            [RegularExpression(@"^$|^(M|F|OTRO)$")]
            [JsonPropertyName("sexo")]
            public string? Sexo { get; set; }

            [RegularExpression(@"^$|^\d{4}-\d{2}-\d{2}$")]
            [JsonPropertyName("fechaNac")]
            public string? FechaNac { get; set; }

            [Range(0, 150)]
            [JsonPropertyName("edad")]
            public int? Edad { get; set; }

            [Range(1, int.MaxValue)]
            [JsonPropertyName("id_nacionalidad")]
            public int? IdNacionalidad { get; set; }

            [Range(1, int.MaxValue)]
            [JsonPropertyName("id_rolPersona")]
            public int? IdRolPersona { get; set; }

            [RegularExpression(@"^$|^(SI|NO)$")]
            [JsonPropertyName("menorEdad")]
            public string? MenorEdad { get; set; }

            [RegularExpression(@"^$|^[A-Za-zÁÉÍÓÚáéíóúÑñ0-9\s\.,;:\-\(\)#\/]{5,300}$")]
            [JsonPropertyName("observacionesPersona")]
            public string? ObservacionesPersona { get; set; }
        }

        public class VehiculoItem
        {
            [Range(1, int.MaxValue)]
            [JsonPropertyName("id_claseVehiculo")]
            public int? IdClaseVehiculo { get; set; }

            [Range(1930, 2099)]
            [JsonPropertyName("anioModeloVeh")]
            public int? AnioModeloVeh { get; set; }

            [Range(1, int.MaxValue)]
            [JsonPropertyName("id_tipoVehiculo")]
            public int? IdTipoVehiculo { get; set; }

            [Range(1, int.MaxValue)]
            [JsonPropertyName("id_marcaVeh")]
            public int? IdMarcaVeh { get; set; }

            [RegularExpression(@"^$|^[A-Za-z0-9]{7,10}$")]
            [JsonPropertyName("placa")]
            public string? Placa { get; set; }

            [Range(1, int.MaxValue)]
            [JsonPropertyName("id_submarcaVeh")]
            public int? IdSubmarcaVeh { get; set; }

            [RegularExpression(@"^$|^[A-Za-z0-9]{4,17}$")]
            [JsonPropertyName("serie")]
            public string? Serie { get; set; }

            [RegularExpression(@"^$|^[A-Za-zÁÉÍÓÚáéíóúÑñ\s]{3,20}$")]
            [JsonPropertyName("colorVeh")]
            public string? ColorVeh { get; set; }

            [RegularExpression(@"^$|^[A-Za-zÁÉÍÓÚáéíóúÑñ0-9\s\.,;:\-\(\)#\/]{5,300}$")]
            [JsonPropertyName("caracteristicasVehiculo")]
            public string? CaracteristicasVehiculo { get; set; }
        }

        public class ArmaItem : IValidatableObject
        {
            [RegularExpression(@"^$|^(CORTA|LARGA|BLANCA)$")]
            [JsonPropertyName("clasificacionArma")]
            public string? ClasificacionArma { get; set; }

            [Range(1, int.MaxValue)]
            [JsonPropertyName("id_tipoArma")]
            public int? IdTipoArma { get; set; }

            [Range(1, int.MaxValue)]
            [JsonPropertyName("id_marcaArma")]
            public int? IdMarcaArma { get; set; }

            [Range(1, int.MaxValue)]
            [JsonPropertyName("id_modeloArma")]
            public int? IdModeloArma { get; set; }

            [Range(1, int.MaxValue)]
            [JsonPropertyName("id_calibreArma")]
            public int? IdCalibreArma { get; set; }

            [RegularExpression(@"^$|^[A-Za-zÁÉÍÓÚáéíóúÑñ0-9\s\.,;:\-\(\)#\/]{5,300}$")]
            [JsonPropertyName("observacionArma")]
            public string? ObservacionArma { get; set; }

            [RegularExpression(@"^$|^[A-Za-z0-9]{4,20}$")]
            [JsonPropertyName("matriculaArma")]
            public string? MatriculaArma { get; set; }

            [RegularExpression(@"^$|^(CARTUCHOS|CARGADORES)$")]
            [JsonPropertyName("tipoAccesorio")]
            public string? TipoAccesorio { get; set; }

            [Range(0, 999)]
            [JsonPropertyName("cartuchos")]
            public int? Cartuchos { get; set; }

            [Range(0, 999)]
            [JsonPropertyName("cargadores")]
            public int? Cargadores { get; set; }

            [RegularExpression(@"^$|^[A-Za-zÁÉÍÓÚáéíóúÑñ0-9\s\.,;:\-\(\)#\/]{5,300}$")]
            [JsonPropertyName("observacionBlanca")]
            public string? ObservacionBlanca { get; set; }

            public IEnumerable<ValidationResult> Validate(ValidationContext context)
            {
                if (string.Equals(ClasificacionArma, "BLANCA", StringComparison.OrdinalIgnoreCase))
                {
                    if (string.IsNullOrWhiteSpace(ObservacionBlanca))
                        yield return new ValidationResult("observacionBlanca es obligatoria cuando clasificacionArma = BLANCA.", new[] { nameof(ObservacionBlanca) });
                }

                if (string.Equals(ClasificacionArma, "CORTA", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(ClasificacionArma, "LARGA", StringComparison.OrdinalIgnoreCase))
                {
                    if (IdTipoArma is null || IdTipoArma <= 0)
                        yield return new ValidationResult("id_tipoArma es obligatorio cuando clasificacionArma = CORTA/LARGA.", new[] { nameof(IdTipoArma) });
                    if (IdMarcaArma is null || IdMarcaArma <= 0)
                        yield return new ValidationResult("id_marcaArma es obligatorio cuando clasificacionArma = CORTA/LARGA.", new[] { nameof(IdMarcaArma) });
                    if (IdModeloArma is null || IdModeloArma <= 0)
                        yield return new ValidationResult("id_modeloArma es obligatorio cuando clasificacionArma = CORTA/LARGA.", new[] { nameof(IdModeloArma) });
                    if (IdCalibreArma is null || IdCalibreArma <= 0)
                        yield return new ValidationResult("id_calibreArma es obligatorio cuando clasificacionArma = CORTA/LARGA.", new[] { nameof(IdCalibreArma) });
                }
            }
        }
    }
}
