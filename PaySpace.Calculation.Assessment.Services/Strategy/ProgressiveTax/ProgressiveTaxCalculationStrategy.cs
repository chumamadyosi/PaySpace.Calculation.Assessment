using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PaySpace.Calculation.Assessment.Services.Interface;
using PaySpace.Calculation.Infrastructure.Data.Models;
using PaySpace.Calculation.Infrastructure.Data.Repository.TaxBracketLines;

namespace PaySpace.Calculation.Assessment.Services.Strategy.ProgressiveTax
{
    public class ProgressiveTaxCalculationStrategy : ITaxCalculationFlow
    {
        private readonly ITaxBracketLineRepository _taxBracketLineRepository;
        public ProgressiveTaxCalculationStrategy(ITaxBracketLineRepository taxBracketLineRepository)
        {
            _taxBracketLineRepository = taxBracketLineRepository;
        }


        public Task<(decimal net, decimal tax)> CalculateTax(TaxCalculationModel rate)
        {
            decimal tax = 0;
            decimal netPay = 0;


            if (rate.Income > rate.LowerLimit && rate.Income < rate.UpperLimit)
            {
                tax = rate.Income * (rate.Rate / 100);
                netPay = rate.Income - tax;
            }

            return Task.FromResult((netPay, tax));
        }

        public async Task<TaxCalculationModel> GetTaxProperties(TaxPayload payload)
        {
            return await _taxBracketLineRepository.GetTaxBracketLinesWithBracketsByCountryIdAsync(payload.CountryId, payload.Income);
        }


    }
}
