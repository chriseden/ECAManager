using ECAManager.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace ECAManager.DataAccess.SeedData
{
    public static class DatabaseSeeder
    {
        public static async Task SeedAccountsAsync(EcaDbContext db)
        {
            if (await db.Accounts.AnyAsync()) return;

            var assembly = Assembly.GetExecutingAssembly();
            var resourceName = "ECAManager.DataAccess.SeedData.test-accounts.csv";

            using var stream = assembly.GetManifestResourceStream(resourceName);
            if (stream == null)
                throw new FileNotFoundException($"Embedded resource '{resourceName}' not found.");

            using var reader = new StreamReader(stream);
            var accounts = new List<Account>();
            bool isFirstLine = true;
            while (!reader.EndOfStream)
            {
                var line = await reader.ReadLineAsync();
                if (isFirstLine) { isFirstLine = false; continue; } // Skip header

                var parts = line?.Split(',');
                if (parts == null || parts.Length < 3) continue;

                accounts.Add(new Account
                {
                    AccountId = int.Parse(parts[0]),
                    FirstName = parts[1],
                    LastName = parts[2],
                    DateCreated = DateTime.UtcNow,
                    Deleted = false,
                    DateDeleted = null
                });
            }

            using var transaction = await db.Database.BeginTransactionAsync();
            await db.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [Accounts] ON");
            db.Accounts.AddRange(accounts);
            await db.SaveChangesAsync();
            await db.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [Accounts] OFF");
            await transaction.CommitAsync();
        }
    }
}
