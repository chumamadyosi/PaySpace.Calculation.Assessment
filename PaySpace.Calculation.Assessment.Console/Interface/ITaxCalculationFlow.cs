using PaySpace.Calculation.Infrastructure.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaySpace.Calculation.Assessment.Console.Interface
{
    public interface ITaxCalculationFlow : ITaxCalculation, IGetTaxRequiredProperties
    {
        public Task<IEnumerable<TaxResponsePayload>> GetTaxProperties(TaxPayload payload);
        Task<(decimal net, decimal tax)> CalculateTax(IEnumerable<TaxResponsePayload> rates);
        Task<(decimal net, decimal tax)> CalculateTax(TaxResponsePayload rate);
    }
}
