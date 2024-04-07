using Infrastructure.Data.Entities.TaxContext;
using PaySpace.Calculation.Infrastructure.Data.Repository.TaxCalculations;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

public class TaxCalculationRepository : ITaxCalculationRepository
{

    private readonly string _connectionString;

    public TaxCalculationRepository(TaxDbContext context)
    {
        _connectionString = context.Database.GetDbConnection().ConnectionString;
    }

    public async Task<IEnumerable<TaxCalculation>> GetUnCalculatedTaxCalculationsAsync()
    {
        using (var conn = new SqlConnection(_connectionString))
        {
            await conn.OpenAsync();
            var query = "SELECT * FROM TaxCalculations WHERE IsCalculated = 0";
            return await conn.QueryAsync<TaxCalculation>(query);
        }
    }

    public async Task<IEnumerable<TaxCalculation>> GetUnauditedTaxCalculationsAsync()
    {
        using (var conn = new SqlConnection(_connectionString))
        {
            await conn.OpenAsync();
            var query = "SELECT * FROM TaxCalculations WHERE IsAudited = 0";
            return await conn.QueryAsync<TaxCalculation>(query);
        }
    }

    public async Task UpdateTaxCalculationAsync(int taxCalculationId, decimal calculatedTax, decimal netPay)
    {
        using (var conn = new SqlConnection(_connectionString))
        {
            await conn.OpenAsync();
            var query = @"
                UPDATE TaxCalculations 
                SET CalculatedTax = @calculatedTax, NetPay = @netPay, IsCalculated = 1 
                WHERE PkTaxCalculationId = @taxCalculationId";
            await conn.ExecuteAsync(query, new { calculatedTax, netPay, taxCalculationId });
        }
    }


}

