using instapay.DTO;
using instapay.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace instapay.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IRegisterService _registerService;
        private readonly ILoginService _loginService;

        public AuthController(IRegisterService registerService, ILoginService loginService)
        {
            _registerService = registerService;
            _loginService = loginService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var result = await _registerService.RegisterAsync(dto);

            if (!result.Succeeded)
                return BadRequest(new { error = result.ErrorMessage });

            return Ok(new
            {
                message = "Account created successfully.",
                appUserId = result.AppUserId,
                walletNumber = result.WalletNumber
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var result = await _loginService.LoginAsync(dto);

            if (!result.Succeeded)
                return Unauthorized(new { error = result.ErrorMessage });

            return Ok(new { token = result.Token });
        }
        [HttpPost("admin-login")]
        public async Task<IActionResult> AdminLogin([FromBody] AdminLoginDto dto)
        {
            var result = await _loginService.AdminLoginAsync(dto);

            if (!result.Succeeded)
                return Unauthorized(new { error = result.ErrorMessage });

            return Ok(new { token = result.Token });
        }

    }
}