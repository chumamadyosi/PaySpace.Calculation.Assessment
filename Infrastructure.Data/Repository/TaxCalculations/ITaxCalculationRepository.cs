using Infrastructure.Data.Entities.TaxContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace PaySpace.Calculation.Infrastructure.Data.Repository.TaxCalculations
{
    public interface ITaxCalculationRepository
    {
        Task<IEnumerable<TaxCalculation>> GetUnauditedTaxCalculationsAsync();
        Task<IEnumerable<TaxCalculation>> GetUnCalculatedTaxCalculationsAsync();
        Task UpdateTaxCalculationAsync(int taxCalculationId, decimal calculatedTax, decimal netPay);
    }
}
