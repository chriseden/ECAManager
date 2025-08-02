

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECAManager.Models.Entities
{
    public class MeterReading
    {
        [Key]
        public int MeterReadingId { get; set; }
        [ForeignKey("Account")]
        public int AccountId { get; set; }
        public DateTime MeterReadingDateTime { get; set; }
        public int MeterReadValue { get; set; }
        public DateTime DateCreated { get; set; }

        public virtual Account Account { get; set; }
    }
}
