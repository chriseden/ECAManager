
namespace ECAManager.Models.Models
{
    public class MeterReadingDTO
    {
        public MeterReadingDTO(ProcessedMeters? meterReading)
        {
            if (meterReading != null)
            {
                MeterReadingId = meterReading.MeterReadingId;
                AccountId = meterReading.AccountId;
                MeterReadingDateTime = meterReading.MeterReadingDateTime;
                MeterReadValue = meterReading.MeterReadValue;
                DateCreated = meterReading.DateCreated;
                Message = meterReading.Message;
                IsValid = meterReading.IsValid;
            }
        }

        public int MeterReadingId { get; set; }        
        public int AccountId { get; set; }
        public DateTime MeterReadingDateTime { get; set; }
        public int MeterReadValue { get; set; }
        public DateTime DateCreated { get; set; }
        public bool IsValid { get; set; } = false;
        public string? Message { get; set; } = string.Empty;
    }
}
