using ECAManager.DataAccess.Interfaces;
using ECAManager.DataAccess.Repositories;
using ECAManager.Services.Interfaces;
using ECAManager.Services.Services;

namespace ECAManager.WebApi.StartUp
{
    public static class DependencyInjectionService
    {
        public static IServiceCollection DependencyInjectionSetup(this IServiceCollection services)
        {
            services.AddScoped<IAccountRepository, AccountRepository>();
            services.AddScoped<IMeterReadingsRepository, MeterReadingsRepository>();

            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<IMeterReadingProcessorService, MeterReadingProcessorService>();
            services.AddScoped<IMeterReadingService, MeterReadingService>();

            return services;
        }
    }
}
