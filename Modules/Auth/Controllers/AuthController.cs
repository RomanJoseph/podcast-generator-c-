using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PodcastSaaS.Api.Modules.Auth.Dtos;
using PodcastSaaS.Api.Modules.Auth.Services;

namespace PodcastSaaS.Api.Modules.Auth.Controllers
{
    [ApiController]
    [Route("auth")]
    public class AuthController : ControllerBase
    {
        private readonly RegisterUserService _register;
        private readonly AuthenticateUserService _auth;
        private readonly ValidateTokenService _validate;

        public AuthController(RegisterUserService register, AuthenticateUserService auth, ValidateTokenService validate)
        {
            _register = register;
            _auth = auth;
            _validate = validate;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto data)
        {
            var (user, token) = await _auth.Execute(data, HttpContext.RequestAborted);
            return Ok(new { user, token });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto data)
        {
            var u = await _register.Execute(data, HttpContext.RequestAborted);
            var safe = new { u.Id, u.Login, u.Name, u.Role };
            return Created($"/users/{u.Id}", safe);
        }

        [HttpGet("validate-token")]
        [Authorize]
        public async Task<IActionResult> ValidateToken()
        {
            var bearer = Request.Headers["Authorization"].ToString();
            var token = string.IsNullOrWhiteSpace(bearer) ? "" : bearer.Split(' ').Last();
            var resp = await _validate.Execute(token, HttpContext.RequestAborted);
            return Ok(resp);
        }
    }
}
