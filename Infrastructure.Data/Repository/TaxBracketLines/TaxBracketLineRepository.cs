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
using Microsoft.EntityFrameworkCore;

namespace PaySpace.Calculation.Infrastructure.Data.Repository.TaxBracketLines
{
    public class TaxBracketLineRepository : ITaxBracketLineRepository
    {
        private readonly string _connectionString;

        public TaxBracketLineRepository(TaxDbContext context)
        {
            _connectionString = context.Database.GetDbConnection().ConnectionString;
        }

        public async Task<TaxCalculationModel> GetTaxBracketLinesWithBracketsByCountryIdAsync(int countryId, decimal Income)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                var parameters = new DynamicParameters();
                parameters.Add("@CountryId", countryId);
                parameters.Add("@Income", Income);

                // Execute the stored procedure using Dapper
                var results = await connection.QueryAsync<TaxCalculationModel>(
                    "GetTaxBracketLinesByCountryIdAndIncome",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                if (results != null && results.Any())
                {
                    return results.FirstOrDefault();
                }
                return null;
            }
        }
    }

}
