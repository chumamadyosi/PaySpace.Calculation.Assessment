using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PaySpace.Calculation.Assessment.Console.Interface;
using PaySpace.Calculation.Infrastructure.Data.Models;
using PaySpace.Calculation.Infrastructure.Data.Repository.TaxBracketLines;

namespace PaySpace.Calculation.Assessment.Console.Strategy.ProgressiveTax
{
    public class ProgressiveTaxCalculationStrategy : ITaxCalculationFlow
    {
        private readonly ITaxBracketLineRepository _taxBracketLineRepository;
        public ProgressiveTaxCalculationStrategy(ITaxBracketLineRepository taxBracketLineRepository)
        {
           _taxBracketLineRepository = taxBracketLineRepository;
        }


        public Task<(decimal net, decimal tax)> CalculateTax(IEnumerable<TaxResponsePayload> rates)
        {       
            decimal tax = 0;
            decimal netPay = 0;

            foreach (var rate in rates)
            {
                if (rate.Income > rate.LowerLimit && rate.Income < rate.UpperLimit)
                {
                    tax = rate.Income * (rate.Rate / 100);
                    netPay = rate.Income - tax;
                    // Once tax calculation is done, exit the loop
                    break;
                }
            }
            return Task.FromResult((netPay, tax));
        }

        public Task<(decimal net, decimal tax)> CalculateTax(TaxResponsePayload rate)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<TaxResponsePayload>> GetTaxProperties(TaxPayload payload)
        {
            return await _taxBracketLineRepository.GetTaxBracketLinesWithBracketsByCountryIdAsync(payload.CountryId);
        }

      
    }
}
