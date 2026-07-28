using instapay.DTO;
using InstaPay.Models;

namespace instapay.Services.Interfaces
{
    public interface IAdminRepository
    {
        Task<List<BankAccount>> SearchByFullNameAsync(string fullName);
        Task<BankAccount?> GetByEmailAsync(string email);
        Task<BankAccount?> GetByWalletNumberAsync(string walletNumber);
        Task<int> GetTotalWalletsCountAsync();
        Task<int> GetTotalTransactionsCountAsync();
        Task<List<Transaction>> GetTransactionsByWalletAsync(string walletNumber);
        Task<BankAccount?> GetTrackedByWalletNumberAsync(string walletNumber);
        Task SaveChangesAsync();
    
    }
}