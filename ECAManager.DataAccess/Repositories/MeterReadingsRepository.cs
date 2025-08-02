using ECAManager.DataAccess.Interfaces;
using ECAManager.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECAManager.DataAccess.Repositories
{
    public class MeterReadingsRepository : IMeterReadingsRepository
    {
        private readonly EcaDbContext _context;

        public MeterReadingsRepository(EcaDbContext context)
        {
            _context = context;
        }

        public async Task<bool> AddMeterReadingAsync(MeterReading meterReading)
        {
            if (meterReading == null) throw new ArgumentNullException(nameof(meterReading));
            _context.MeterReadings.Add(meterReading);
            var changes = await _context.SaveChangesAsync();
            return changes > 0;
        }

        public IQueryable<MeterReading> GetMeterReadingsAsync(int accountId)
        {
            if (accountId <= 0) throw new ArgumentOutOfRangeException(nameof(accountId), "Account ID must be greater than zero.");
            return _context.MeterReadings
                .Where(m => m.AccountId == accountId);
        }

        public async Task<MeterReading?> GetMeterReadingByIdAsync(int meterReadingId)
        {
            if (meterReadingId <= 0) throw new ArgumentOutOfRangeException(nameof(meterReadingId), "Meter Reading ID must be greater than zero.");
            return await _context.MeterReadings
                .FirstOrDefaultAsync(m => m.MeterReadingId == meterReadingId);
        }

        public async Task<IQueryable<MeterReading>> GetMeterReadingsByAccountAsync(int accountId)
        {
            if (accountId <= 0) throw new ArgumentOutOfRangeException(nameof(accountId), "Account ID must be greater than zero.");
            return _context.MeterReadings
                .Where(m => m.AccountId == accountId);
        }

        public async Task<MeterReading?> GetMeterReadingByAccountAndDateAsync(int accountId, DateTime meterReadingDateTime)
        {
            if (accountId <= 0) throw new ArgumentOutOfRangeException(nameof(accountId), "Account ID must be greater than zero.");
            return await _context.MeterReadings
                .FirstOrDefaultAsync(m => m.AccountId == accountId && m.MeterReadingDateTime == meterReadingDateTime);
        }
    }
}
