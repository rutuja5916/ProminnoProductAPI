using Microsoft.AspNetCore.Mvc;
using ProminnoProductAPI.Business.DTOs.Auth;
using ProminnoProductAPI.Business.Interfaces;

namespace ProminnoProductAPI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("admin-login")]
        public async Task<IActionResult> AdminLogin(
            [FromBody] LoginRequestDto request)
        {
            var response = await _authService.AdminLoginAsync(request);

            return Ok(response);
        }

        [HttpPost("seller-login")]
        public async Task<IActionResult> SellerLogin(
            [FromBody] LoginRequestDto request)
        {
            var response = await _authService.SellerLoginAsync(request);

            return Ok(response);
        }
    }
}