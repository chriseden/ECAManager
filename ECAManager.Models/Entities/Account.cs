using System.ComponentModel.DataAnnotations;

namespace ECAManager.Models.Entities
{
    public class Account
    {
        [Key]
        public int AccountId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateCreated { get; set; }
        public bool Deleted { get; set; }
        public DateTime? DateDeleted { get; set; }

        public virtual ICollection<MeterReading> MeterReadings { get; set; } = new List<MeterReading>();

    }
}
