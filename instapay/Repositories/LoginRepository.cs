using instapay.model;
using instapay.Repositories.interfaces;
using InstaPay.Models;
using Microsoft.EntityFrameworkCore;

namespace instapay.Services.Implementations
{
    public class LoginRepository : ILoginRepository
    {
        private readonly FirstContext _context;

        public LoginRepository(FirstContext context)
        {
            _context = context;
        }

        public async Task<BankAccount?> GetAccountWithUserByWalletNumberAsync(string walletNumber)
        {
            return await _context.BankAccounts
                .Include(b => b.AppUser)
                .FirstOrDefaultAsync(b => b.WalletNumber == walletNumber);
        }

    }
}