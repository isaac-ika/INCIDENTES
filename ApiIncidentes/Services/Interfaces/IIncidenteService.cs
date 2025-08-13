namespace ApiIncidentes.Services.Interfaces
{
    using ApiIncidentes.Models.Dtos;
    public interface IIncidenteService
    {
        Task<string> CrearIncidenteAsync(IncidenteRequest request);
    }
}
