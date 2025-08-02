using ECAManager.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace ECAManager.WebApi.StartUp
{
    public static class DatabaseConfigurationService
    {
        public static IServiceCollection DatabaseSetup(this IServiceCollection services, ConfigurationManager configurationManager)
        {
            services.AddDbContext<EcaDbContext>(options =>
            options.UseSqlServer(configurationManager.GetConnectionString("DefaultConnection")));
            //options.UseSqlServer(configurationManager.GetConnectionString("Default"), b => b.MigrationsAssembly("BookClub.WebApi")));

            // services.AddDatabaseDeveloperPageExceptionFilter();

            return services;
        }
    }
}
