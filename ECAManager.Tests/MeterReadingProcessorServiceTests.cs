using ECAManager.DataAccess.Interfaces;
using ECAManager.Global;
using ECAManager.Models.Entities;
using ECAManager.Models.Models;
using ECAManager.Services.Services;
using NSubstitute;

namespace ECAManager.Tests
{
    [TestClass]
    public sealed class MeterReadingProcessorServiceTests
    {

        [TestMethod]
        public async Task GetAccountTest()
        {
            var testAccount1 = new Account
            {
                AccountId = 1,
                FirstName = "John",
                LastName = "Doe",
                DateCreated = DateTime.UtcNow,
                Deleted = false,
                DateDeleted = null
            };

            var accountRepository = Substitute.For<IAccountRepository>();
            var meterReadingRepository = Substitute.For<IMeterReadingsRepository>();

            accountRepository.GetAccountByIdAsync(1)
                .Returns(Task.FromResult(testAccount1));

            var accountService = new AccountService(accountRepository);
            var meterReadingService = new MeterReadingService(meterReadingRepository);
            var processorService = new MeterReadingProcessorService(accountService, meterReadingService);

            var result = await processorService.ValidateAccountAsync(1);

            Assert.IsNotNull(result);
            Assert.IsNotNull(result.Value);

            Assert.IsNull(result.Exception);
            Assert.IsTrue(result.IsValid);
            Assert.IsNull(result.Message);

            Assert.AreEqual(testAccount1.AccountId, result.Value?.AccountId ?? -999);
            Assert.AreEqual(testAccount1.FirstName, result.Value?.FirstName ?? "Error");
            Assert.AreEqual(testAccount1.LastName, result.Value?.LastName ?? "Error");
            Assert.AreEqual(false, result.Value?.Deleted);
        }

