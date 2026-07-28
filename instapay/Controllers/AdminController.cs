using instapay.DTO;
using instapay.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace instapay.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }
        [HttpPost("create-admin")]
        public async Task<IActionResult> CreateAdmin([FromBody] CreateAdminDto dto)
        {
            var result = await _adminService.CreateAdminAsync(dto);

            if (!result.Succeeded)
                return BadRequest(new { error = result.ErrorMessage });

            return Ok(new { message = "Admin created successfully." });
        }

        [HttpGet("search-by-name")]
        public async Task<IActionResult> SearchByName([FromQuery] string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return BadRequest(new { error = "Full name is required." });

            var results = await _adminService.SearchByFullNameAsync(fullName);
            return Ok(results);
        }

        [HttpGet("search-by-email")]
        public async Task<IActionResult> SearchByEmail([FromQuery] string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return BadRequest(new { error = "Email is required." });

            var result = await _adminService.GetByEmailAsync(email);

            if (result == null)
                return NotFound(new { error = "No account found with this email." });

            return Ok(result);
        }

        [HttpGet("search-by-wallet")]
        public async Task<IActionResult> SearchByWallet([FromQuery] string walletNumber)
        {
            if (string.IsNullOrWhiteSpace(walletNumber))
                return BadRequest(new { error = "Wallet number is required." });

            var result = await _adminService.GetByWalletNumberAsync(walletNumber);

            if (result == null)
                return NotFound(new { error = "No account found with this wallet number." });

            return Ok(result);
        }

        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
        {
            var stats = await _adminService.GetStatsAsync();
            return Ok(stats);
        }

        [HttpGet("transactions-by-wallet")]
        public async Task<IActionResult> GetTransactionsByWallet([FromQuery] string walletNumber)
        {
            if (string.IsNullOrWhiteSpace(walletNumber))
                return BadRequest(new { error = "Wallet number is required." });

            var transactions = await _adminService.GetTransactionsByWalletAsync(walletNumber);
            return Ok(transactions);
        }

        [HttpPost("suspend")]
        public async Task<IActionResult> SuspendAccount([FromBody] SuspendAccountDto dto)
        {
            var result = await _adminService.SuspendAccountAsync(dto.WalletNumber);

            if (!result.Succeeded)
                return BadRequest(new { error = result.ErrorMessage });

            return Ok(new { message = "Wallet suspended successfully." });
        }

        [HttpPost("activate")]
        public async Task<IActionResult> ActivateAccount([FromBody] SuspendAccountDto dto)
        {
            var result = await _adminService.ActivateAccountAsync(dto.WalletNumber);

            if (!result.Succeeded)
                return BadRequest(new { error = result.ErrorMessage });

            return Ok(new { message = "Wallet activated successfully." });
        }
        [HttpPost("deposit")]
        public async Task<IActionResult> Deposit([FromBody] DepositDto dto)
        {
            var result = await _adminService.DepositAsync(dto);

            if (!result.Succeeded)
                return BadRequest(new { error = result.ErrorMessage });

            return Ok(new { message = "Deposit completed successfully." });
        }
    }
}