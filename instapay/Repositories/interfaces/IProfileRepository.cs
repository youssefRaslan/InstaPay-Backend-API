using InstaPay.Models;

namespace instapay.Services.Interfaces
{
    public interface IProfileRepository
    {
        Task<BankAccount?> GetAccountWithLastTransactionAsync(string appUserId);
    }
}