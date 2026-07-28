using instapay.model;
using instapay.Services.Interfaces;
using InstaPay.Models;
using Microsoft.EntityFrameworkCore;

namespace instapay.Services.Implementations
{
    public class AdminRepository : IAdminRepository
    {
        private readonly FirstContext _context;

        public AdminRepository(FirstContext context)
        {
            _context = context;
        }

        public async Task<List<BankAccount>> SearchByFullNameAsync(string fullName)
        {
            return await _context.BankAccounts
                .Include(b => b.AppUser)
                .Where(b => b.AppUser.FullName.Contains(fullName))
                .ToListAsync();
        }

        public async Task<BankAccount?> GetByEmailAsync(string email)
        {
            return await _context.BankAccounts
                .Include(b => b.AppUser)
                .FirstOrDefaultAsync(b => b.AppUser.Email == email);
        }

        public async Task<BankAccount?> GetByWalletNumberAsync(string walletNumber)
        {
            return await _context.BankAccounts
                .Include(b => b.AppUser)
                    .ThenInclude(a => a.Customer)
                .FirstOrDefaultAsync(b => b.WalletNumber == walletNumber);
        }

        public async Task<int> GetTotalWalletsCountAsync()
        {
            return await _context.BankAccounts.CountAsync();
        }

        public async Task<int> GetTotalTransactionsCountAsync()
        {
            return await _context.Transactions.CountAsync();
        }

        public async Task<List<Transaction>> GetTransactionsByWalletAsync(string walletNumber)
        {
            var account = await _context.BankAccounts
                .FirstOrDefaultAsync(b => b.WalletNumber == walletNumber);

            if (account == null)
                return new List<Transaction>();

            return await _context.Transactions
                .Include(t => t.FromWallet)
                .Include(t => t.ToWallet)
                .Where(t => t.FromWalletId == account.Id || t.ToWalletId == account.Id)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }
        public async Task<BankAccount?> GetTrackedByWalletNumberAsync(string walletNumber)
        {
            return await _context.BankAccounts
                .FirstOrDefaultAsync(b => b.WalletNumber == walletNumber);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}