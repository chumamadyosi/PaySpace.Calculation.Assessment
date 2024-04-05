using PaySpace.Calculation.Assessment.Console.Services.Countries;
using PaySpace.Calculation.Assessment.Console.Services.TaxCalculations;
using PaySpace.Calculation.Assessment.Console.Strategy;
using PaySpace.Calculation.Infrastructure.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PaySpace.Calculation.Assessment.Console.Services
{
    public class ProcessTaxCalculationService : IProcessTaxCalculationService
    {
        private readonly ITaxCalculationService _taxCalculation;
        private readonly ICountryService _countryService;
        private readonly TaxCalculationStrategyFactory _strategyFactory;

        public ProcessTaxCalculationService(ITaxCalculationService taxCalculation, ICountryService countryService, TaxCalculationStrategyFactory strategyFactory)
        {
            _taxCalculation = taxCalculation;
            _countryService = countryService;
            _strategyFactory = strategyFactory;
        }

        public async Task ProcessTaxCalculationsAsync()
        {
            try
            {
                var uCalculatedList = await _taxCalculation.GetUnCalculatedTaxCalculationsAsync();
                foreach (var taxItem in uCalculatedList)
                {
                    try
                    {
                        var country = await _countryService.GetCountryByIdAsync(taxItem.FkCountryId);
                        var payload = new TaxPayload
                        {
                            TaxMethod = country.TaxRegime,
                            Income = taxItem.Income,
                            CountryId = taxItem.FkCountryId
                        };
                        // Perform tax calculation logic here

                        // Create the appropriate tax calculation strategy using the factory
                        var taxCalculationStrategy = _strategyFactory.CreateTaxCalculationStrategy(payload.TaxMethod);

                        var response = await taxCalculationStrategy.GetTaxProperties(payload); //add income :todo
                       // response

                        // Calculate tax using the strategy
                        var calculatedTax = await taxCalculationStrategy.CalculateTax(response);

                        // Update the tax calculation record
                        await _taxCalculation.UpdateTaxCalculationAsync(taxItem.PkTaxCalculationId, calculatedTax.tax, calculatedTax.net);
                    }
                    catch (Exception ex)
                    {
                        // Log or handle the exception
                        // Console.WriteLine($"An error occurred while processing tax calculation for TaxItem with ID {taxItem.Id}: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                // Log or handle the exception
                // Console.WriteLine($"An error occurred while retrieving uncalculated tax calculations: {ex.Message}");
            }
        }

    }
}

