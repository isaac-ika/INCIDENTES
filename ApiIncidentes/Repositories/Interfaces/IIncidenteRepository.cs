using ApiIncidentes.Models.Dtos;

namespace ApiIncidentes.Repositories.Interfaces
{
    /// <summary>
    /// Define la persistencia de incidentes en la base de datos.
    /// </summary>
    public interface IIncidenteRepository
    {
        /// <summary>
        /// Inserta el incidente y retorna el folio generado.
        /// </summary>
        Task<string> InsertarIncidenteAsync(IncidenteRequest request);
    }
}
