using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaySpace.Calculation.Infrastructure.Data.Models
{
    public class TaxPayload
    {
        public int CountryId { get; set; }
        public string TaxMethod { get; set; }
        public decimal Income { get; set; }
    }
}
