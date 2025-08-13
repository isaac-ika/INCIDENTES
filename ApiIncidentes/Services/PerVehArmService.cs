using ApiIncidentes.Models.Dtos;
using ApiIncidentes.Repositories.Interfaces;
using ApiIncidentes.Services.Interfaces;
using System.Threading.Tasks;

namespace ApiIncidentes.Services
{
    public class PerVehArmService : IPerVehArmService
    {
        private readonly IPerVehArmRepository _repo;

        public PerVehArmService(IPerVehArmRepository repo) => _repo = repo;

        public async Task<PerVehArmResult> GuardarAsync(PerVehArm request)
        {
            var folio = await _repo.GuardarAsync(request);
            return new PerVehArmResult
            {
                Exito = true,
                Folio = folio,
                Mensaje = "Guardado con éxito"
            };
        }
    }
}