        [TestMethod]
        public async Task GetAccountInvalidTest()
        {
            var testAccount1 = new Account
            {
                AccountId = 1,
                FirstName = "John",
                LastName = "Doe",
                DateCreated = DateTime.UtcNow,
                Deleted = false,
                DateDeleted = null
            };

            var accountRepository = Substitute.For<IAccountRepository>();
            var meterReadingRepository = Substitute.For<IMeterReadingsRepository>();

            accountRepository.GetAccountByIdAsync(2)
                .Returns(Task.FromResult(testAccount1));

            var accountService = new AccountService(accountRepository);
            var meterReadingService = new MeterReadingService(meterReadingRepository);
            var processorService = new MeterReadingProcessorService(accountService, meterReadingService);

            var result = await processorService.ValidateAccountAsync(1);

            Assert.IsNotNull(result);
            Assert.IsNull(result.Value);

            Assert.IsNull(result.Exception);
            Assert.IsFalse(result.IsValid);
            Assert.AreEqual("Account not found.", result.Message);
        }
        [TestMethod]
        public async Task GetValidateEntryTest()
        {
            var testAccount1 = new Account
            {
                AccountId = 1,
                FirstName = "John",
                LastName = "Doe",
                DateCreated = DateTime.UtcNow,
                Deleted = false,
                DateDeleted = null
            };
            var testdateStr = "22/04/2019 12:25";
            var helper = new DateTimeHelper();
            var testdate = helper.BuildDateTime(testdateStr);

            var testMeterReading1 = new List<MeterReading> { new MeterReading
            {
                AccountId = 1,
                MeterReadingDateTime = testdate,
                MeterReadValue = 1002
            }}.AsQueryable();

            var accountRepository = Substitute.For<IAccountRepository>();
            var meterReadingRepository = Substitute.For<IMeterReadingsRepository>();

            accountRepository.GetAccountByIdAsync(1)
                .Returns(Task.FromResult(testAccount1));

            meterReadingRepository.GetMeterReadingsByAccountAsync(1)
               .Returns(Task.FromResult(testMeterReading1));

            var accountService = new AccountService(accountRepository);
            var meterReadingService = new MeterReadingService(meterReadingRepository);
            var processorService = new MeterReadingProcessorService(accountService, meterReadingService);

            var testMeter1 = new ProcessedMeters
            {
                AccountId = 1,
                MeterReadingDateTime = testdate,
                MeterReadValue = 1002
            };

            var testMeter2 = new ProcessedMeters
            {
                AccountId = 1,
                MeterReadingDateTime = testdate,
                MeterReadValue = -80
            };

            var testMeter3 = new ProcessedMeters
            {
                AccountId = 1,
                MeterReadingDateTime = testdate,
                MeterReadValue = 234567
            };

            var testMeter4 = new ProcessedMeters
            {
                AccountId = 1,
                MeterReadingDateTime = DateTime.MinValue,
                MeterReadValue = 10000
            };

            var nullResult = processorService.ValidateEntry(null);
            var validResult = processorService.ValidateEntry(testMeter1);
            var invalidValueResult1 = processorService.ValidateEntry(testMeter2);
            var invalidValueResult2 = processorService.ValidateEntry(testMeter3);
            var invalidDateTimeResult = processorService.ValidateEntry(testMeter4);


            Assert.IsNotNull(validResult);

            Assert.IsNotNull(nullResult);
            Assert.IsNotNull(invalidValueResult1);
            Assert.IsNotNull(invalidValueResult2);
            Assert.IsNotNull(invalidDateTimeResult);

            Assert.IsNull(validResult.Exception);
            Assert.IsTrue(validResult.IsValid);
            Assert.IsNull(validResult.Message);
            Assert.IsNotNull(validResult.Value);

            Assert.IsNull(nullResult.Exception);
            Assert.IsFalse(nullResult.IsValid);
            Assert.AreEqual("Meter reading cannot be null.", nullResult.Message);

            Assert.IsNull(invalidValueResult1.Exception);
            Assert.IsFalse(invalidValueResult1.IsValid);
            Assert.AreEqual("Meter reading value must be a 5-digit number (NNNNN).", invalidValueResult1.Message);

            Assert.IsNull(invalidValueResult2.Exception);
            Assert.IsFalse(invalidValueResult2.IsValid);
            Assert.AreEqual("Meter reading value must be a 5-digit number (NNNNN).", invalidValueResult2.Message);

            Assert.IsNull(invalidDateTimeResult.Exception);
            Assert.IsFalse(invalidDateTimeResult.IsValid);
            Assert.AreEqual("Invalid meter reading date/time.", invalidDateTimeResult.Message);
        }

        [TestMethod]
        public async Task GetDuplicateEntryTest()
        {
            var testAccount1 = new Account
            {
                AccountId = 1,
                FirstName = "John",
                LastName = "Doe",
                DateCreated = DateTime.UtcNow,
                Deleted = false,
                DateDeleted = null
            };
            var testdateStr = "22/04/2019 12:25";
            var helper = new DateTimeHelper();
            var testdate = helper.BuildDateTime(testdateStr);

            var testMeterReading = new MeterReading
            {
                AccountId = 1,
                MeterReadingDateTime = testdate,
                MeterReadValue = 1002
            };

            var testMeterReading1 = new List<MeterReading> { testMeterReading }.AsQueryable();

            var accountRepository = Substitute.For<IAccountRepository>();
            var meterReadingRepository = Substitute.For<IMeterReadingsRepository>();

            accountRepository.GetAccountByIdAsync(1)
                .Returns(Task.FromResult(testAccount1));

            meterReadingRepository.GetMeterReadingsByAccountAsync(1)
               .Returns(Task.FromResult(testMeterReading1));

            meterReadingRepository.GetMeterReadingByAccountAndDateAsync(1, testdate)
               .Returns(Task.FromResult(testMeterReading));

            var accountService = new AccountService(accountRepository);
            var meterReadingService = new MeterReadingService(meterReadingRepository);
            var processorService = new MeterReadingProcessorService(accountService, meterReadingService);

            var testMeter1 = new ProcessedMeters
            {
                AccountId = 1,
                MeterReadingDateTime = testdate,
                MeterReadValue = 1002
            };

            var invalidResult = await processorService.ValidateNonDuplicateAsync(testMeter1);

            Assert.IsNotNull(invalidResult);


            Assert.IsNull(invalidResult.Exception);
            Assert.IsFalse(invalidResult.IsValid);
            Assert.AreEqual("Duplicate meter reading found for the same account and date.", invalidResult.Message);
            Assert.IsNull(invalidResult.Value);

        }

