using ECAManager.DataAccess.Interfaces;
using ECAManager.Global;
using ECAManager.Models.Entities;
using ECAManager.Services.Interfaces;
using Microsoft.Identity.Client;
using System.Security.Principal;


namespace ECAManager.Services.Services
{
    public class MeterReadingService : IMeterReadingService
    {
        private readonly IMeterReadingsRepository _meterReadingsRepository;

        public MeterReadingService(IMeterReadingsRepository meterReadingsRepository)
        {
            _meterReadingsRepository = meterReadingsRepository;
        }

        public async Task<bool> AddMeterReadingAsync(MeterReading meterReading)
        {
            if (meterReading == null) throw new ArgumentNullException(nameof(meterReading));
            return await _meterReadingsRepository.AddMeterReadingAsync(meterReading);
        }

        public async Task<Result<MeterReading>> GetMeterReadingByAccountAndDateAsync(int accountId, DateTime meterReadingDateTime)
        {
            if (accountId <= 0) new Result<MeterReading>(new ArgumentOutOfRangeException(nameof(accountId), "Account ID must be greater than zero."));
            if (meterReadingDateTime == default) new Result<Account>(new ArgumentOutOfRangeException(nameof(meterReadingDateTime), "Meter reading date and time must be specified."));

            var meterReading = await _meterReadingsRepository.GetMeterReadingByAccountAndDateAsync(accountId, meterReadingDateTime);
            return new Result<MeterReading>(meterReading);
        }

        public async Task<Result<IEnumerable<MeterReading>>> GetMeterReadingsByAccountAsync(int accountId)
        {
            if (accountId <= 0) throw new ArgumentOutOfRangeException(nameof(accountId), "Account ID must be greater than zero.");
            var meterReadings = await _meterReadingsRepository.GetMeterReadingsByAccountAsync(accountId);
            return new Result<IEnumerable<MeterReading>>(meterReadings);
        }
    }
}
