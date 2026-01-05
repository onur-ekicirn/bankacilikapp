using bankacılıkuygulaması_v2.Models;

namespace bankacılıkuygulaması_v2.Data.Repository
{
    /// <summary>
    /// Hesap repository interface'i
    /// </summary>
    public interface IAccountRepository
    {
        Task<Account?> GetByAccountNumberAsync(string accountNumber);
        Task<Account?> GetByIdAsync(int accountId);
        Task<List<Account>> GetByUserIdAsync(int userId);
        Task<Account> CreateAsync(Account account);
        Task UpdateBalanceAsync(int accountId, decimal newBalance);
    }
}

