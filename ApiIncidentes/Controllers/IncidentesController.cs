namespace ApiIncidentes.Controllers
{
    using ApiIncidentes.Models;
    using ApiIncidentes.Models.Dtos;
    using ApiIncidentes.Services.Interfaces;
    using Microsoft.AspNetCore.Mvc;

    [ApiController]
    [Route("api/[controller]")]
    public class IncidentesController : ControllerBase
    {
        private readonly IIncidenteService _service;
        public IncidentesController(IIncidenteService service) => _service = service;

        /// <summary>Crea un incidente: guarda con SP_PrimerGuardado, genera folio y lo retorna.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(IncidenteResult), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Crear([FromBody] IncidenteRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var folio = await _service.CrearIncidenteAsync(request);
            return Ok(new IncidenteResult { Exito = true, Folio = folio, Mensaje = "Guardado con éxito" });
        }
    }
}
