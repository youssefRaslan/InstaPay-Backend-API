using instapay.model;
using instapay.Services.Interfaces;
using InstaPay.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace instapay.Services.Implementations
{
    public class TransferRepository : ITransferRepository
    {
        private readonly FirstContext _context;

        public TransferRepository(FirstContext context)
        {
            _context = context;
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return await _context.Database.BeginTransactionAsync();
        }

        // UPDLOCK بتمنع أي عملية تانية توصل لنفس الصف لحد ما الـ transaction دي تخلص
        public async Task<BankAccount?> GetAccountForUpdateAsync(string walletNumber)
        {
            return await _context.BankAccounts
                .FromSqlInterpolated($"SELECT * FROM BankAccounts WITH (UPDLOCK, ROWLOCK) WHERE WalletNumber = {walletNumber}")
                .FirstOrDefaultAsync();
        }

        public async Task AddTransactionAsync(Transaction transaction)
        {
            await _context.Transactions.AddAsync(transaction);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}