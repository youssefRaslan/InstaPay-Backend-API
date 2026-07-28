using instapay.DTO;
using instapay.model;
using instapay.Services.Interfaces;
using InstaPay.Models;
using Microsoft.AspNetCore.Identity;

namespace instapay.Services.Implementations
{
    public class AdminService : IAdminService
    {
        private readonly IAdminRepository _repository;
        private readonly ILogger<AdminService> _logger;          // 👈 ضيف السطر ده
        private readonly UserManager<AppUser> _userManager;       // 👈 وده

        public AdminService(
            IAdminRepository repository,
            ILogger<AdminService> logger,
            UserManager<AppUser> userManager)
        {
            _repository = repository;
            _logger = logger;
            _userManager = userManager;
        }

        public async Task<List<AdminAccountSummaryDto>> SearchByFullNameAsync(string fullName)
        {
            var accounts = await _repository.SearchByFullNameAsync(fullName);

            return accounts.Select(a => new AdminAccountSummaryDto
            {
                FullName = a.AppUser.FullName,
                Email = a.AppUser.Email!,
                WalletNumber = a.WalletNumber
            }).ToList();
        }

        public async Task<AdminAccountDetailsDto?> GetByEmailAsync(string email)
        {
            var account = await _repository.GetByEmailAsync(email);
            return account == null ? null : MapToDetails(account);
        }

        public async Task<AdminAccountDetailsDto?> GetByWalletNumberAsync(string walletNumber)
        {
            var account = await _repository.GetByWalletNumberAsync(walletNumber);
            return account == null ? null : MapToDetails(account);
        }

        public async Task<AdminStatsDto> GetStatsAsync()
        {
            return new AdminStatsDto
            {
                TotalWallets = await _repository.GetTotalWalletsCountAsync(),
                TotalTransactions = await _repository.GetTotalTransactionsCountAsync()
            };
        }

        public async Task<List<AdminTransactionDto>> GetTransactionsByWalletAsync(string walletNumber)
        {
            var transactions = await _repository.GetTransactionsByWalletAsync(walletNumber);

            return transactions.Select(t => new AdminTransactionDto
            {
                Reference = t.Reference,
                FromWallet = t.FromWallet.WalletNumber,
                ToWallet = t.ToWallet.WalletNumber,
                Amount = t.Amount,
                Status = t.Status.ToString(),
                CreatedAt = t.CreatedAt
            }).ToList();
        }

        public async Task<AdminActionResult> SuspendAccountAsync(string walletNumber)
        {
            var account = await _repository.GetTrackedByWalletNumberAsync(walletNumber);

            if (account == null)
                return AdminActionResult.Fail("Wallet not found.");

            try
            {
                account.Suspend();
                await _repository.SaveChangesAsync();

                _logger.LogInformation("Wallet {Wallet} suspended by admin.", walletNumber);
                return AdminActionResult.Success();
            }
            catch (InvalidOperationException ex)
            {
                return AdminActionResult.Fail(ex.Message);
            }
        }

        public async Task<AdminActionResult> ActivateAccountAsync(string walletNumber)
        {
            var account = await _repository.GetTrackedByWalletNumberAsync(walletNumber);

            if (account == null)
                return AdminActionResult.Fail("Wallet not found.");

            try
            {
                account.Activate();
                await _repository.SaveChangesAsync();

                _logger.LogInformation("Wallet {Wallet} activated by admin.", walletNumber);
                return AdminActionResult.Success();
            }
            catch (InvalidOperationException ex)
            {
                return AdminActionResult.Fail(ex.Message);
            }
        }
        public async Task<AdminActionResult> DepositAsync(DepositDto dto)
        {
            var account = await _repository.GetTrackedByWalletNumberAsync(dto.WalletNumber);

            if (account == null)
                return AdminActionResult.Fail("Wallet not found.");

            try
            {
                account.Deposit(dto.Amount);
                await _repository.SaveChangesAsync();

                _logger.LogInformation("Admin deposited {Amount} into wallet {Wallet}.", dto.Amount, dto.WalletNumber);
                return AdminActionResult.Success();
            }
            catch (ArgumentException ex)
            {
                // زي "Amount must be greater than zero"
                return AdminActionResult.Fail(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                // زي "Wallet is not active"
                return AdminActionResult.Fail(ex.Message);
            }
        }

        public async Task<AdminActionResult> CreateAdminAsync(CreateAdminDto dto)
        {
            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUser != null)
                return AdminActionResult.Fail("Email is already registered.");

            var newAdmin = new AppUser
            {
                Email = dto.Email,
                UserName = dto.Email,
                EmailConfirmed = true
            };
            newAdmin.SetFullName(dto.FullName);

            var result = await _userManager.CreateAsync(newAdmin, dto.Password);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return AdminActionResult.Fail(errors);
            }

            await _userManager.AddToRoleAsync(newAdmin, "Admin");

            _logger.LogInformation("New admin created: {Email}", dto.Email);
            return AdminActionResult.Success();
        }
    

        private static AdminAccountDetailsDto MapToDetails(BankAccount account)
        {
            return new AdminAccountDetailsDto
            {
                FullName = account.AppUser.FullName,
                Email = account.AppUser.Email!,
                PhoneNumber = account.AppUser.PhoneNumber!,
                WalletNumber = account.WalletNumber,
                Balance = account.Balance,
                Status = account.Status.ToString(),
                DateOfBirth = account.AppUser.Customer?.DateOfBirth,
                NationalId = account.AppUser.Customer?.NationalId
            };
        }
    }
}