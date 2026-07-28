using instapay.DTO;
using instapay.model.@enum;
using instapay.Services.Interfaces;
using InstaPay.Models;

namespace instapay.Services.Implementations
{
    public class TransferService : ITransferService
    {
        private readonly ITransferRepository _repository;
        private readonly ILogger<TransferService> _logger;

        public TransferService(ITransferRepository repository, ILogger<TransferService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<TransferResult> TransferAsync(string fromWalletNumber, TransferDto dto)
        {
            if (fromWalletNumber == dto.ToWalletNumber)
                return TransferResult.Fail("Cannot transfer to the same wallet.");

            if (dto.Amount <= 0)
                return TransferResult.Fail("Amount must be greater than zero.");

            using var dbTransaction = await _repository.BeginTransactionAsync();

            try
            {
                // بنجيب الحسابات بترتيب ثابت (مثلاً حسب رقم المحفظة أبجديًا)
                // عشان نمنع Deadlock لو اتنين بيحولوا لبعض في نفس اللحظة بترتيب معكوس
                var (firstWallet, secondWallet) = string.CompareOrdinal(fromWalletNumber, dto.ToWalletNumber) < 0
                    ? (fromWalletNumber, dto.ToWalletNumber)
                    : (dto.ToWalletNumber, fromWalletNumber);

                var firstAccount = await _repository.GetAccountForUpdateAsync(firstWallet);
                var secondAccount = await _repository.GetAccountForUpdateAsync(secondWallet);

                var fromAccount = firstAccount?.WalletNumber == fromWalletNumber ? firstAccount : secondAccount;
                var toAccount = firstAccount?.WalletNumber == dto.ToWalletNumber ? firstAccount : secondAccount;

                if (fromAccount == null)
                    return TransferResult.Fail("Sender wallet not found.");

                if (toAccount == null)
                    return TransferResult.Fail("Recipient wallet not found.");

                if (fromAccount.Status != WalletStatus.Active)
                    return TransferResult.Fail("Sender wallet is not active.");

                if (toAccount.Status != WalletStatus.Active)
                    return TransferResult.Fail("Recipient wallet is not active.");

                var transaction = new Transaction(fromAccount.Id, toAccount.Id, dto.Amount, fee: 0);

                fromAccount.Withdraw(dto.Amount);
                toAccount.Deposit(dto.Amount);

                transaction.MarkCompleted();
                await _repository.AddTransactionAsync(transaction);

                await _repository.SaveChangesAsync();
                await dbTransaction.CommitAsync();

                return TransferResult.Success(transaction.Reference);
            }
            catch (InvalidOperationException ex)
            {
                // زي "Insufficient balance" أو "Wallet is not active" الجايين من BankAccount.Withdraw
                await dbTransaction.RollbackAsync();
                return TransferResult.Fail(ex.Message);
            }
            catch (Exception ex)
            {
                await dbTransaction.RollbackAsync();
                _logger.LogError(ex, "Transfer failed from {From} to {To}", fromWalletNumber, dto.ToWalletNumber);

                // يجلب الرسالة من الـ InnerException إذا كانت موجودة، أو من ex مباشرة
                var realErrorMessage = ex.InnerException?.Message ?? ex.Message;

                return TransferResult.Fail($"Transfer failed: {realErrorMessage}");
            }
        }
    }
}