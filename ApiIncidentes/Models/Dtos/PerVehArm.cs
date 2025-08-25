using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ApiIncidentes.Models.Dtos
{
    public class PerVehArm : IValidatableObject
    {
        
        [Required(ErrorMessage = "idIncidente es obligatorio.")]
        [JsonPropertyName("idIncidente")]
        public int idincidente { get; set; }

        [JsonPropertyName("personasBandera")]
        public bool personasBandera { get; set; }

        [JsonPropertyName("vehiculosBandera")]
        public bool vehiculosBandera { get; set; }

        [JsonPropertyName("armasBandera")]
        public bool armasBandera { get; set; }

        // ────────────────────────────── Listas ────────────────────────────────
        [ValidateNever]
        [JsonPropertyName("personas")]
        public List<PersonaItem> Personas { get; set; } = new();

        [ValidateNever]
        [JsonPropertyName("vehiculos")]
        public List<VehiculoItem> Vehiculos { get; set; } = new();

        [ValidateNever]
        [JsonPropertyName("armas")]
        public List<ArmaItem> Armas { get; set; } = new();

        // ─────────────────────  Validación condicional  ───────────────────────
        public IEnumerable<ValidationResult> Validate(ValidationContext ctx)
        {
            if (personasBandera && Personas.Any())
                foreach (var vr in ValidateLista(Personas, "Personas", ctx)) yield return vr;

            if (vehiculosBandera && Vehiculos.Any())
                foreach (var vr in ValidateLista(Vehiculos, "Vehiculos", ctx)) yield return vr;

            if (armasBandera && Armas.Any())
                foreach (var vr in ValidateLista(Armas, "Armas", ctx)) yield return vr;
        }

        private static IEnumerable<ValidationResult> ValidateLista<T>(
            IList<T> lista, string nombre, ValidationContext root)
        {
            foreach (var (elem, idx) in lista.Select((v, i) => (v, i)))
            {
                var res = new List<ValidationResult>();
                Validator.TryValidateObject(elem, new ValidationContext(elem, root, null), res, true);

                foreach (var r in res)
                    yield return new ValidationResult(
                        $"{nombre}[{idx}]: {r.ErrorMessage}",
                        r.MemberNames.Select(m => $"{nombre}[{idx}].{m}"));
            }
        }

        // ─────────────────────────  Sub-clases  ───────────────────────────────

        public class PersonaItem
        {
            [Required, Range(0, 1)]
            [JsonPropertyName("condicion")]
            public int? condicion { get; set; }

            [Required, Range(0, 1)]
            [JsonPropertyName("lesiones")]
            public int? lesiones { get; set; }

            [Required, StringLength(30, MinimumLength = 2)]
            [JsonPropertyName("apaterno")]
            public string? Apaterno { get; set; }

            [StringLength(30, MinimumLength = 2)]
            [JsonPropertyName("amaterno")]
            public string? Amaterno { get; set; }

            [Required, StringLength(30, MinimumLength = 2)]
            [JsonPropertyName("nombres")]
            public string? Nombres { get; set; }

            [Required, Range(1, 3)]
            [JsonPropertyName("sexo")]
            public int? Sexo { get; set; }

            [RegularExpression(@"^\d{4}-\d{2}-\d{2}$")]
            [JsonPropertyName("fechaNac")]
            public string? FechaNac { get; set; }

            [Required, Range(0, 200)]
            [JsonPropertyName("id_nacionalidad")]
            public int? IdNacionalidad { get; set; }

            [JsonPropertyName("edad")]
            public int? Edad { get; set; }

            [Required, Range(0, 100)]
            [JsonPropertyName("id_rolPersona")]
            public int? IdRolPersona { get; set; }


            [Required, Range(0, 1)]
            [JsonPropertyName("menorEdad")]
            public int? menorEdad { get; set; }

            

            [StringLength(300, MinimumLength = 5)]
            [JsonPropertyName("observacionesPersona")]
            public string? ObservacionesPersona { get; set; }
        }

        public class VehiculoItem : IValidatableObject
        {
            [Required, RegularExpression(@"^\d{4}$")]
            [JsonPropertyName("anioModeloVeh")]
            public string? AnioModeloVeh { get; set; }

            public IEnumerable<ValidationResult> Validate(ValidationContext vc)
            {
                if (!string.IsNullOrWhiteSpace(AnioModeloVeh) &&
                    int.TryParse(AnioModeloVeh, out int y))
                {
                    int max = DateTime.Now.Year + 1;
                    if (y < 1930 || y > max)
                        yield return new ValidationResult(
                            $"Año fuera de rango (1930-{max}).",
                            new[] { nameof(AnioModeloVeh) });
                }
            }

            [Required, Range(0, 99999)]
            [JsonPropertyName("id_tipoVehiculo")]
            public int? IdTipoVehiculo { get; set; }

            [Required, Range(0, 99999)]
            [JsonPropertyName("id_submarcaVeh")]
            public int? IdSubmarcaVeh { get; set; }

            [Required, StringLength(10, MinimumLength = 4)]
            [RegularExpression(@"^[A-Za-z0-9]+$")]
            [JsonPropertyName("placa")]
            public string? Placa { get; set; }

            [Required, StringLength(17, MinimumLength = 4)]
            [RegularExpression(@"^[A-Za-z0-9]+$")]
            [JsonPropertyName("serie")]
            public string? Serie { get; set; }

            [Required, StringLength(30, MinimumLength = 4)]
            [JsonPropertyName("colorVeh")]
            public string? ColorVeh { get; set; }

            [StringLength(300, MinimumLength = 5)]
            [JsonPropertyName("caracteristicasVehiculo")]
            public string? CaracteristicasVehiculo { get; set; }
        }

        public class ArmaItem : IValidatableObject
        {
            [Range(1, int.MaxValue)]
            [JsonPropertyName("id_tipoArma")]
            public int? IdTipoArma { get; set; }

            [JsonPropertyName("id_marcaArma")]
            public int? IdMarcaArma { get; set; }

            [JsonPropertyName("id_modeloArma")]
            public int? IdModeloArma { get; set; }

            [JsonPropertyName("id_calibreArma")]
            public int? IdCalibreArma { get; set; }

            [StringLength(300)]
            [JsonPropertyName("observacionArma")]
            public string? ObservacionArma { get; set; }

            [StringLength(20, MinimumLength = 5)]
            [RegularExpression(@"^[A-Za-z0-9]+$")]
            [JsonPropertyName("matriculaArma")]
            public string? MatriculaArma { get; set; }

            [RegularExpression(@"^(CARGADORES|CARTUCHOS)?$")]
            [JsonPropertyName("tipoAccesorio")]
            public string? TipoAccesorio { get; set; }

            [RegularExpression(@"^\d{1,5}$")]
            [JsonPropertyName("cargadoresCantidad")]
            public string? CargadoresCantidad { get; set; }

            [StringLength(300)]
            [JsonPropertyName("cargadoresDesc")]
            public string? CargadoresDesc { get; set; }

            [RegularExpression(@"^(CARTUCHOS|CARGADORES)?$")]
            [JsonPropertyName("tipoAccesorio2")]
            public string? TipoAccesorio2 { get; set; }

            [RegularExpression(@"^\d{1,5}$")]
            [JsonPropertyName("cartuchosCantidad")]
            public string? CartuchosCantidad { get; set; }

            [StringLength(300)]
            [JsonPropertyName("cartuchosDesc")]
            public string? CartuchosDesc { get; set; }

            public IEnumerable<ValidationResult> Validate(ValidationContext ctx)
            {
                // Cantidad ⇒ descripción ≥ 5
                if (!string.IsNullOrWhiteSpace(CargadoresCantidad) &&
                    (string.IsNullOrWhiteSpace(CargadoresDesc) || CargadoresDesc.Length < 5))
                    yield return new ValidationResult(
                        "Descripción de cargadores min 5 caracteres.",
                        new[] { nameof(CargadoresDesc) });

                if (!string.IsNullOrWhiteSpace(CartuchosCantidad) &&
                    (string.IsNullOrWhiteSpace(CartuchosDesc) || CartuchosDesc.Length < 5))
                    yield return new ValidationResult(
                        "Descripción de cartuchos min 5 caracteres.",
                        new[] { nameof(CartuchosDesc) });

                if (IdTipoArma is null) yield break;

                // Arma blanca (4)
                if (IdTipoArma == 4 &&
                    (string.IsNullOrWhiteSpace(ObservacionArma) || ObservacionArma.Length < 5))
                    yield return new ValidationResult(
                        "Observación obligatoria para armas blancas.",
                        new[] { nameof(ObservacionArma) });

                // Arma de fuego (2,3)
                if (IdTipoArma == 2 || IdTipoArma == 3)
                {
                    if (string.IsNullOrWhiteSpace(TipoAccesorio))
                        yield return new ValidationResult(
                            "tipoAccesorio obligatorio para armas de fuego.",
                            new[] { nameof(TipoAccesorio) });

                    if (!IdMarcaArma.HasValue || IdMarcaArma <= 0)
                        yield return new ValidationResult(
                            "id_marcaArma obligatorio para armas de fuego.",
                            new[] { nameof(IdMarcaArma) });

                    if (!IdModeloArma.HasValue || IdModeloArma <= 0)
                        yield return new ValidationResult(
                            "id_modeloArma obligatorio para armas de fuego.",
                            new[] { nameof(IdModeloArma) });
                }
            }
        }
    }
}
