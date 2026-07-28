using instapay.DTO;

namespace instapay.Services.Interfaces
{
    public interface IAdminService
    {
        Task<List<AdminAccountSummaryDto>> SearchByFullNameAsync(string fullName);
        Task<AdminAccountDetailsDto?> GetByEmailAsync(string email);
        Task<AdminAccountDetailsDto?> GetByWalletNumberAsync(string walletNumber);
        Task<AdminStatsDto> GetStatsAsync();
        Task<List<AdminTransactionDto>> GetTransactionsByWalletAsync(string walletNumber);
        Task<AdminActionResult> SuspendAccountAsync(string walletNumber);
        Task<AdminActionResult> ActivateAccountAsync(string walletNumber);
        Task<AdminActionResult> CreateAdminAsync(CreateAdminDto dto);
        Task<AdminActionResult> DepositAsync(DepositDto dto);
    }
}