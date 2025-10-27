using Microsoft.AspNetCore.Mvc;
using CreditDataHub.Application.Interfaces;
using CreditDataHub.Shared.DTOs.Auth;

namespace CreditDataHub.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;
        public AuthController(IAuthService auth) => _auth = auth;

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto dto)
        {
            var created = await _auth.RegisterAsync(dto);
            if (!created.Success)
                return BadRequest(new { error = created.Error });

            return Ok(created.Response);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
        {
            var login = await _auth.LoginAsync(dto);
            if (!login.Success)
                return Unauthorized(new { error = login.Error });

            return Ok(login.Response);
        }
    }
}
