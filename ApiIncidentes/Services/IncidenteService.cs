namespace ApiIncidentes.Services
{
    using ApiIncidentes.Models;
    using ApiIncidentes.Models.Dtos;
    using ApiIncidentes.Repositories.Interfaces;
    using ApiIncidentes.Services.Interfaces;

    public class IncidenteService : IIncidenteService
    {
        private readonly IIncidenteRepository _repo;
        public IncidenteService(IIncidenteRepository repo) => _repo = repo;

        public Task<IncidenteResult> CrearIncidenteAsync(IncidenteRequest request)
            => _repo.InsertarIncidenteAsync(request);
        public async Task<bool> ActualizarIncidenteAsync(System.Text.Json.JsonElement request)
            => await _repo.ActualizarIncidenteAsync(request);



    }
}
