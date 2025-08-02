using ECAManager.DataAccess.Interfaces;
using ECAManager.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECAManager.DataAccess.Repositories
{
    public class AccountRepository : IAccountRepository
    {
        private readonly EcaDbContext _context;

        public AccountRepository(EcaDbContext context)
        {
            _context = context;
        }

        public IOrderedQueryable<Account> GetAllAccountsAsync()
        {
            return _context.Accounts
                .Where(a => !a.Deleted)
                .OrderBy(a => a.LastName)
                .ThenBy(a => a.FirstName);
        }

        public async Task<Account?> GetAccountByIdAsync(int accountId)
        {
            return await _context.Accounts
                .Where(a => a.AccountId == accountId && !a.Deleted)
                .FirstOrDefaultAsync();
        }

        public async Task AddAccountAsync(Account account)
        {
            if (account == null) throw new ArgumentNullException(nameof(account));
            account.DateCreated = DateTime.UtcNow;
            account.Deleted = false;
            account.DateDeleted = null;
            _context.Accounts.Add(account);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAccountAsync(Account account)
        {
            if (account == null) throw new ArgumentNullException(nameof(account));
            var existingAccount = await GetAccountByIdAsync(account.AccountId);
            if (existingAccount == null) throw new KeyNotFoundException("Account not found");
            existingAccount.FirstName = account.FirstName;
            existingAccount.LastName = account.LastName;
            _context.Accounts.Update(existingAccount);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAccountAsync(int accountId)
        {
            var account = await GetAccountByIdAsync(accountId);
            if (account == null) throw new KeyNotFoundException("Account not found");
            account.Deleted = true;
            account.DateDeleted = DateTime.UtcNow;
            _context.Accounts.Update(account);
            await _context.SaveChangesAsync();
        }
    }
}
