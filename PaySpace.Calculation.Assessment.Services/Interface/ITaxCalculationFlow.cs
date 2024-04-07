using PaySpace.Calculation.Infrastructure.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaySpace.Calculation.Assessment.Services.Interface
{
    public interface ITaxCalculationFlow : ITaxCalculation, IGetTaxRequiredProperties
    {
        public Task<TaxCalculationModel> GetTaxProperties(TaxPayload payload);
        Task<(decimal net, decimal tax)> CalculateTax(TaxCalculationModel rate);
    }
}
