using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PaySpace.Calculation.Assessment.Console.Services;
using PaySpace.Calculation.Assessment.Services.TaxCalculations;
using PaySpace.Calculation.Assessment.Services.TaxBracketLines;
using PaySpace.Calculation.Assessment.Console.Services.TaxRates;
using PaySpace.Calculation.Assessment.Services.Countries;
using PaySpace.Calculation.Assessment.Services.Interface;
using PaySpace.Calculation.Assessment.Services.Strategy;
using PaySpace.Calculation.Assessment.Services.Strategy.FlatTax;
using PaySpace.Calculation.Assessment.Services.Strategy.ProgressiveTax;
using PaySpace.Calculation.Infrastructure.Data.Repository.Contries;
using PaySpace.Calculation.Infrastructure.Data.Repository.TaxBracketLines;
using PaySpace.Calculation.Infrastructure.Data.Repository.TaxCalculations;
using PaySpace.Calculation.Infrastructure.Data.Repository.TaxRates;
using Microsoft.Extensions.Logging;
using PaySpace.Calculation.Assessment.Services;

namespace PaySpace.Calculation.Assessment.ConsoleApp
{
    class Program
    {
        private static IServiceProvider _serviceProvider;

        private static void RegisterServices(IServiceCollection services)
        {
            services.AddTransient<ITaxRateRepository, TaxRateRepository>();
            services.AddTransient<ITaxCalculationRepository, TaxCalculationRepository>();
            services.AddTransient<ITaxBracketLineRepository, TaxBracketLineRepository>();
            services.AddTransient<ICountryRepository, CountryRepository>();
            services.AddTransient<TaxCalculationStrategyFactory>(); // Add this line

            services.AddTransient<ITaxRateService, TaxRateService>();
            services.AddTransient<ITaxCalculationService, TaxCalculationService>();
            services.AddTransient<ITaxBracketLineService, TaxBracketLineService>();
            services.AddTransient<ICountryService, CountryService>();

            // Register different tax calculation strategies as transient services
            services.AddTransient<ITaxCalculation, FlatTaxCalculationStrategy>();
            services.AddTransient<IGetTaxRequiredProperties, FlatTaxCalculationStrategy>();
            services.AddTransient<ITaxCalculation, ProgressiveTaxCalculationStrategy>();
            services.AddTransient<IGetTaxRequiredProperties, ProgressiveTaxCalculationStrategy>();

            // Add this line to register the ProcessTaxCalculationService
            services.AddTransient<ProcessTaxCalculationService>();
            // Register the IMemoryCache service
            services.AddMemoryCache();

            services.AddLogging(configure => configure.AddConsole());
            
        }

        private static IConfiguration GetConfiguration()
        {
            return new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();
        }

        private static DbContextOptions<TaxDbContext> GetDbContextOptions(IConfiguration configuration)
        {
            return new DbContextOptionsBuilder<TaxDbContext>()
                .UseSqlServer(configuration.GetConnectionString("DefaultConnection"))
                .Options;
        }

        private static TaxDbContext GetTaxDbContext(IConfiguration configuration)
        {
            return new TaxDbContext(GetDbContextOptions(configuration));
        }

        private static ProcessTaxCalculationService GetProcessTaxCalculationService(IServiceProvider serviceProvider)
        {
            return serviceProvider.GetRequiredService<ProcessTaxCalculationService>();
        }

        static async Task Main(string[] args)
        {
            // Create service collection
            var services = new ServiceCollection();

            // Add configuration
            var configuration = GetConfiguration();
            services.AddSingleton<IConfiguration>(configuration);

            // Register your services
            RegisterServices(services);

            // Add DbContext with connection string from configuration
            services.AddDbContext<TaxDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            // Build the service provider
            _serviceProvider = services.BuildServiceProvider();

            // Create the TaxDbContext using the options
            var dbContext = GetTaxDbContext(configuration);

            // Resolve the ProcessTaxCalculationService from the service provider
            var processTaxCalculationService = GetProcessTaxCalculationService(_serviceProvider);

            // Run the process
            await processTaxCalculationService.ProcessTaxCalculationsAsync();
        }
    }
}