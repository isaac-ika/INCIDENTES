using ApiIncidentes.Models;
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
        Task<IncidenteResult> InsertarIncidenteAsync(IncidenteRequest request);

        Task<bool> ActualizarIncidenteAsync(System.Text.Json.JsonElement request);



    }




}
