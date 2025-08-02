using ECAManager.Models.Entities;

namespace ECAManager.DataAccess.Interfaces
{
    public interface IAccountRepository
    {
        Task AddAccountAsync(Account account);
        Task DeleteAccountAsync(int accountId);
        Task<Account?> GetAccountByIdAsync(int accountId);
        IOrderedQueryable<Account> GetAllAccountsAsync();
        Task UpdateAccountAsync(Account account);
    }
}