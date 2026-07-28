namespace instapay.DTO
{
    public class RegisterResult
    {
        public bool Succeeded { get; private set; }
        public string? ErrorMessage { get; private set; }
        public string? AppUserId { get; private set; }
        public string? WalletNumber { get; private set; }

        public static RegisterResult Success(string appUserId, string walletNumber) =>
            new() { Succeeded = true, AppUserId = appUserId, WalletNumber = walletNumber };

        public static RegisterResult Fail(string errorMessage) =>
            new() { Succeeded = false, ErrorMessage = errorMessage };
    }
}
