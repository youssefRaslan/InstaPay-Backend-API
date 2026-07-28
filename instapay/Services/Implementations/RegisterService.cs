using Azure;
using instapay.DTO;
using instapay.model;
using instapay.Services.Interfaces;
using InstaPay.Models;
using Microsoft.AspNetCore.Identity;

namespace instapay.Services.Implementations
{
    public class RegisterService : IRegisterService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RegisterRepository _repository;

        public RegisterService(
            UserManager<AppUser> userManager,
            RegisterRepository repository)
        {
            _userManager = userManager;
            _repository = repository;
        }

        public async Task<RegisterResult> RegisterAsync(RegisterDto dto)
        {
            if (await _repository.NationalIdExistsAsync(dto.NationalId))
                return RegisterResult.Fail("National ID is already registered.");
            var age = DateTime.Today.Year - dto.DateOfBirth.Year;

            if (dto.DateOfBirth.Date > DateTime.Today.AddYears(-age))
                age--;

            if (age < 18)
            {
                return RegisterResult.Fail("Customer must be at least 18 years old.");
            }

            using var transaction = await _repository.BeginTransactionAsync();

            try
            {
                var appUser = new AppUser
                {
                    Email = dto.Email,
                    UserName = dto.Email
                };

                appUser.SetFullName(dto.FullName);
                appUser.SetPhoneNumber(dto.PhoneNumber);

                var createResult = await _userManager.CreateAsync(appUser, dto.Password);

                if (!createResult.Succeeded)
                {
                    await transaction.RollbackAsync();
                    var errors = string.Join(", ", createResult.Errors.Select(e => e.Description));
                    return RegisterResult.Fail(errors);
                }
                var roleResult = await _userManager.AddToRoleAsync(appUser, "Customer");

                if (!roleResult.Succeeded)
                {
                    await transaction.RollbackAsync();
                    var errors = string.Join(", ", roleResult.Errors.Select(e => e.Description));
                    return RegisterResult.Fail(errors);
                }
                var customer = new Customer(
                    appUser,
                    dto.DateOfBirth,
                    dto.NationalId,
                    dto.Address);

                await _repository.AddCustomerAsync(customer);

                var walletNumber = await GenerateUniqueWalletNumberAsync();

                var bankAccount = new BankAccount(walletNumber, appUser.Id);

                await _repository.AddBankAccountAsync(bankAccount);

                await _repository.SaveChangesAsync();

                await transaction.CommitAsync();

                return RegisterResult.Success(appUser.Id, walletNumber);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                var realMessage = ex.InnerException?.Message ?? ex.Message;

                return RegisterResult.Fail(realMessage);
            }
        }

        private async Task<string> GenerateUniqueWalletNumberAsync()
        {
            const int maxAttempts = 5;

            for (int i = 0; i < maxAttempts; i++)
            {
                var walletNumber = GenerateWalletNumber();

                if (!await _repository.WalletExistsAsync(walletNumber))
                    return walletNumber;
            }

            throw new InvalidOperationException("Failed to generate a unique wallet number.");
        }

        private string GenerateWalletNumber()
        {
            var random = new Random();

            return string.Concat(
                Enumerable.Range(0, 16)
                .Select(_ => random.Next(0, 10)));
        }
    }
}