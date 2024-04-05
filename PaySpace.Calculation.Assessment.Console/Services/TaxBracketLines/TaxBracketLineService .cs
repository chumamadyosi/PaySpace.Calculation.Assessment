using Infrastructure.Data.Models;
using PaySpace.Calculation.Infrastructure.Data.Repository.TaxBracketLines;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaySpace.Calculation.Assessment.Console.Services.TaxBracketLines
{
    public class TaxBracketLineService : ITaxBracketLineService
    {
        private readonly ITaxBracketLineRepository _repository;

        public TaxBracketLineService(ITaxBracketLineRepository repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<TaxBracketLine>> GetTaxBracketLinesByCountryIdAsync(int countryId)
        {
            throw new NotImplementedException();
        }

        //public async Task<IEnumerable<TaxBracketLine>> GetTaxBracketLinesByCountryIdAsync(int countryId)
        //{
        //    return await _repository.GetTaxBracketLinesWithBracketsByCountryIdAsync(countryId);
        //}
    }

}
