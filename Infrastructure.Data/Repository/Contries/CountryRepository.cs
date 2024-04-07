using Dapper;
using Infrastructure.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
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
        private readonly string _connectionString;

        public CountryRepository(TaxDbContext context)
        {
            _connectionString = context.Database.GetDbConnection().ConnectionString;
        }


        public async Task<Country> GetCountryById(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                string query = "SELECT * FROM Countries WHERE PkCountryId = @Id";
                return await conn.QueryFirstOrDefaultAsync<Country>(query, new { Id = id });
            }
        }
    }
}
