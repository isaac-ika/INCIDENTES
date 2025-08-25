using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ApiIncidentes.Models.Dtos
{
    public class DatosGeneralesDto
    {
        [DataType(DataType.Date)]
        public DateTime? FechaCaptura { get; set; }

        [RegularExpression(@"^([01]\d|2[0-3]):([0-5]\d)$", ErrorMessage = "Formato de hora inválido (HH:mm)")]
        public string? HoraCaptura { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FechaIncidente { get; set; }

        [RegularExpression(@"^([01]\d|2[0-3]):([0-5]\d)$", ErrorMessage = "Formato de hora inválido (HH:mm)")]
        public string? HoraIncidente { get; set; }

        [Required(ErrorMessage = "TipoIncidente es obligatoria.")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres")]
        public string? TipoIncidente { get; set; }


        [Required(ErrorMessage = "AutoridadResp es obligatoria.")]
        [Range(1, int.MaxValue, ErrorMessage = "AutoridadResponsable inválida")]
        public int? AutoridadResp { get; set; }


        [Required(ErrorMessage = "OrigenIncidente es obligatoria.")]
        [Range(1, int.MaxValue, ErrorMessage = "OrigenIncidente inválido")]
        public int? OrigenIncidente { get; set; }



        [RegularExpression(
           @"^(https?://)?([A-Za-z0-9\-]+\.)+[A-Za-z]{2,6}(:\d{1,5})?(/.*)?$",
           ErrorMessage = "Debe ser una URL válida (con o sin http://)")]
        [StringLength(100)]
        public string? ReferenciaOrigen { get; set; }


        [RegularExpression(@"^[A-Za-z0-9 ]+$", ErrorMessage = "Solo letras, números y espacios")]
        [StringLength(100)]
        public string? AgenciaRecibe { get; set; }

        [Required(ErrorMessage = "Dependencia es obligatoria.")]
        [Range(1, int.MaxValue, ErrorMessage = "Dependencia inválida")]
        public int? Dependencia { get; set; }
    }
}
