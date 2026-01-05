using bankacılıkuygulaması_v2.Models;

namespace bankacılıkuygulaması_v2.Business.Services
{
    /// <summary>
    /// Hesap servisi interface'i
    /// </summary>
    public interface IAccountService
    {
        Task<Account> CreateAccountAsync(int userId, string accountType = "Vadesiz");
        Task<List<Account>> GetUserAccountsAsync(int userId);
        Task<Account?> GetAccountByNumberAsync(string accountNumber);
        Task<decimal> GetBalanceAsync(int accountId);
        string GenerateAccountNumber();
    }
}

