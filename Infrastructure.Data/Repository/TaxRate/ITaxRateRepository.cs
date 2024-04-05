using Infrastructure.Data.Entities.TaxContext;

namespace PaySpace.Calculation.Infrastructure.Data.Repository.TaxRates
{
    public interface ITaxRateRepository
    {
        Task<IEnumerable<TaxRate>> GetTaxRateByCountryIdAsync(int countryId);
    }
}