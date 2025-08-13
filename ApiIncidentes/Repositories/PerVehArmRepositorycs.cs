using ApiIncidentes.Models.Dtos;
using ApiIncidentes.Repositories.Interfaces;
using ApiIncidentes.Utils;
using System.Threading.Tasks;

namespace ApiIncidentes.Repositories
{
    public class PerVehArmRepository : IPerVehArmRepository
    {
        public Task<string> GuardarAsync(PerVehArm request)
        {
            var folio = FolioGenerator.Crear("PVA");
            return Task.FromResult(folio);
        }
    }
}
