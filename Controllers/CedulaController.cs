using Microsoft.AspNetCore.Mvc;
using practicaSr.Tools;
using practicaSr.Models;

namespace practicaSr.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CedulaController : ControllerBase
    {
        private readonly ICedulaService _cedulaService;

        public CedulaController(ICedulaService cedulaService)
        {
            _cedulaService = cedulaService;
        }

        [HttpGet("{numero}")]
        public async Task<ActionResult<List<CedulaResultDto>>> GetCedula(string numero)
        {
            if (string.IsNullOrEmpty(numero)) return BadRequest("El número de cédula es requerido.");

            var resultados = await _cedulaService.ConsultarCedulaAsync(numero);

            if (resultados == null || resultados.Count == 0)
                return NotFound(new { message = "No se encontró información para la cédula proporcionada." });

            return Ok(resultados);
        }
    }
}