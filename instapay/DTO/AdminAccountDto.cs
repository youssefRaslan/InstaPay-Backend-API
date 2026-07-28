namespace instapay.DTO
{
    public class AdminAccountSummaryDto
    {
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string WalletNumber { get; set; } = null!;
    }

    public class AdminAccountDetailsDto
    {
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string WalletNumber { get; set; } = null!;
        public decimal Balance { get; set; }
        public string Status { get; set; } = null!;
        public bool IsActive => Status == "Active";
        public DateTime? DateOfBirth { get; set; }
        public string? NationalId { get; set; }
    }

    public class AdminTransactionDto
    {
        public string Reference { get; set; } = null!;
        public string FromWallet { get; set; } = null!;
        public string ToWallet { get; set; } = null!;
        public decimal Amount { get; set; }
        public string Status { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }

    public class AdminStatsDto
    {
        public int TotalWallets { get; set; }
        public int TotalTransactions { get; set; }
    }
 
    
        public class SuspendAccountDto
        {
            public string WalletNumber { get; set; } = null!;
            public string? Reason { get; set; }
        }
   
        public class AdminActionResult
        {
            public bool Succeeded { get; private set; }
            public string? ErrorMessage { get; private set; }

            public static AdminActionResult Success() =>
                new() { Succeeded = true };

            public static AdminActionResult Fail(string errorMessage) =>
                new() { Succeeded = false, ErrorMessage = errorMessage };
        }
   
        public class CreateAdminDto
        {
            public string Email { get; set; } = null!;
            public string Password { get; set; } = null!;
            public string FullName { get; set; } = null!;
        }
    public class DepositDto
    {
        public string WalletNumber { get; set; } = null!;
        public decimal Amount { get; set; }
    }
   
        public class AdminLoginDto
        {
            public string Email { get; set; } = null!;
            public string Password { get; set; } = null!;
        }
    

}
