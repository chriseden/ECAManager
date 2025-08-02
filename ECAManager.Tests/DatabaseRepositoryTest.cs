using ECAManager.DataAccess;
using ECAManager.DataAccess.Repositories;
using ECAManager.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;

namespace ECAManager.Tests
{
    [TestClass]
    public sealed class DatabaseTests
    {
        private EcaDbContext _context;

        [TestInitialize]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<EcaDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            _context = new EcaDbContext(options);
        }


        [TestCleanup]
        public void Cleanup()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        [TestMethod]
        public async Task GetAccountsUserTest()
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
            var testAccount2 = new Account
            {
                AccountId = 2,
                FirstName = "Jane",
                LastName = "Doe",
                DateCreated = DateTime.UtcNow,
                Deleted = false,
                DateDeleted = null
            };


            _context.Accounts.Add(testAccount1);
            _context.Accounts.Add(testAccount2);
            await _context.SaveChangesAsync();

            var repository = new AccountRepository(_context);
            var accounts = repository.GetAllAccountsAsync();

            Assert.IsNotNull(accounts);
            Assert.AreEqual(2, accounts.Count());
        }

        [TestMethod]
        public async Task GetAccountIDUserTest()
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
            var testAccount2 = new Account
            {
                AccountId = 2,
                FirstName = "Jane",
                LastName = "Doe",
                DateCreated = DateTime.UtcNow,
                Deleted = false,
                DateDeleted = null
            };


            _context.Accounts.Add(testAccount1);
            _context.Accounts.Add(testAccount2);
            await _context.SaveChangesAsync();

            var repository = new AccountRepository(_context);
            var account = await repository.GetAccountByIdAsync(2);

            Assert.IsNotNull(account);
            Assert.AreEqual("Jane", account.FirstName);
            Assert.AreEqual("Doe", account.LastName);
            Assert.AreEqual(false, account.Deleted);
        }


        [TestMethod]
        public async Task AddAccountIDUserTest()
        {
            var testAccount1 = new Account
            {
                AccountId = 10,
                FirstName = "John",
                LastName = "Doe",
                DateCreated = DateTime.UtcNow,
                Deleted = false,
                DateDeleted = null
            };

            var repository = new AccountRepository(_context);
            await repository.AddAccountAsync(testAccount1);
            var account = await repository.GetAccountByIdAsync(10);
            Assert.IsNotNull(account);
            Assert.AreEqual("John", account.FirstName);
            Assert.AreEqual("Doe", account.LastName);
            Assert.AreEqual(false, account.Deleted);
        }

        [TestMethod]
        public async Task UpdateAccountIDUserTest()
        {
            var testAccount1 = new Account
            {
                AccountId = 5,
                FirstName = "John",
                LastName = "Doe",
                DateCreated = DateTime.UtcNow,
                Deleted = false,
                DateDeleted = null
            };
            _context.Accounts.Add(testAccount1);
            await _context.SaveChangesAsync();

            var repository = new AccountRepository(_context);            
            var account = await repository.GetAccountByIdAsync(5);

            account.LastName = "Smith";

            await repository.UpdateAccountAsync(account);

            var updatedAccount = await repository.GetAccountByIdAsync(5);
          
            Assert.IsNotNull(updatedAccount);
            Assert.AreEqual("John", updatedAccount.FirstName);
            Assert.AreEqual("Smith", updatedAccount.LastName);
            Assert.AreEqual(false, updatedAccount.Deleted);
        }
    }
}
