using System.Threading.Tasks;
using ApiIncidentes.Models.Dtos;

namespace ApiIncidentes.Repositories.Interfaces
{
    public interface IPerVehArmRepository
    {
        Task<string> GuardarAsync(PerVehArm request);
    }
}
