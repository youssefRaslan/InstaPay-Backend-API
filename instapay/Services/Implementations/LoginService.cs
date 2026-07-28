using instapay.DTO;
using instapay.model;
using instapay.model.@enum;
using instapay.Repositories.interfaces;
using instapay.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace instapay.Services.Implementations
{
    public class LoginService : ILoginService
    {
        private readonly ILoginRepository _repository;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly ITokenService _tokenService;
        private readonly ILogger<LoginService> _logger;
        private readonly UserManager<AppUser> _userManager;

        public LoginService(
            ILoginRepository repository,
            SignInManager<AppUser> signInManager,
            ITokenService tokenService,
            ILogger<LoginService> logger,
            UserManager<AppUser> userManager)
        {
            _repository = repository;
            _signInManager = signInManager;
            _tokenService = tokenService;
            _logger = logger;
            _userManager = userManager;
        }

        public async Task<LoginResult> LoginAsync(LoginDto dto)
        {
            const string genericError = "Wallet number or password is incorrect.";

            var account = await _repository.GetAccountWithUserByWalletNumberAsync(dto.WalletNumber);

            // نفس الرسالة سواء الكارت مش موجود أو الباسورد غلط (أمان)
            if (account == null)
            {
                _logger.LogWarning("Login attempt with unknown wallet number.");
                return LoginResult.Fail(genericError);
            }

            if (account.Status != WalletStatus.Active)
                return LoginResult.Fail("This wallet is not active. Please contact support.");

            var result = await _signInManager.CheckPasswordSignInAsync(
                account.AppUser, dto.Password, lockoutOnFailure: true);

            if (result.IsLockedOut)
                return LoginResult.Fail("Account locked due to multiple failed attempts. Try again later.");

            if (!result.Succeeded)
            {
                _logger.LogWarning("Failed login attempt for wallet {Wallet}", dto.WalletNumber);
                return LoginResult.Fail(genericError);
            }

            var token = await _tokenService.GenerateTokenAsync(account.AppUser, account.WalletNumber);
            return LoginResult.Success(token);
        }
        public async Task<LoginResult> AdminLoginAsync(AdminLoginDto dto)
        {
            const string genericError = "Email or password is incorrect.";

            var appUser = await _userManager.FindByEmailAsync(dto.Email);

            if (appUser == null)
                return LoginResult.Fail(genericError);

            var roles = await _userManager.GetRolesAsync(appUser);
            if (!roles.Contains("Admin"))
                return LoginResult.Fail(genericError); // مش أدمن، مينفعش يستخدم الـ endpoint ده

            var result = await _signInManager.CheckPasswordSignInAsync(appUser, dto.Password, lockoutOnFailure: true);

            if (result.IsLockedOut)
                return LoginResult.Fail("Account locked. Try again later.");

            if (!result.Succeeded)
                return LoginResult.Fail(genericError);

            // الأدمن مالوش WalletNumber، فهنبعت string فاضي
            var token = await _tokenService.GenerateTokenAsync(appUser, walletNumber: string.Empty);
            return LoginResult.Success(token);
        }

    }
}