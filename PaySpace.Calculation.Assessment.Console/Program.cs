using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PaySpace.Calculation.Assessment.Console.Services;
using PaySpace.Calculation.Assessment.Console.Services.TaxCalculations;
using PaySpace.Calculation.Infrastructure.Data.Repository.TaxBracketLines;
using PaySpace.Calculation.Infrastructure.Data.Repository.TaxCalculations;
using PaySpace.Calculation.Infrastructure.Data.Repository.TaxRates;
using PaySpace.Calculation.Infrastructure.Data.Repository.Contries;
using PaySpace.Calculation.Assessment.Console.Services.TaxRates;
using PaySpace.Calculation.Assessment.Console.Services.TaxBracketLines;
using PaySpace.Calculation.Assessment.Console.Services.Countries;
using PaySpace.Calculation.Assessment.Console.Interface;
using PaySpace.Calculation.Assessment.Console.Strategy.FlatTax;

namespace PaySpace.Calculation.Assessment.ConsoleApp
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // Create service collection
            var services = new ServiceCollection();

            // Add configuration
            var config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();
            services.AddSingleton<IConfiguration>(config);

            // Add your services
            services.AddTransient<ProcessTaxCalculationService>();
            services.AddTransient<ITaxRateRepository, TaxRateRepository>();
            services.AddTransient<ITaxCalculationRepository, TaxCalculationRepository>();
            services.AddTransient<ITaxBracketLineRepository, TaxBracketLineRepository>();
            services.AddTransient<ICountryRepository, CountryRepository>();

            services.AddTransient<ITaxRateService, TaxRateService>();
            services.AddTransient<ITaxCalculationService, TaxCalculationService>();
            services.AddTransient<ITaxBracketLineService, TaxBracketLineService>();
            services.AddTransient<ICountryService, CountryService>();

            services.AddTransient<ITaxCalculation, FlatTaxCalculationStrategy>();
            services.AddTransient<IGetTaxRequiredProperties, FlatTaxCalculationStrategy>();

            // Add DbContext with connection string from configuration
            services.AddDbContext<TaxDbContext>(options =>
                options.UseSqlServer(config.GetConnectionString("DefaultConnection")));

            // Build the service provider
            var serviceProvider = services.BuildServiceProvider();

            using (var scope = serviceProvider.CreateScope())
            {
                // Resolve the IConfiguration service from the service provider
                var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

                // Use the resolved IConfiguration to access the connection string
                var connectionString = configuration.GetConnectionString("DefaultConnection");

                // Now, you can create the DbContextOptions
                var dbContextOptions = new DbContextOptionsBuilder<TaxDbContext>()
                    .UseSqlServer(connectionString)
                    .Options;

                // Create the TaxDbContext using the options
                var dbContext = new TaxDbContext(dbContextOptions);

                // Resolve the ProcessTaxCalculationService from the service provider
                var processTaxCalculationService = scope.ServiceProvider.GetRequiredService<ProcessTaxCalculationService>();

                // Run the process
                await processTaxCalculationService.ProcessTaxCalculationsAsync();
            }
        }
    }
}
