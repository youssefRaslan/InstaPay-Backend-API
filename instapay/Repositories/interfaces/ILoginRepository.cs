using InstaPay.Models;

namespace instapay.Repositories.interfaces
{
    public interface ILoginRepository
    {
        Task<BankAccount?> GetAccountWithUserByWalletNumberAsync(string walletNumber);


    }
}
