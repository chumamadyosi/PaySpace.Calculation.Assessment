using Infrastructure.Data.Entities.TaxContext;
using PaySpace.Calculation.Infrastructure.Data.Models;
using PaySpace.Calculation.Infrastructure.Data.Repository.TaxRates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaySpace.Calculation.Assessment.Console.Services.TaxRates
{
    public class TaxRateService : ITaxRateService
    {
        private readonly ITaxRateRepository _repository;

        public TaxRateService(ITaxRateRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<TaxResponsePayload>> GetTaxRateByCountryIdAsync(int countryId)
        {
            var taxRates = await _repository.GetTaxRateByCountryIdAsync(countryId);
            
            return TaxResponsePayload.AggregateTaxRates(taxRates);

        }
    }

}
