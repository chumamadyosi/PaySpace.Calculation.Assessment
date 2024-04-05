using Infrastructure.Data.Entities.TaxContext;
using PaySpace.Calculation.Infrastructure.Data.Repository.TaxCalculations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaySpace.Calculation.Assessment.Console.Services.TaxCalculations
{
    public class TaxCalculationService : ITaxCalculationService
    {
        private readonly ITaxCalculationRepository _repository;

        public TaxCalculationService(ITaxCalculationRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<TaxCalculation>> GetUnauditedTaxCalculationsAsync()
        {
            return await _repository.GetUnauditedTaxCalculationsAsync();
        }

        public async Task<IEnumerable<TaxCalculation>> GetUnCalculatedTaxCalculationsAsync()
        {
            return await _repository.GetUnCalculatedTaxCalculationsAsync();
        }

        public async Task UpdateTaxCalculationAsync(int taxCalculationId, decimal calculatedTax, decimal netPay)
        {
            await _repository.UpdateTaxCalculationAsync(taxCalculationId, calculatedTax, netPay);
        }
    }

}
