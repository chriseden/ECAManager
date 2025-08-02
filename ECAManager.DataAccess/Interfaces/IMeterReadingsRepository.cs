using ECAManager.Models.Entities;

namespace ECAManager.DataAccess.Interfaces
{
    public interface IMeterReadingsRepository
    {
        Task<bool> AddMeterReadingAsync(MeterReading meterReading);
        Task<MeterReading?> GetMeterReadingByAccountAndDateAsync(int accountId, DateTime meterReadingDateTime);
        Task<MeterReading?> GetMeterReadingByIdAsync(int meterReadingId);
        IQueryable<MeterReading> GetMeterReadingsAsync(int accountId);
        Task<IQueryable<MeterReading>> GetMeterReadingsByAccountAsync(int accountId);
    }
}