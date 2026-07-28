namespace instapay.DTO
{
    public class LoginResult
    {
        public bool Succeeded { get; private set; }
        public string? ErrorMessage { get; private set; }
        public string? Token { get; private set; }

        public static LoginResult Success(string token) =>
            new() { Succeeded = true, Token = token };

        public static LoginResult Fail(string errorMessage) =>
            new() { Succeeded = false, ErrorMessage = errorMessage };
    }
}
