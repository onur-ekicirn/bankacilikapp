using bankacılıkuygulaması_v2.Models;

namespace bankacılıkuygulaması_v2.Data.Repository
{
    /// <summary>
    /// İşlem repository interface'i
    /// </summary>
    public interface ITransactionRepository
    {
        Task<Transaction> CreateAsync(Transaction transaction);
        Task<List<Transaction>> GetByAccountIdAsync(int accountId);
        Task<List<Transaction>> GetByUserIdAsync(int userId);
    }
}

