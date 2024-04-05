using PaySpace.Calculation.Assessment.Console.Models;
using PaySpace.Calculation.Infrastructure.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaySpace.Calculation.Assessment.Console.Interface
{
    public interface IGetTaxRequiredProperties
    {
        public Task<IEnumerable<TaxResponsePayload>> GetTaxProperties(TaxPayload payload);
    }
}
