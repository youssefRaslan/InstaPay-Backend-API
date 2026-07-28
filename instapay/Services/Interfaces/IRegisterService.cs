using instapay.DTO;

namespace instapay.Services.Interfaces
{
    public interface IRegisterService
    {
        Task<RegisterResult> RegisterAsync(RegisterDto dto);
    }
}
