namespace ApiIncidentes.Models.Dtos
{
    public class PerVehArmResult
    {
        public bool Exito { get; set; }
        public string Folio { get; set; } = "";
        public string Mensaje { get; set; } = "";
        public object? Errores { get; set; }
    }
}
