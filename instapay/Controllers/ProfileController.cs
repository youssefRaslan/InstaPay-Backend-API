using instapay.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace instapay.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly IProfileService _profileService;

        public ProfileController(IProfileService profileService)
        {
            _profileService = profileService;
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetMyAccount()
        {
            var appUserId = User.FindFirst("AppUserId")?.Value;

            if (string.IsNullOrEmpty(appUserId))
                return Unauthorized(new { error = "User ID not found in token." });

            var account = await _profileService.GetMyAccountAsync(appUserId);

            if (account == null)
                return NotFound(new { error = "Account not found." });

            return Ok(account);
        }
    }
}