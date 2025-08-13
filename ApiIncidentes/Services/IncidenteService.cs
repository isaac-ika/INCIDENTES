namespace ApiIncidentes.Services
{
    using ApiIncidentes.Models.Dtos;
    using ApiIncidentes.Repositories.Interfaces;
    using ApiIncidentes.Services.Interfaces;

    public class IncidenteService : IIncidenteService
    {
        private readonly IIncidenteRepository _repo;
        public IncidenteService(IIncidenteRepository repo) => _repo = repo;

        public Task<string> CrearIncidenteAsync(IncidenteRequest request)
            => _repo.InsertarIncidenteAsync(request);
    }
}
