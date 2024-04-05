using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PaySpace.Calculation.Assessment.Console.Interface;
using PaySpace.Calculation.Assessment.Console.Services.TaxRates;
using PaySpace.Calculation.Infrastructure.Data.Models;

namespace PaySpace.Calculation.Assessment.Console.Strategy.FlatTax
{
    public class FlatTaxCalculationStrategy : ITaxCalculationFlow
    {
        private readonly ITaxRateService _taxRateService;
        public FlatTaxCalculationStrategy(ITaxRateService taxRateService)
        {
            _taxRateService = taxRateService;
        }
        public Task<(decimal net, decimal tax)> CalculateTax(IEnumerable<TaxResponsePayload> rates)
        {
            throw new NotImplementedException();
        }

        public Task<(decimal net, decimal tax)> CalculateTax(TaxResponsePayload rate)
        {
            var flatRateValue = rate.Rate;
            var minimumThreshold = rate.Rate;

            decimal tax, netPay;

            if (rate.Income > minimumThreshold)
            {
                tax = flatRateValue;
                netPay = rate.Income - tax;
            }
            else
            {
                tax = 0m;
                netPay = rate.Income;
            }

            return Task.FromResult((netPay, tax));
        }

        public async Task<IEnumerable<TaxResponsePayload>> GetTaxProperties(TaxPayload payload)
        {
            return await _taxRateService.GetTaxRateByCountryIdAsync(payload.CountryId);
        }
    }
}
