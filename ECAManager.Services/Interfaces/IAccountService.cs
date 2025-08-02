using ECAManager.Global;
using ECAManager.Models.Entities;

namespace ECAManager.Services.Interfaces
{
    public interface IAccountService
    {
        //Task AddAccountAsync(Account account);
        //Task DeleteAccountAsync(int accountId);
        Task<Result<Account>?> GetAccountByIdAsync(int accountId);
        IOrderedQueryable<Account> GetAllAccountsAsync();
        //Task UpdateAccountAsync(Account account);
    }
}