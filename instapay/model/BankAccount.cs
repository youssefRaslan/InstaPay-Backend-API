using instapay.model;
using instapay.model.@enum;
using System.Text.RegularExpressions;

namespace InstaPay.Models
{
    public class BankAccount
    {
        public int Id { get; private set; }
        public string WalletNumber { get; private set; }
        public decimal Balance { get; private set; }
        public WalletStatus Status { get; private set; }
        public string AppUserId { get; private set; }
        public AppUser AppUser { get; private set; }

        public ICollection<Transaction> SentTransactions { get; private set; } = new List<Transaction>();
        public ICollection<Transaction> ReceivedTransactions { get; private set; } = new List<Transaction>();

        protected BankAccount()
        {
        }

        public BankAccount(string walletNumber, string appUserId)
        {
            SetWalletNumber(walletNumber);
            SetAppUser(appUserId);

            Balance = 0;
            Status = WalletStatus.Active;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Amount must be greater than zero.");

            EnsureWalletIsActive();
            Balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Amount must be greater than zero.");

            EnsureWalletIsActive();

            if (Balance < amount)
                throw new InvalidOperationException("Insufficient balance.");

            Balance -= amount;
        }

        public void Suspend()          // 👈 تأكد من وجودها
        {
            EnsureWalletNotClosed();
            Status = WalletStatus.Suspended;
        }

        public void Activate()         // 👈 وتأكد من وجودها كمان
        {
            EnsureWalletNotClosed();
            Status = WalletStatus.Active;
        }

        public void Close()
        {
            if (Balance > 0)
                throw new InvalidOperationException("Wallet balance must be zero before closing.");

            Status = WalletStatus.Closed;
        }

        private void SetWalletNumber(string walletNumber)
        {
            if (string.IsNullOrWhiteSpace(walletNumber))
                throw new ArgumentException("Wallet number is required.");

            if (!Regex.IsMatch(walletNumber, @"^\d{16}$"))
                throw new ArgumentException("Wallet number must be exactly 16 digits.");

            WalletNumber = walletNumber;
        }

        private void SetAppUser(string appUserId)
        {
            if (string.IsNullOrWhiteSpace(appUserId))
                throw new ArgumentException("AppUserId is required.");

            AppUserId = appUserId;
        }

        private void EnsureWalletIsActive()
        {
            if (Status != WalletStatus.Active)
                throw new InvalidOperationException("Wallet is not active.");
        }

        private void EnsureWalletNotClosed()
        {
            if (Status == WalletStatus.Closed)
                throw new InvalidOperationException("Closed wallet cannot be modified.");
        }
    }
}
