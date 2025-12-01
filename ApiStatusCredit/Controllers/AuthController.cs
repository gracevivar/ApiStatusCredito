using ApiStatusCredit.Dtos;
using ApiStatusCredit.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Win32;
using System.Diagnostics;

namespace ApiStatusCredit.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;
        public AuthController(IAuthService authService, ILogger<AuthController> logger  )
        {
            _authService = authService;
            _logger = logger;
        }
        #region API login
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                var response = await _authService.LoginAsync(request);
                return Ok(response);

            }
            catch (UnauthorizedAccessException exU)
            {
                _logger.LogError(exU.Message, "Login invalido");
                return Unauthorized(new
                {
                    error = "Error en datos",
                    message = exU.Message,
                    stackTrace = exU.StackTrace
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en api de Login");
                return StatusCode(500, new {
                    error = "Error interno del servidor",
                    message = ex.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }
        #endregion


        #region API login
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> RegisterUser([FromBody] UserRequest request)
        {
            try
            {
                var response = await _authService.RegisterUserAsync(request);
                //return Ok(response);
                return CreatedAtAction("RegisterUser", response);
            }
            catch (ArgumentException exU)
            {
                _logger.LogWarning(exU.Message, "Error en registro");
                return BadRequest(new
                {
                    error = "Error en registro",
                    message = exU.Message,
                    stackTrace = exU.StackTrace
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en api de registro");
                return StatusCode(500, new
                {
                    error = "Error interno del servidor",
                    message = ex.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }
        #endregion

    }
}
