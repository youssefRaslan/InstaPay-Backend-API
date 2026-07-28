using instapay.model;
using instapay.Services.Interfaces;
using InstaPay.Models;
using Microsoft.EntityFrameworkCore;

namespace instapay.Services.Implementations
{
    public class ProfileRepository : IProfileRepository
    {
        private readonly FirstContext _context;

        public ProfileRepository(FirstContext context)
        {
            _context = context;
        }

        public async Task<BankAccount?> GetAccountWithLastTransactionAsync(string appUserId)
        {
            return await _context.BankAccounts
                .Include(b => b.AppUser)
                .Include(b => b.SentTransactions)
                .Include(b => b.ReceivedTransactions)
                .FirstOrDefaultAsync(b => b.AppUserId == appUserId);
        }
    }
}