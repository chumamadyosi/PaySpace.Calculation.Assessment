using Infrastructure.Data.Entities.TaxContext;
using Microsoft.Extensions.Caching.Memory;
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
         private readonly IMemoryCache _cache;

        public TaxRateService(ITaxRateRepository taxRateRepository, IMemoryCache cache)
        {
            _repository = taxRateRepository;
            _cache = cache;
        }

        public async Task<TaxCalculationModel> GetFlatThresholdAndTaxRateByCountryIdAsync(int countryId)
        {
            return await _repository.GetFlatThresholdAndTaxRateByCountryIdAsync(countryId);
        }

        public async Task<TaxCalculationModel> GetTaxRateByCountryIdAsync(int countryId)
        {
            // Create a cache TaxCalculationModel for the country ID
            string cacheKey = $"TaxRate_{countryId}";

            if (_cache.TryGetValue(cacheKey, out TaxCalculationModel taxRate))
            {
                return taxRate;
            }

            taxRate = await _repository.GetTaxRateByCountryIdAsync(countryId);

            var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromHours(1));

            _cache.Set(cacheKey, taxRate, cacheEntryOptions);

            return taxRate;
        }
    }
}
