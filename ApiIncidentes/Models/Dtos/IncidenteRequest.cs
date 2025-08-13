
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ApiIncidentes.Models.Dtos
{
    public class IncidenteRequest
    {
        public InformacionPrincipalDto? InformacionPrincipal { get; set; }
        public DatosGeneralesDto? DatosGenerales { get; set; }

        [MinLength(1, ErrorMessage = "Debe haber al menos un motivo")]
        public List<MotivoDto>? Motivos { get; set; }

        public UbicacionDto? Ubicacion { get; set; }
        public DescripcionHechosDto? DescripcionHechos { get; set; }
    }
}