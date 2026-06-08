using Microsoft.AspNetCore.Mvc;
using TechWavePortal.Api.Dtos;
using TechWavePortal.Api.Services;

namespace TechWavePortal.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly JwtTokenService _jwtTokenService;

        public AuthController(JwtTokenService jwtTokenService)
        {
            _jwtTokenService = jwtTokenService;
        }

        [HttpPost("login")]
        public ActionResult<LoginResponseDto> Login(LoginRequestDto request)
        {
            if (request.Username != "admin" || request.Password != "Password123!")
            {
                return Unauthorized("Invalid username or password.");
            }

            var (token, expiresAt) = _jwtTokenService.GenerateToken(request.Username);

            return Ok(new LoginResponseDto
            {
                Token = token,
                ExpiresAt = expiresAt
            });
        }
    }
}