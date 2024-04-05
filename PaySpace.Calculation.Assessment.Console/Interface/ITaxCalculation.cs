
using PaySpace.Calculation.Infrastructure.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaySpace.Calculation.Assessment.Console.Interface
{
    public interface ITaxCalculation
    {
        Task<(decimal net, decimal tax)> CalculateTax(IEnumerable<TaxResponsePayload> rates);
    }
}
