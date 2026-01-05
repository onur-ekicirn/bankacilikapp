using System.Data;
using System.Data.SqlClient;
using bankacılıkuygulaması_v2.Data;
using bankacılıkuygulaması_v2.Data.Repository;
using bankacılıkuygulaması_v2.Models;

namespace bankacılıkuygulaması_v2.Business.Services
{
    /// <summary>
    /// İşlem servisi implementasyonu
    /// Stored Procedure kullanarak para transferi yapar
    /// </summary>
    public class TransactionService : ITransactionService
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly IAccountRepository _accountRepository;

        public TransactionService(
            ITransactionRepository transactionRepository,
            IAccountRepository accountRepository)
        {
            _transactionRepository = transactionRepository;
            _accountRepository = accountRepository;
        }

        public async Task<bool> TransferMoneyAsync(int fromAccountId, string toAccountNumber, decimal amount, string? description = null)
        {
            // Validasyonlar
            if (amount <= 0)
            {
                throw new ArgumentException("Transfer tutarı 0'dan büyük olmalıdır.");
            }

            var fromAccount = await _accountRepository.GetByIdAsync(fromAccountId);
            if (fromAccount == null)
            {
                throw new InvalidOperationException("Gönderen hesap bulunamadı.");
            }

            if (fromAccount.Balance < amount)
            {
                throw new InvalidOperationException("Yetersiz bakiye.");
            }

            // Stored Procedure ile transfer işlemi
            using var adoNetHelper = new AdoNetHelper();
            var resultCode = new SqlParameter("@ResultCode", SqlDbType.Int) { Direction = ParameterDirection.Output };
            var resultMessage = new SqlParameter("@ResultMessage", SqlDbType.NVarChar, 500) { Direction = ParameterDirection.Output };

            var parameters = new SqlParameter[]
            {
                new SqlParameter("@FromAccountId", fromAccountId),
                new SqlParameter("@ToAccountNumber", toAccountNumber),
                new SqlParameter("@Amount", amount),
                new SqlParameter("@Description", (object?)description ?? DBNull.Value),
                resultCode,
                resultMessage
            };

            await adoNetHelper.ExecuteNonQueryAsync("sp_TransferMoney", parameters);

            var code = (int)resultCode.Value!;
            if (code != 0)
            {
                throw new InvalidOperationException(resultMessage.Value?.ToString() ?? "Transfer başarısız.");
            }

            return true;
        }

        public async Task<List<Transaction>> GetAccountTransactionsAsync(int accountId, DateTime? startDate = null, DateTime? endDate = null)
        {
            // Stored Procedure kullanarak işlem geçmişini getir
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@AccountId", accountId)
            };

            if (startDate.HasValue)
            {
                parameters.Add(new SqlParameter("@StartDate", startDate.Value));
            }
            else
            {
                parameters.Add(new SqlParameter("@StartDate", DBNull.Value));
            }

            if (endDate.HasValue)
            {
                parameters.Add(new SqlParameter("@EndDate", endDate.Value));
            }
            else
            {
                parameters.Add(new SqlParameter("@EndDate", DBNull.Value));
            }

            var transactions = new List<Transaction>();
            
            using var adoNetHelper = new AdoNetHelper();
            using var reader = await adoNetHelper.ExecuteReaderAsync("sp_GetTransactionHistory", parameters.ToArray());
            
            while (await reader.ReadAsync())
            {
                transactions.Add(new Transaction
                {
                    TransactionId = reader.GetInt32("TransactionId"),
                    AccountId = reader.GetInt32("AccountId"),
                    ToAccountNumber = reader.IsDBNull("ToAccountNumber") ? null : reader.GetString("ToAccountNumber"),
                    TransactionType = reader.GetString("TransactionType"),
                    Amount = reader.GetDecimal("Amount"),
                    BalanceAfterTransaction = reader.GetDecimal("BalanceAfterTransaction"),
                    Description = reader.IsDBNull("Description") ? null : reader.GetString("Description"),
                    TransactionDate = reader.GetDateTime("TransactionDate"),
                    Status = reader.GetString("Status")
                });
            }

            return transactions;
        }

        public async Task<List<Transaction>> GetUserTransactionsAsync(int userId, DateTime? startDate = null, DateTime? endDate = null)
        {
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@UserId", userId)
            };

            if (startDate.HasValue)
            {
                parameters.Add(new SqlParameter("@StartDate", startDate.Value));
            }
            else
            {
                parameters.Add(new SqlParameter("@StartDate", DBNull.Value));
            }

            if (endDate.HasValue)
            {
                parameters.Add(new SqlParameter("@EndDate", endDate.Value));
            }
            else
            {
                parameters.Add(new SqlParameter("@EndDate", DBNull.Value));
            }

            var transactions = new List<Transaction>();
            
            using var adoNetHelper = new AdoNetHelper();
            using var reader = await adoNetHelper.ExecuteReaderAsync("sp_GetUserTransactionHistory", parameters.ToArray());
            
            while (await reader.ReadAsync())
            {
                transactions.Add(new Transaction
                {
                    TransactionId = reader.GetInt32("TransactionId"),
                    AccountId = reader.GetInt32("AccountId"),
                    ToAccountNumber = reader.IsDBNull("ToAccountNumber") ? null : reader.GetString("ToAccountNumber"),
                    TransactionType = reader.GetString("TransactionType"),
                    Amount = reader.GetDecimal("Amount"),
                    BalanceAfterTransaction = reader.GetDecimal("BalanceAfterTransaction"),
                    Description = reader.IsDBNull("Description") ? null : reader.GetString("Description"),
                    TransactionDate = reader.GetDateTime("TransactionDate"),
                    Status = reader.GetString("Status")
                });
            }

            return transactions;
        }
    }
}

