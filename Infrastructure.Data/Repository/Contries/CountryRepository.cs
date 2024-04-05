using Dapper;
using Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaySpace.Calculation.Infrastructure.Data.Repository.Contries
{
    public class CountryRepository : ICountryRepository
    {
            private readonly IDbConnection _connection;

            public CountryRepository(IDbConnection connection)
            {
                _connection = connection;
            }

            public async Task<Country> GetCountryById(int id)
            {
                string query = "SELECT * FROM Countries WHERE Id = @Id";
                return await _connection.QueryFirstOrDefaultAsync<Country>(query, new { Id = id });
            }
        }
}
