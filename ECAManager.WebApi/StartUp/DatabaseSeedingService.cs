using ECAManager.DataAccess;
using ECAManager.DataAccess.SeedData;

namespace ECAManager.WebApi.StartUp
{
    public static class DatabaseSeedingService
    {

        public async static Task<WebApplication> SeedDatabase(this WebApplication app)
        {
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<EcaDbContext>();
                await DatabaseSeeder.SeedAccountsAsync(db);
            }

            return app;
        }
    }
}
