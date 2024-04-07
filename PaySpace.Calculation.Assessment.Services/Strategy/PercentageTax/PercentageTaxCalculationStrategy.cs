using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Azure;
using Infrastructure.Data.Entities.TaxContext;
using PaySpace.Calculation.Assessment.Services.Interface;
using PaySpace.Calculation.Assessment.Console.Services.TaxRates;
using PaySpace.Calculation.Infrastructure.Data.Models;


namespace PaySpace.Calculation.Assessment.Services.Strategy.PercentageTax
{
    public class PercentageTaxCalculationStrategy : ITaxCalculationFlow
    {
        private readonly ITaxRateService _taxRateService;
        public PercentageTaxCalculationStrategy(ITaxRateService taxRateService)
        {
            _taxRateService = taxRateService;
        }

        public Task<(decimal net, decimal tax)> CalculateTax(TaxCalculationModel rate)
        {
            try
            {
                var income = rate.Income; 

                var tax = income * (rate.Rate / 100);
                var netPay = income - tax;

                return Task.FromResult((netPay, tax));

            }
            catch (Exception ex)
            {
                //Console.WriteLine($"An error occurred while calculating tax: {ex.Message}");
                throw; // Rethrow the exception or handle it as needed
            }
        }
        public async Task<TaxCalculationModel> GetTaxProperties(TaxPayload payload)
        {
            return await _taxRateService.GetTaxRateByCountryIdAsync(payload.CountryId);
        }
    }
}
