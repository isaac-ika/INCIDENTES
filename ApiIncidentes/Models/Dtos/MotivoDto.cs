using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ApiIncidentes.Models.Dtos
{
    public class MotivoDto
    {
        //[Range(1, int.MaxValue, ErrorMessage = "Categoría inválida")]
        //public int? Id_Categoria { get; set; }

        //[Range(1, int.MaxValue, ErrorMessage = "Subcategoría inválida")]
        //public int? Id_Subcategoria { get; set; }

        [Required(ErrorMessage = "Dependencia es obligatoria.")]
        [Range(1, int.MaxValue, ErrorMessage = "Motivo inválida")]
        public int? id_subcategoria { get; set; }
    }
}
