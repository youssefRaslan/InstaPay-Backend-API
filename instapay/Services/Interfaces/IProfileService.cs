using instapay.DTO;

namespace instapay.Services.Interfaces
{
    public interface IProfileService
    {
        Task<MyAccountDto?> GetMyAccountAsync(string appUserId);
    }
}