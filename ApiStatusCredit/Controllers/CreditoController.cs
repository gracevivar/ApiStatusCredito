using ApiStatusCredit.Dtos;
using ApiStatusCredit.Services.Implementations;
using ApiStatusCredit.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiStatusCredit.Controllers
{
    [ApiController]
    [Route("api/creditos")]
    [Authorize]
    public class CreditoController : Controller
    {
        private readonly ICreditService _creditService;
        private readonly ILogger<CreditoController> _logger;

        public CreditoController(ICreditService creditService, ILogger<CreditoController> logger) 
        {
            _creditService = creditService;
            _logger = logger;
        }

        [HttpPost("respuesta")]
        public async Task<IActionResult> PostResponseSolicit([FromBody] RespuestaFinancierRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _creditService.ProcesarRespuestaAsync(request);
                return Ok(new { mensaje = "Respuesta procesada correctamente" });
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "No encontrada");
                return NotFound(new { error = ex.Message });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Error en datos");
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error interno");
                return StatusCode(500, new { error = "Error interno del servidor", message= ex.Message, stackTrace = ex.StackTrace });
            }
        }

        [HttpGet("respuesta/{numeroSolicitud}")]
        public async Task<IActionResult> GetRespuesta(string numeroSolicitud)
        {
            try
            {
                var detalle = await _creditService.ObtenerRespuestaAsync(numeroSolicitud);
                return Ok(detalle);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "No encontrada");
                return NotFound(new { error = ex.Message });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Error de validación al consultar respuesta");
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error interno");
                return StatusCode(500, new { error = "Error interno del servidor" });
            }
        }
    }
}
