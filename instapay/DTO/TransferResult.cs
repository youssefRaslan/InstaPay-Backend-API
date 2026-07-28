namespace instapay.Services.Implementations
{
    public class TransferResult
    {
        public bool Succeeded { get; private set; }
        public string? ErrorMessage { get; private set; }
        public string? Reference { get; private set; }

        public static TransferResult Success(string reference) =>
            new() { Succeeded = true, Reference = reference };

        public static TransferResult Fail(string errorMessage) =>
            new() { Succeeded = false, ErrorMessage = errorMessage };
    }
}