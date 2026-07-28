using InstaPay.Models;
using Microsoft.EntityFrameworkCore.Storage;

namespace instapay.Services.Interfaces
{
    public interface ITransferRepository
    {
        Task<IDbContextTransaction> BeginTransactionAsync();
        Task<BankAccount?> GetAccountForUpdateAsync(string walletNumber);
        Task AddTransactionAsync(Transaction transaction);
        Task SaveChangesAsync();
    }
}