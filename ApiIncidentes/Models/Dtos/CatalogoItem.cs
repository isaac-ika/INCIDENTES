
namespace ApiIncidentes.Models.Dtos
{
    public class CatalogoItem
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public int? PadreId { get; set; }
        public bool? Activo { get; set; }
    }
}
