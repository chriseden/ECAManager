using ECAManager.Models.Entities;

namespace ECAManager.Models.Models
{
    public class ProcessedMeters : MeterReading
    {
        public bool IsValid { get; set; } = false;
        public string? Message { get; set; } = string.Empty;
    }
}
