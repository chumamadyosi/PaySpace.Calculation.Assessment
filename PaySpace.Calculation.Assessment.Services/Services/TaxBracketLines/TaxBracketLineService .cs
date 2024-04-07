using Infrastructure.Data.Models;
using PaySpace.Calculation.Infrastructure.Data.Models;
using PaySpace.Calculation.Infrastructure.Data.Repository.TaxBracketLines;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaySpace.Calculation.Assessment.Services.TaxBracketLines
{
    public class TaxBracketLineService : ITaxBracketLineService
    {
        private readonly ITaxBracketLineRepository _repository;

        public TaxBracketLineService(ITaxBracketLineRepository repository)
        {
            _repository = repository;
        }

        public async Task<TaxCalculationModel> GetTaxBracketLinesByCountryIdAsync(int countryId, decimal income)
        {
            return await _repository.GetTaxBracketLinesWithBracketsByCountryIdAsync(countryId,income);
        }
    }

}
