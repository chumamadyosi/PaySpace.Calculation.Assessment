using Infrastructure.Data;
using PaySpace.Calculation.Infrastructure.Data.Repository.Contries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaySpace.Calculation.Assessment.Console.Services.Countries
{
    public class CountryService : ICountryService
    {
        private readonly ICountryRepository _repository;

        public CountryService(ICountryRepository repository)
        {
            _repository = repository;
        }

        public async Task<Country> GetCountryByIdAsync(int id)
        {
            return await _repository.GetCountryById(id);
        }
    }

}
