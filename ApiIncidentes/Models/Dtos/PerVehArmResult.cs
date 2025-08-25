namespace ApiIncidentes.Models.Dtos
{

    /// <summary>
    /// Resultado del proceso de guardar detalle de incidente (PERSONAS.VEHICULOS Y  ARMAS).
    /// </summary>
    public class PerVehArmResult
    {
        /// <summary>
        /// Resultado del proceso de guardar datlle de un  incidente.
        /// </summary>
        public bool Exito { get; set; }

        /// <summary>
        /// Mensaje adicional  “Guardado con éxito” .
        /// </summary>
        public string Mensaje { get; set; } = "";

        /// <summary>
        /// Mensaje adicional de algun error ocurrido .
        /// </summary>
        public object? Errores { get; set; }
    }
}
