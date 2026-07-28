using instapay.DTO;
using instapay.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace instapay.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TransferController : ControllerBase
    {
        private readonly ITransferService _transferService;

        public TransferController(ITransferService transferService)
        {
            _transferService = transferService;
        }

        [HttpPost]
        public async Task<IActionResult> Transfer([FromBody] TransferDto dto)
        {
            var fromWalletNumber = User.FindFirst("WalletNumber")?.Value;

            if (string.IsNullOrEmpty(fromWalletNumber))
                return Unauthorized(new { error = "Wallet number not found in token." });

            var result = await _transferService.TransferAsync(fromWalletNumber, dto);

            if (!result.Succeeded)
                return BadRequest(new { error = result.ErrorMessage });

            return Ok(new
            {
                message = "Transfer completed successfully.",
                reference = result.Reference
            });
        }
    }
}