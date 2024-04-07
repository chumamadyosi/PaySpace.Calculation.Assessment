using Infrastructure.Data.Entities.TaxContext;
using Infrastructure.Data.Models;
using PaySpace.Calculation.Infrastructure.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaySpace.Calculation.Infrastructure.Data.Repository.TaxBracketLines
{
    public interface ITaxBracketLineRepository
    {
        Task<TaxCalculationModel> GetTaxBracketLinesWithBracketsByCountryIdAsync(int countryId ,decimal Income);
    }
}

