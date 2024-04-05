using Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaySpace.Calculation.Assessment.Console.Services.Countries
{
    public interface ICountryService
    {
        Task<Country> GetCountryByIdAsync(int id);
    }

}