        [TestMethod]
        public async Task ValidatePreExistingReadingTest()
        {
            var testAccount1 = new Account
            {
                AccountId = 1,
                FirstName = "John",
                LastName = "Doe",
                DateCreated = DateTime.UtcNow,
                Deleted = false,
                DateDeleted = null
            };
            var testdateStr = "22/04/2019 12:25";
            var helper = new DateTimeHelper();
            var testdate = helper.BuildDateTime(testdateStr);

            var testMeterReading = new MeterReading
            {
                AccountId = 1,
                MeterReadingDateTime = testdate,
                MeterReadValue = 1002
            };

            var testMeterReading1 = new List<MeterReading> { testMeterReading }.AsQueryable();

            var accountRepository = Substitute.For<IAccountRepository>();
            var meterReadingRepository = Substitute.For<IMeterReadingsRepository>();

            accountRepository.GetAccountByIdAsync(1)
                .Returns(Task.FromResult(testAccount1));

            meterReadingRepository.GetMeterReadingsByAccountAsync(1)
               .Returns(Task.FromResult(testMeterReading1));

            meterReadingRepository.GetMeterReadingByAccountAndDateAsync(1, testdate)
               .Returns(Task.FromResult(testMeterReading));

            var accountService = new AccountService(accountRepository);
            var meterReadingService = new MeterReadingService(meterReadingRepository);
            var processorService = new MeterReadingProcessorService(accountService, meterReadingService);

            var testMeter1 = new ProcessedMeters
            {
                AccountId = 1,
                MeterReadingDateTime = testdate,
                MeterReadValue = 1002
            };

            var testMeter2 = new ProcessedMeters
            {
                AccountId = 1,
                MeterReadingDateTime = testdate.AddDays(-7),
                MeterReadValue = 1002
            };

            var testMeter3 = new ProcessedMeters
            {
                AccountId = 1,
                MeterReadingDateTime = testdate.AddDays(7),
                MeterReadValue = 1002
            };

            var invalidResult1 = await processorService.ValidatePreExistingReadingAsync(testMeter1);
            var invalidResult2 = await processorService.ValidatePreExistingReadingAsync(testMeter2);
            var validResult = await processorService.ValidatePreExistingReadingAsync(testMeter3);

            Assert.IsNotNull(invalidResult1);


            Assert.IsNull(invalidResult1.Exception);
            Assert.IsFalse(invalidResult1.IsValid);
            Assert.AreEqual("New Meter reading date/time (22/04/2019 12:25) must be after the latest existing reading (22/04/2019 12:25).", invalidResult1.Message);
            Assert.IsNull(invalidResult1.Value);

            Assert.IsNull(invalidResult2.Exception);
            Assert.IsFalse(invalidResult2.IsValid);
            Assert.AreEqual("New Meter reading date/time (15/04/2019 12:25) must be after the latest existing reading (22/04/2019 12:25).", invalidResult2.Message);
            Assert.IsNull(invalidResult2.Value);

            Assert.IsNull(validResult.Exception);
            Assert.IsTrue(validResult.IsValid);
            Assert.IsNull(validResult.Message);
            Assert.IsNotNull(validResult.Value);

        }
    }
}