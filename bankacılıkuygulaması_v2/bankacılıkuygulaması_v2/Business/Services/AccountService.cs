using bankacılıkuygulaması_v2.Data.Repository;
using bankacılıkuygulaması_v2.Models;

namespace bankacılıkuygulaması_v2.Business.Services
{
    /// <summary>
    /// Hesap servisi implementasyonu
    /// </summary>
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _accountRepository;

        public AccountService(IAccountRepository accountRepository)
        {
            _accountRepository = accountRepository;
        }

        public async Task<Account> CreateAccountAsync(int userId, string accountType = "Vadesiz")
        {
            var account = new Account
            {
                UserId = userId,
                AccountNumber = GenerateAccountNumber(),
                Balance = 0,
                AccountType = accountType,
                CreatedDate = DateTime.Now,
                IsActive = true
            };

            return await _accountRepository.CreateAsync(account);
        }

        public async Task<List<Account>> GetUserAccountsAsync(int userId)
        {
            return await _accountRepository.GetByUserIdAsync(userId);
        }

        public async Task<Account?> GetAccountByNumberAsync(string accountNumber)
        {
            return await _accountRepository.GetByAccountNumberAsync(accountNumber);
        }

        public async Task<decimal> GetBalanceAsync(int accountId)
        {
            var account = await _accountRepository.GetByIdAsync(accountId);
            return account?.Balance ?? 0;
        }

        public string GenerateAccountNumber()
        {
            // 16 haneli hesap numarası oluştur
            var random = new Random();
            var accountNumber = string.Empty;
            
            for (int i = 0; i < 16; i++)
            {
                accountNumber += random.Next(0, 10).ToString();
            }
            
            return accountNumber;
        }
    }
}

