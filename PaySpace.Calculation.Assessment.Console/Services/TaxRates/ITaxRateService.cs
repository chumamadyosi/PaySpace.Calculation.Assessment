using Infrastructure.Data.Entities.TaxContext;
using PaySpace.Calculation.Infrastructure.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaySpace.Calculation.Assessment.Console.Services.TaxRates
{
    public interface ITaxRateService
    {
        Task<IEnumerable<TaxResponsePayload>> GetTaxRateByCountryIdAsync(int countryId);
    }

}

