using ECAManager.DataAccess.Interfaces;
using ECAManager.Global;
using ECAManager.Models.Entities;
using ECAManager.Services.Services;
using NSubstitute;


namespace ECAManager.Tests
{
    [TestClass]
    public sealed class MeterReadingServiceTests
    {

        [TestMethod]
        public async Task GetGetMeterReadingsByAccountIdAsyncTest()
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

            var AccountRepository = Substitute.For<IAccountRepository>();
            var MeterReadingRepository = Substitute.For<IMeterReadingsRepository>();

            AccountRepository.GetAccountByIdAsync(1)
                .Returns(Task.FromResult(testAccount1));

            MeterReadingRepository.GetMeterReadingsByAccountAsync(1)
               .Returns(Task.FromResult(testMeterReading1));

            var service = new MeterReadingService(MeterReadingRepository);

            var result = await service.GetMeterReadingsByAccountAsync(1);

            
            Assert.IsNotNull(result);
            Assert.IsNotNull(result.Value);
            Assert.AreEqual(1, result.Value.Count());

            var meterReading = result.Value.First();
            Assert.AreEqual(1, meterReading?.AccountId);
            Assert.AreEqual(testdate, meterReading?.MeterReadingDateTime);
            Assert.AreEqual(1002, meterReading?.MeterReadValue);
        }
    }
}
