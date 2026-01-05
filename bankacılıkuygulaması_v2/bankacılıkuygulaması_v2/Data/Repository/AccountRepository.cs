using Microsoft.EntityFrameworkCore;
using bankacılıkuygulaması_v2.Models;

namespace bankacılıkuygulaması_v2.Data.Repository
{
    /// <summary>
    /// Hesap repository implementasyonu (Entity Framework)
    /// </summary>
    public class AccountRepository : IAccountRepository
    {
        private readonly BankingDbContext _context;

        public AccountRepository(BankingDbContext context)
        {
            _context = context;
        }

        public async Task<Account?> GetByAccountNumberAsync(string accountNumber)
        {
            return await _context.Accounts
                .Include(a => a.User)
                .FirstOrDefaultAsync(a => a.AccountNumber == accountNumber && a.IsActive);
        }

        public async Task<Account?> GetByIdAsync(int accountId)
        {
            return await _context.Accounts
                .Include(a => a.User)
                .FirstOrDefaultAsync(a => a.AccountId == accountId && a.IsActive);
        }

        public async Task<List<Account>> GetByUserIdAsync(int userId)
        {
            return await _context.Accounts
                .Where(a => a.UserId == userId && a.IsActive)
                .ToListAsync();
        }

        public async Task<Account> CreateAsync(Account account)
        {
            _context.Accounts.Add(account);
            await _context.SaveChangesAsync();
            return account;
        }

        public async Task UpdateBalanceAsync(int accountId, decimal newBalance)
        {
            var account = await _context.Accounts.FindAsync(accountId);
            if (account != null)
            {
                account.Balance = newBalance;
                await _context.SaveChangesAsync();
            }
        }
    }
}

