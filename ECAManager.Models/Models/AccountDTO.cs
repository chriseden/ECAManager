using ECAManager.Models.Entities;

namespace ECAManager.Models.Models
{
    public class AccountDTO
    {
        public AccountDTO(Account account)
        {
            AccountId = account.AccountId;
            FirstName = account.FirstName;
            LastName = account.LastName;
            DateCreated = account.DateCreated;
            Deleted = account.Deleted;
            DateDeleted = account.DateDeleted;
        }

        public int AccountId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateCreated { get; set; }
        public bool Deleted { get; set; }
        public DateTime? DateDeleted { get; set; }
    }
}
