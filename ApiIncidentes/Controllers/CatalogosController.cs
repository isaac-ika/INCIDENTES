
using ApiIncidentes.Models;
using ApiIncidentes.Models.Dtos;
using ApiIncidentes.Services;
using BenchmarkDotNet.Reports;
using BenchmarkDotNet.Running;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Prometheus;
using Swashbuckle.Swagger.Annotations;

namespace ApiIncidentes.Controllers
{
    /// <summary>Endpoints para obtener catálogos.</summary>
    [ApiController]
    [Route("api/catalogos")]
    [Produces("application/json")]
    public class CatalogosController : ControllerBase
    {
        private readonly CatalogosService _svc;
        public CatalogosController(CatalogosService svc) => _svc = svc;

        /// <summary>Catálogo de roles de persona.</summary>
        /// <returns>Lista de elementos de catálogo.</returns>
        [HttpGet("tipo-rol")]
        [SwaggerOperation("Obtiene roles de persona", Tags = new[] { "Catálogos" })]
        [ProducesResponseType(typeof(IEnumerable<CatalogoItem>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<CatalogoItem>>> TipoRol() => Ok(await _svc.TipoRol());

        /// <summary>Catálogo de nacionalidades.</summary>
        [HttpGet("tipo-nacionalidad")]
        [SwaggerOperation("Obtiene nacionalidades", Tags = new[] { "Catálogos" })]
        [ProducesResponseType(typeof(IEnumerable<CatalogoItem>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<CatalogoItem>>> TipoNacionalidad() => Ok(await _svc.TipoNacionalidad());

        /// <summary>Catálogo de géneros.</summary>
        [HttpGet("tipo-genero")]
        [SwaggerOperation("Obtiene géneros", Tags = new[] { "Catálogos" })]
        [ProducesResponseType(typeof(IEnumerable<CatalogoItem>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<CatalogoItem>>> TipoGenero() => Ok(await _svc.TipoGenero());

        /// <summary>Catálogo de calibres.</summary>
        [HttpGet("tipo-calibre")]
        [SwaggerOperation("Obtiene calibres", Tags = new[] { "Catálogos" })]
        [ProducesResponseType(typeof(IEnumerable<CatalogoItem>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<CatalogoItem>>> TipoCalibre() => Ok(await _svc.TipoCalibre());

        /// <summary>Catálogo de marcas de arma.</summary>
        [HttpGet("marca-arma")]
        [SwaggerOperation("Obtiene marcas de arma", Tags = new[] { "Catálogos" })]
        [ProducesResponseType(typeof(IEnumerable<CatalogoItem>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<CatalogoItem>>> MarcaArma() => Ok(await _svc.MarcaArma());

        /// <summary>Catálogo de modelos de arma.</summary>
        [HttpGet("modelo-arma")]
        [SwaggerOperation("Obtiene modelos de arma", Tags = new[] { "Catálogos" })]
        [ProducesResponseType(typeof(IEnumerable<CatalogoItem>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<CatalogoItem>>> ModeloArma() => Ok(await _svc.ModeloArma());

        /// <summary>Catálogo de tipos de arma.</summary>
        [HttpGet("tipo-arma")]
        [SwaggerOperation("Obtiene tipos de arma", Tags = new[] { "Catálogos" })]
        [ProducesResponseType(typeof(IEnumerable<CatalogoItem>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<CatalogoItem>>> TipoArma() => Ok(await _svc.TipoArma());

        /// <summary>Subtipos de arma por tipo padre.</summary>
        /// <param name="idPadre">ID del tipo padre.</param>
        [HttpGet("subtipos-arma")]
        [SwaggerOperation("Obtiene subtipos de arma", Tags = new[] { "Catálogos" })]
        [ProducesResponseType(typeof(IEnumerable<CatalogoItem>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<CatalogoItem>>> SubtiposArma([FromQuery] int idPadre)
            => Ok(await _svc.SubtiposArma(idPadre));

        /// <summary>Catálogo de clases de vehículo.</summary>
        [HttpGet("clase-vehiculo")]
        [SwaggerOperation("Obtiene clases de vehículo", Tags = new[] { "Catálogos" })]
        [ProducesResponseType(typeof(IEnumerable<CatalogoItem>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<CatalogoItem>>> ClaseVehiculo() => Ok(await _svc.ClaseVehiculo());

        /// <summary>Catálogo de tipos de vehículo.</summary>
        /// /// <param name="idPadre">ID del tipo padre.</param>
        [HttpGet("tipo-vehiculo")]
        [SwaggerOperation("Obtiene tipos de vehículo", Tags = new[] { "Catálogos" })]
        [ProducesResponseType(typeof(IEnumerable<CatalogoItem>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<CatalogoItem>>> TipoVehiculo([FromQuery] int idPadre)
            => Ok(await _svc.TipoVehiculo(idPadre));


        /// <summary>Catálogo de origen del incidente.</summary>
        [HttpGet("tipo-origen-incidente")]
        [SwaggerOperation("Obtiene origen del incidente", Tags = new[] { "Catálogos" })]
        [ProducesResponseType(typeof(IEnumerable<CatalogoItem>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<CatalogoItem>>> TipoOrigenIncidente() => Ok(await _svc.TipoOrigenIncidente());







        /// <summary>Catálogo de origen del incidente.</summary>
        [HttpGet("autoridad-responsable")]
        [SwaggerOperation("Obtiene origen del incidente", Tags = new[] { "Catálogos" })]
        [ProducesResponseType(typeof(IEnumerable<CatalogoItem>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<CatalogoItem>>> TipoAutoridadResponsable() => Ok(await _svc.TipoAutoridadResponsable());

        /// <summary>Catálogo de origen del incidente.</summary>
        [HttpGet("tipo-dependencia-recibe")]
        [SwaggerOperation("Obtiene origen del incidente", Tags = new[] { "Catálogos" })]
        [ProducesResponseType(typeof(IEnumerable<CatalogoItem>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<CatalogoItem>>> TipoDependenciaRecibe() => Ok(await _svc.TipoDependenciaRecibe());

        /// <summary>Catálogo de origen del incidente.</summary>
        [HttpGet("motivo")]
        [SwaggerOperation("Obtiene origen del incidente", Tags = new[] { "Catálogos" })]
        [ProducesResponseType(typeof(IEnumerable<CatalogoItem>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<CatalogoItem>>> Motivo() => Ok(await _svc.Motivo());

        /// <summary>Catálogo de origen del incidente.</summary>
        [HttpGet("marca-vehiculo")]
        [SwaggerOperation("Obtiene origen del incidente", Tags = new[] { "Catálogos" })]
        [ProducesResponseType(typeof(IEnumerable<CatalogoItem>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<CatalogoItem>>> MarcaVehiculo() => Ok(await _svc.MarcaVehiculo());

        /// <summary>Catálogo de origen del incidente.</summary>
        [HttpGet("estado")]
        [SwaggerOperation("Obtiene origen del incidente", Tags = new[] { "Catálogos" })]
        [ProducesResponseType(typeof(IEnumerable<CatalogoItem>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<CatalogoItem>>> Estado() => Ok(await _svc.Estado());

        /// <summary>Catálogo de tipos de vehículo.</summary>
        /// /// <param name="idPadre">ID del tipo padre.</param>
        [HttpGet("municipio")]
        [SwaggerOperation("Obtiene tipos de vehículo", Tags = new[] { "Catálogos" })]
        [ProducesResponseType(typeof(IEnumerable<CatalogoItem>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<CatalogoItem>>> Municipio([FromQuery] int idPadre)
            => Ok(await _svc.Municipio(idPadre));

        /// <summary>Catálogo de tipos de vehículo.</summary>
        /// /// <param name="idPadre">ID del tipo padre.</param>
        [HttpGet("sub-motivo")]
        [SwaggerOperation("Obtiene tipos de vehículo", Tags = new[] { "Catálogos" })]
        [ProducesResponseType(typeof(IEnumerable<CatalogoItem>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<CatalogoItem>>> SubMotivo([FromQuery] int idPadre)
            => Ok(await _svc.SubMotivo(idPadre));

        /// <summary>Catálogo de tipos de vehículo.</summary>
        /// /// <param name="idPadre">ID del tipo padre.</param>
        [HttpGet("sub-marca")]
        [SwaggerOperation("Obtiene tipos de vehículo", Tags = new[] { "Catálogos" })]
        [ProducesResponseType(typeof(IEnumerable<CatalogoItem>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<CatalogoItem>>> SubMarca([FromQuery] int idPadre)
            => Ok(await _svc.SubMarca(idPadre));


        /// <summary>
        /// Consulta un incidente por folio, fecha, motivo o estado 
        /// </summary>
        [HttpGet("consultar-incidente")]
        [SwaggerOperation("Consulta un incidente (solo un parámetro a la vez)", Tags = new[] { "Catálogos" })]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        public async Task<ActionResult<object>> ConsultarIncidente(
            [FromQuery] string? folio,
            [FromQuery] DateTime? fechaInicio,
            [FromQuery] DateTime? fechaFinal,
            [FromQuery] int? idMotivo,
            [FromQuery] string? estado)
        {
            var result = await _svc.ConsultarIncidenteAsync(
                folio, fechaInicio, fechaFinal, idMotivo, estado);
            return Ok(result);
        }


    }

}
