using Infrastructure.Data.Models;
using PaySpace.Calculation.Infrastructure.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaySpace.Calculation.Assessment.Services.TaxBracketLines
{
    public interface ITaxBracketLineService
    {
        Task<TaxCalculationModel> GetTaxBracketLinesByCountryIdAsync(int countryId, decimal income);
    }
}
