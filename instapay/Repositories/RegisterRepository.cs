using instapay.model;
using InstaPay.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace instapay.Services.Implementations
{
    public class RegisterRepository 
    {
        private readonly FirstContext _context;

        public RegisterRepository(FirstContext context)
        {
            _context = context;
        }

        public async Task<bool> NationalIdExistsAsync(string nationalId)
        {
            return await _context.Customers
                .AnyAsync(c => c.NationalId == nationalId);
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return await _context.Database.BeginTransactionAsync();
        }

        public async Task AddCustomerAsync(Customer customer)
        {
            await _context.Customers.AddAsync(customer);
        }

        public async Task AddBankAccountAsync(BankAccount bankAccount)
        {
            await _context.BankAccounts.AddAsync(bankAccount);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<bool> WalletExistsAsync(string walletNumber)
        {
            return await _context.BankAccounts
                .AnyAsync(x => x.WalletNumber == walletNumber);
        }
    }
}