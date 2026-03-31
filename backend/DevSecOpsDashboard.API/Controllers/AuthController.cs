using DevSecOpsDashboard.API.DTOs;
using DevSecOpsDashboard.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace DevSecOpsDashboard.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _logger.LogInformation($"Registration attempt for username: {request.Username}");
            var result = await _authService.RegisterAsync(request);

            if (!result.Success)
            {
                _logger.LogWarning($"Registration failed for {request.Username}: {result.Message}");
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _logger.LogInformation($"Login attempt for username: {request.Username}");
            var result = await _authService.LoginAsync(request);

            if (!result.Success)
            {
                _logger.LogWarning($"Login failed for {request.Username}");
                return Unauthorized(result);
            }

            return Ok(result);
        }
    }
}