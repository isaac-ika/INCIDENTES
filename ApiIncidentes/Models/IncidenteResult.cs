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
        /// Mensaje adicional  “Guardado con éxito” .
        /// </summary>
        public string Mensaje { get; set; } = string.Empty;

        /// <summary>
        /// Id_Incidente generado por la base de datos.
        /// </summary>
        public int ID_Incidente { get; set; } = 0;
    }
}
