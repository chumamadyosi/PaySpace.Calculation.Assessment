using Infrastructure.Data.Entities.TaxContext;
using PaySpace.Calculation.Infrastructure.Data.Models;

namespace PaySpace.Calculation.Infrastructure.Data.Repository.TaxRates
{
    public interface ITaxRateRepository
    {
        Task<TaxCalculationModel> GetTaxRateByCountryIdAsync(int countryId);
        Task<TaxCalculationModel> GetFlatThresholdAndTaxRateByCountryIdAsync(int countryId);
    }
}