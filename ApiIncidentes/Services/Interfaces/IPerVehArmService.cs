using System.Threading.Tasks;
using ApiIncidentes.Models.Dtos;

namespace ApiIncidentes.Services.Interfaces
{
    public interface IPerVehArmService
    {
        Task<PerVehArmResult> GuardarAsync(PerVehArm request);
    }
}
