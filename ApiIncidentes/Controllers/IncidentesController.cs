namespace ApiIncidentes.Controllers
{
    using ApiIncidentes.Models;
    using ApiIncidentes.Models.Dtos;
    using ApiIncidentes.Services.Interfaces;
    using BenchmarkDotNet.Running;
    using Microsoft.AspNetCore.Mvc;
    using Swashbuckle.Swagger.Annotations;
    using System.Threading.Tasks;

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

            // ahora el servicio devuelve IncidenteResult
            var resultado = await _service.CrearIncidenteAsync(request);
            return Ok(resultado);
        }




        [HttpPut("actualizar-incidente")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ActualizarIncidente([FromBody] System.Text.Json.JsonElement request)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { exito = false, mensaje = "Request inválido." });

            try
            {
                var resultado = await _service.ActualizarIncidenteAsync(request);

                if (resultado)
                {
                    return Ok(new { exito = true, mensaje = "Actualizado con éxito" });
                }
                else
                {
                    return BadRequest(new { exito = false, mensaje = "No se actualizó ningún registro." });
                }
            }
            catch (Exception ex)
            {
               
                return BadRequest(new { exito = false, mensaje = $"Error al actualizar: {ex.Message}" });
            }
        }






    }
}
