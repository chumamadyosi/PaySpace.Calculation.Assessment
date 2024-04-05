using PaySpace.Calculation.Assessment.Console.Interface;
using PaySpace.Calculation.Assessment.Console.Strategy.FlatTax;
using PaySpace.Calculation.Assessment.Console.Strategy.PercentageTax;
using PaySpace.Calculation.Assessment.Console.Strategy.ProgressiveTax;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaySpace.Calculation.Assessment.Console.Strategy
{
    public class TaxCalculationStrategyFactory
    {
        public ITaxCalculationFlow CreateTaxCalculationStrategy(string taxMethod)
        {
            switch (taxMethod)
            {
                case "FLAT":
                    return new FlatTaxCalculationStrategy();
                case "PERC":
                    return new PercentageTaxCalculationStrategy();
                case "PROG":
                    return new ProgressiveTaxCalculationStrategy();
                default:
                    throw new ArgumentException("Invalid tax method");
            }
        }
    }

}
