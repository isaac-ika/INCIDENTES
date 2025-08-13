using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ApiIncidentes.Models.Dtos;
using ApiIncidentes.Services.Interfaces;

namespace ApiIncidentes.Controllers
{
    [ApiController]
    [Route("api/per-veh-arm")]
    public class PerVehArmController : ControllerBase
    {
        private readonly IPerVehArmService _svc;

        public PerVehArmController(IPerVehArmService svc) => _svc = svc;

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PerVehArm request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new PerVehArmResult
                {
                    Exito = false,
                    Folio = "",
                    Mensaje = "Datos inválidos",
                    Errores = ModelState
                });
            }

            var result = await _svc.GuardarAsync(request);
            return Ok(result);
        }
    }
}
