using ECAManager.Models.Entities;
using NSubstitute;
using ECAManager.DataAccess.Interfaces;
using ECAManager.Services.Services;


namespace ECAManager.Tests
{
    [TestClass]
    public sealed class AccountServicesTests
    {
        [TestMethod]
        public async Task getAccountTest()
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

            accountRepository.GetAccountByIdAsync(1)
                .Returns(Task.FromResult(testAccount1));

            var service = new AccountService(accountRepository);

            var result = await service.GetAccountByIdAsync(1);

            
            Assert.IsNotNull(result);
            Assert.AreEqual(testAccount1.AccountId, result.Value?.AccountId ?? -999);
            Assert.AreEqual(testAccount1.FirstName, result.Value?.FirstName ?? "Error");
            Assert.AreEqual(testAccount1.LastName, result.Value?.LastName ?? "Error");
            Assert.AreEqual(false, result.Value?.Deleted);
        }
    }
}

