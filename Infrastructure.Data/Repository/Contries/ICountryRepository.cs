using Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaySpace.Calculation.Infrastructure.Data.Repository.Contries
{
    public interface ICountryRepository
    {
        Task<Country> GetCountryById(int id);
    }
}
