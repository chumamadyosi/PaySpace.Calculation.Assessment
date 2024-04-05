using Dapper;
using Infrastructure.Data.Entities.TaxContext;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace PaySpace.Calculation.Infrastructure.Data.Repository.TaxRates
{
    public class TaxRateRepository : ITaxRateRepository
    {
        private readonly string _connectionString;


        public TaxRateRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<TaxRate>> GetTaxRateByCountryIdAsync(int countryId)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                var query = @"SELECT rate FROM TaxRates WHERE fkCountryId = @CountryId";
                return await conn.QueryAsync<TaxRate>(query, new { CountryId = countryId });
            }
        }
    }
}
