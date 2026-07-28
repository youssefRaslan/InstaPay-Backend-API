using instapay.model;

namespace instapay.Services.Interfaces
{
    public interface ITokenService
    {
        Task<string> GenerateTokenAsync(AppUser appUser, string walletNumber);
    }
}