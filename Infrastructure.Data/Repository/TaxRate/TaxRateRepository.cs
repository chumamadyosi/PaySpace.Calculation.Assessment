using Dapper;
using Infrastructure.Data.Entities.TaxContext;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Data;
using PaySpace.Calculation.Infrastructure.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace PaySpace.Calculation.Infrastructure.Data.Repository.TaxRates
{
    public class TaxRateRepository : ITaxRateRepository
    {
        private readonly string _connectionString;

        public TaxRateRepository(TaxDbContext context)
        {
            _connectionString = context.Database.GetDbConnection().ConnectionString;
        }


        public async Task<TaxCalculationModel> GetTaxRateByCountryIdAsync(int countryId)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                var query = @"SELECT rate FROM TaxRates WHERE fkCountryId = @CountryId";
                return await conn.QueryFirstOrDefaultAsync<TaxCalculationModel>(query, new { CountryId = countryId });
            }
        }

        public async Task<TaxCalculationModel> GetFlatThresholdAndTaxRateByCountryIdAsync(int countryId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                var parameters = new DynamicParameters();
                parameters.Add("@CountryId", countryId);

                var result = await connection.QueryFirstOrDefaultAsync<TaxCalculationModel>(
                    "GetFlatThresholdAndTaxRateByCountryId",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return result; // Return the flat rate and minimum threshold
            }
        }

    }
}
