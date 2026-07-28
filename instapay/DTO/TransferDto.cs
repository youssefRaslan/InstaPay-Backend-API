namespace instapay.DTO
{
    public class TransferDto
    {
      
        public string ToWalletNumber { get; set; } = null!;
        public decimal Amount { get; set; }
    }
}