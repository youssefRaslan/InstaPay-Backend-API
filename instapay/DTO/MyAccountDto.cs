namespace instapay.DTO
{
    public class MyAccountDto
    {
        public string FullName { get; set; } = null!;
        public string WalletNumber { get; set; } = null!;
        public decimal Balance { get; set; }
        public string Status { get; set; } = null!;
        public LastTransactionDto? LastTransaction { get; set; }
    }

    public class LastTransactionDto
    {
        public string Reference { get; set; } = null!;
        public decimal Amount { get; set; }
        public string Direction { get; set; } = null!; // "Sent" أو "Received"
        public string Status { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}