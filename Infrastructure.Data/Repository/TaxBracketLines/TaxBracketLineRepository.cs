using Dapper;
using Infrastructure.Data.Entities.TaxContext;
using Infrastructure.Data.Models;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Data;
using PaySpace.Calculation.Infrastructure.Data.Models;

namespace PaySpace.Calculation.Infrastructure.Data.Repository.TaxBracketLines
{
    public class TaxBracketLineRepository : ITaxBracketLineRepository
    {
        private readonly string _connectionString;

        public TaxBracketLineRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<TaxResponsePayload>> GetTaxBracketLinesWithBracketsByCountryIdAsync(int countryId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                var parameters = new DynamicParameters();
                parameters.Add("@CountryId", countryId);

                // Execute the stored procedure using Dapper
                var results = await connection.QueryAsync<TaxResponsePayload>(
                    "GetTaxBracketLinesWithBracketsByCountryId",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return results; // Return the mapped TaxResponsePayload objects
            }
        }
    }

}
