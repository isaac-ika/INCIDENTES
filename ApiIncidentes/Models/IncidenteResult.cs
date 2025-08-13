namespace ApiIncidentes.Models
{
    /// <summary>
    /// Resultado del proceso de guardar un incidente.
    /// </summary>
    public class IncidenteResult
    {
        /// <summary>
        /// Indica si la operación fue exitosa.
        /// </summary>
        public bool Exito { get; set; }

        /// <summary>
        /// Folio generado por la base de datos o lógica de negocio.
        /// </summary>
        public string Folio { get; set; } = string.Empty;

        /// <summary>
        /// Mensaje adicional (por ejemplo “Guardado con éxito” o detalle de error).
        /// </summary>
        public string Mensaje { get; set; } = string.Empty;
    }
}
