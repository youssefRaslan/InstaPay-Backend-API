using instapay.DTO;

namespace instapay.Services.Interfaces
{
    public interface ILoginService
    {
        Task<LoginResult> LoginAsync(LoginDto dto);
        Task<LoginResult> AdminLoginAsync(AdminLoginDto dto);

    }
}
