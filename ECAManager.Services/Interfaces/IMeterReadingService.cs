using ECAManager.Global;
using ECAManager.Models.Entities;

namespace ECAManager.Services.Interfaces
{
    public interface IMeterReadingService
    {
        Task<bool> AddMeterReadingAsync(MeterReading meterReading);
        Task<Result<MeterReading>> GetMeterReadingByAccountAndDateAsync(int accountId, DateTime meterReadingDateTime);
        Task<Result<IEnumerable<MeterReading>>> GetMeterReadingsByAccountAsync(int accountId);
    }
}