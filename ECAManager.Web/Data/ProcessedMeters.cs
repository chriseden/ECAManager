

namespace ECAManager.Web.Data
{
    public class ProcessedMeters 
    {
        public int MeterReadingId { get; set; }
        public int AccountId { get; set; }
        public DateTime MeterReadingDateTime { get; set; }
        public int MeterReadValue { get; set; }
        public bool IsValid { get; set; } = false;
        public string? Message { get; set; } = string.Empty;
    }
}
