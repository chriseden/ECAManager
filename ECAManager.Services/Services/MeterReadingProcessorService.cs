using ECAManager.Global;
using ECAManager.Models.Entities;
using ECAManager.Models.Models;
using ECAManager.Services.Interfaces;
using System.Globalization;

namespace ECAManager.Services.Services
{
    public class MeterReadingProcessorService : IMeterReadingProcessorService
    {
        private readonly IAccountService _accountService;
        private readonly IMeterReadingService _meterReadingService;

        public MeterReadingProcessorService(IAccountService accountService,
                                            IMeterReadingService meterReadingService
            )
        {
            _accountService = accountService;
            _meterReadingService = meterReadingService;
        }

        public async Task<Result<IList<MeterReadingDTO>>> ProcessMeterReadingsAsync(string? readingContent)
        {
            var result = new List<MeterReadingDTO>();
            if (string.IsNullOrWhiteSpace(readingContent))
            {
                return new Result<IList<MeterReadingDTO>>("No meter readings provided.");
            }

            var lines = readingContent.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            bool isFirstLine = true;
            foreach (var line in lines)
            {
                if (isFirstLine) { isFirstLine = false; continue; } // Skip header

                var parts = line.Split(',');
                if (parts.Length < 4) continue;

                var newReading = new ProcessedMeters
                {
                    AccountId = int.Parse(parts[0], CultureInfo.InvariantCulture),
                    MeterReadingDateTime = new DateTimeHelper().BuildDateTime(parts[1]),
                    MeterReadValue = int.Parse(parts[2], CultureInfo.InvariantCulture)
                };

                var validResult = await ValidateReading(newReading);

                if (validResult.IsValid == true)
                {
                    newReading.IsValid = true;
                    var savedResult = await SaveMeterReading(newReading);
                    newReading = savedResult.Value;
                }
                else
                {
                    newReading.Message = validResult.Message;
                }

                result.Add(new MeterReadingDTO(newReading));
            }

            return new Result<IList<MeterReadingDTO>>(result)
            {
                Message = "Meter readings processed successfully.",
                IsValid = true
            };
        }


        internal async Task<Result<ProcessedMeters>> ValidateReading(ProcessedMeters newReading)
        {
            var validAccount = await ValidateAccountAsync(newReading.AccountId);
            if (validAccount.IsValid == false)
            {
                return new Result<ProcessedMeters> { Message = validAccount.Message, IsValid = false };
            }

            var validEntry = ValidateEntry(newReading);
            if (validEntry.IsValid == false)
            {
                return new Result<ProcessedMeters> { Message = validEntry.Message, IsValid = false };
            }

            var nonDuplicate = await ValidateNonDuplicateAsync(newReading);
            if (nonDuplicate.IsValid == false)
            {
                return new Result<ProcessedMeters> { Message = nonDuplicate.Message, IsValid = false };
            }

            var preExisting = await ValidatePreExistingReadingAsync(newReading);
            if (preExisting.IsValid == false)
            {
                return new Result<ProcessedMeters> { Message = preExisting.Message, IsValid = false };
            }

            return new Result<ProcessedMeters>(newReading) { IsValid = true };
        }



        internal async Task<Result<Account>> ValidateAccountAsync(int accountId)
        {
            var account = await _accountService.GetAccountByIdAsync(accountId);

            if (account == null || account.Value == null || !account.IsValid)
            {
                return new Result<Account>("Account not found.") { IsValid = false };
            }
            return account;
        }

        internal Result<ProcessedMeters> ValidateEntry(ProcessedMeters newReading)
        {
            if (newReading == null)
            {
                return new Result<ProcessedMeters>("Meter reading cannot be null.") { IsValid = false };
            }
            // Ensure MeterReadValue is in the format NNNNN (exactly 5 digits)
            if (newReading.MeterReadValue < 0 || newReading.MeterReadValue > 99999)
            {
                return new Result<ProcessedMeters>("Meter reading value must be a 5-digit number (NNNNN).") { IsValid = false };
            }
            if (newReading.MeterReadingDateTime == default)
            {
                return new Result<ProcessedMeters>("Invalid meter reading date/time.") { IsValid = false };
            }
            return new Result<ProcessedMeters>(newReading) { IsValid = true };
        }

        internal async Task<Result<ProcessedMeters>> ValidateNonDuplicateAsync(ProcessedMeters newReading)
        {
            if (newReading == null)
            {
                return new Result<ProcessedMeters>("Meter reading cannot be null.") { IsValid = false };
            }

            var existingReading = await _meterReadingService.GetMeterReadingByAccountAndDateAsync(newReading.AccountId, newReading.MeterReadingDateTime);
            if (existingReading != null && existingReading.Value != null)
            {
                return new Result<ProcessedMeters>("Duplicate meter reading found for the same account and date.") { IsValid = false };
            }

            return new Result<ProcessedMeters>(newReading) { IsValid = true };
        }

        internal async Task<Result<ProcessedMeters>> ValidatePreExistingReadingAsync(ProcessedMeters newReading)
        {
            var existingReadings = await _meterReadingService.GetMeterReadingsByAccountAsync(newReading.AccountId);

            if (existingReadings != null && existingReadings.Value != null && existingReadings.Value.Any())
            {
                var latestReading = existingReadings.Value.OrderByDescending(r => r.MeterReadingDateTime).First();

                if (newReading.MeterReadingDateTime <= latestReading.MeterReadingDateTime)
                {
                    return new Result<ProcessedMeters>(
                        $"New Meter reading date/time ({newReading.MeterReadingDateTime:g}) must be after the latest existing reading ({latestReading.MeterReadingDateTime:g})."
                    )
                    { IsValid = false };
                }
            }

            return new Result<ProcessedMeters>(newReading) { IsValid = true };
        }

        internal async Task<Result<ProcessedMeters>> SaveMeterReading(ProcessedMeters newReading)
        {
            var result = await _meterReadingService.AddMeterReadingAsync(newReading);
            if (result == false)
            {
                return new Result<ProcessedMeters>("Failed to save meter reading.") { IsValid = false };
            }

            return new Result<ProcessedMeters>(newReading) { IsValid = true };
        }
    }
}
