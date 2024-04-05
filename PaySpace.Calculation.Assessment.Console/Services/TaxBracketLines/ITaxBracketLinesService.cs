using Infrastructure.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaySpace.Calculation.Assessment.Console.Services.TaxBracketLines
{
    public interface ITaxBracketLineService
    {
        Task<IEnumerable<TaxBracketLine>> GetTaxBracketLinesByCountryIdAsync(int countryId);
    }
}
