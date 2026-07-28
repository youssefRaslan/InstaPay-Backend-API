using instapay.model.@enum; 

namespace InstaPay.Models
{
    public class Transaction
    {
        private const int ReferenceLength = 12;

        public Guid Id { get; private set; }

        public int FromWalletId { get; private set; }
        public BankAccount FromWallet { get; private set; } 

        public int ToWalletId { get; private set; }
        public BankAccount ToWallet { get; private set; }

        public decimal Amount { get; private set; }
        public decimal Fee { get; private set; }

        public TransactionStatus Status { get; private set; }
        public string Reference { get; private set; } = null!;
        public DateTime CreatedAt { get; private set; }

        protected Transaction() { } // EF Core

        public Transaction(int fromWalletId, int toWalletId, decimal amount, decimal fee)
        {
            SetWallets(fromWalletId, toWalletId);
            SetAmount(amount);
            SetFee(fee);

            Id = Guid.NewGuid();
            Status = TransactionStatus.Pending;
            Reference = GenerateReference();
            CreatedAt = DateTime.UtcNow;
        }

        public void MarkCompleted()
        {
            EnsurePending();
            Status = TransactionStatus.Completed;
        }

        public void MarkFailed()
        {
            EnsurePending();
            Status = TransactionStatus.Failed;
        }

        private void SetWallets(int fromWalletId, int toWalletId)
        {
            if (fromWalletId == 0)
                throw new ArgumentException("FromWalletId is required.");

            if (toWalletId == 0)
                throw new ArgumentException("ToWalletId is required.");

            if (fromWalletId == toWalletId)
                throw new ArgumentException("Cannot transfer to the same wallet.");

            FromWalletId = fromWalletId;
            ToWalletId = toWalletId;
        }

        private void SetAmount(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Amount must be greater than zero.");

            Amount = amount;
        }

        private void SetFee(decimal fee)
        {
            if (fee < 0)
                throw new ArgumentException("Fee cannot be negative.");

            Fee = fee;
        }

        private void EnsurePending()
        {
            if (Status != TransactionStatus.Pending)
                throw new InvalidOperationException($"Cannot change status of a {Status} transaction.");
        }

        private static string GenerateReference()
        {
            return Guid.NewGuid().ToString("N")[..ReferenceLength].ToUpper();
        }
    }
}