namespace ApiIncidentes.Services.Interfaces
{
    using ApiIncidentes.Models;
    using ApiIncidentes.Models.Dtos;
    public interface IIncidenteService
    {
        Task<IncidenteResult> CrearIncidenteAsync(IncidenteRequest request);

        Task<bool> ActualizarIncidenteAsync(System.Text.Json.JsonElement request);



    }
}
