using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaySpace.Calculation.Infrastructure.Data.Models
{
    public class TaxCalculationModel
    {
        // Fields specific to tax methods
        public decimal? LowerLimit { get; set; }
        public decimal? UpperLimit { get; set; }
        public decimal Rate { get; set; }
        public string RateCode { get; set; }
        public decimal CalculatedTax { get; set; }
        public decimal NetPay { get; set; }
        public decimal Income { get; set; }
        public decimal? FlatRate { get; set; }
        public decimal? MinimumThreshold { get; set; }

    }
}
