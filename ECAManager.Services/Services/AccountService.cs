using ECAManager.DataAccess.Interfaces;
using ECAManager.Global;
using ECAManager.Models.Entities;
using ECAManager.Services.Interfaces;

namespace ECAManager.Services.Services
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _accountRepositry;

        public AccountService(IAccountRepository accountRepositry)
        {
            _accountRepositry = accountRepositry;
        }

        public IOrderedQueryable<Account> GetAllAccountsAsync()
        {
            return _accountRepositry.GetAllAccountsAsync();
        }

        public async Task<Result<Account>?> GetAccountByIdAsync(int accountId)
        {
            if (accountId <= 0) new Result<Account>(new ArgumentOutOfRangeException(nameof(accountId), "Account ID must be greater than zero."));
            var account = await _accountRepositry.GetAccountByIdAsync(accountId);

            if (account == null)
            {
                return new Result<Account>(account, "Account not found.", false);
            }
            return new Result<Account>(account);
        }

        //public async Task AddAccountAsync(Account account)
        //{
        //    if (account == null) throw new ArgumentNullException(nameof(account));
        //    await _accountRepositry.AddAccountAsync(account);
        //}

        //public async Task UpdateAccountAsync(Account account)
        //{
        //    if (account == null) throw new ArgumentNullException(nameof(account));
        //    await _accountRepositry.UpdateAccountAsync(account);
        //}
        //public async Task DeleteAccountAsync(int accountId)
        //{
        //    if (accountId <= 0) throw new ArgumentOutOfRangeException(nameof(accountId), "Account ID must be greater than zero.");
        //    await _accountRepositry.DeleteAccountAsync(accountId);
        //}

    }
}
