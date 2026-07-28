using instapay.DTO;
using instapay.Services.Interfaces;

namespace instapay.Services.Implementations
{
    public class ProfileService : IProfileService
    {
        private readonly IProfileRepository _repository;

        public ProfileService(IProfileRepository repository)
        {
            _repository = repository;
        }

        public async Task<MyAccountDto?> GetMyAccountAsync(string appUserId)
        {
            var account = await _repository.GetAccountWithLastTransactionAsync(appUserId);

            if (account == null)
                return null;

            var lastTransaction = account.SentTransactions
                .Concat(account.ReceivedTransactions)
                .OrderByDescending(t => t.CreatedAt)
                .FirstOrDefault();

            LastTransactionDto? lastTransactionDto = null;

            if (lastTransaction != null)
            {
                lastTransactionDto = new LastTransactionDto
                {
                    Reference = lastTransaction.Reference,
                    Amount = lastTransaction.Amount,
                    Direction = lastTransaction.FromWalletId == account.Id ? "Sent" : "Received",
                    Status = lastTransaction.Status.ToString(),
                    CreatedAt = lastTransaction.CreatedAt
                };
            }

            return new MyAccountDto
            {
                FullName = account.AppUser.FullName,
                WalletNumber = account.WalletNumber,
                Balance = account.Balance,
                Status = account.Status.ToString(),
                LastTransaction = lastTransactionDto
            };
        }
    }
}