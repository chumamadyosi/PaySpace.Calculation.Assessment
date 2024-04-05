using Infrastructure.Data.Entities.TaxContext;
using Infrastructure.Data.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Json;
using System;

public class TaxDbContext : DbContext
{
    public TaxDbContext() { } 
    public TaxDbContext(DbContextOptions<TaxDbContext> options) : base(options)
    {
    }
    public DbSet<TaxRate> TaxRates { get; set; }
    public DbSet<TaxCalculation> TaxCalculations { get; set; }
    public DbSet<TaxBracketLine> TaxBracketLines { get; set; }
    public DbSet<TaxBracket> TaxBrackets { get; set; }
    public DbSet<Country> Countries { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            try
            {
                IConfigurationRoot configuration = new ConfigurationBuilder()
                    .AddJsonFile("appsettings.json")
                    .Build();

                string connectionString = configuration.GetConnectionString("DefaultConnection");
                optionsBuilder.UseSqlServer(connectionString);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading appsettings.json: {ex.Message}");
            }
        }
    }

}
