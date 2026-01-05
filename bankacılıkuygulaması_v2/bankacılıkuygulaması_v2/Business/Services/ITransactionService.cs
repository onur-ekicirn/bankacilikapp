using bankacılıkuygulaması_v2.Models;

namespace bankacılıkuygulaması_v2.Business.Services
{
    /// <summary>
    /// İşlem servisi interface'i
    /// </summary>
    public interface ITransactionService
    {
        Task<bool> TransferMoneyAsync(int fromAccountId, string toAccountNumber, decimal amount, string? description = null);
        Task<List<Transaction>> GetAccountTransactionsAsync(int accountId, DateTime? startDate = null, DateTime? endDate = null);
        Task<List<Transaction>> GetUserTransactionsAsync(int userId, DateTime? startDate = null, DateTime? endDate = null);
    }
}

