using PaySpace.Calculation.Assessment.Console.Services.TaxRates;
using PaySpace.Calculation.Assessment.Services.Strategy.FlatTax;
using PaySpace.Calculation.Assessment.Services.Strategy.PercentageTax;
using PaySpace.Calculation.Assessment.Services.Strategy.ProgressiveTax;
using PaySpace.Calculation.Infrastructure.Data.Repository.TaxBracketLines;
using System;
using PaySpace.Calculation.Assessment.Services.Interface;

namespace PaySpace.Calculation.Assessment.Services.Strategy
{
    public class TaxCalculationStrategyFactory
    {
        private readonly ITaxRateService _taxRateService;
        private readonly ITaxBracketLineRepository _taxBracketLineRepository;

        public TaxCalculationStrategyFactory(ITaxRateService taxRateService, ITaxBracketLineRepository taxBracketLineRepository)
        {
            _taxRateService = taxRateService;
            _taxBracketLineRepository = taxBracketLineRepository;
        }

        public ITaxCalculationFlow CreateTaxCalculationStrategy(string taxMethod)
        {
            switch (taxMethod)
            {
                case "FLAT":
                    return new FlatTaxCalculationStrategy(_taxRateService);
                case "PERC":
                    return new PercentageTaxCalculationStrategy(_taxRateService);
                case "PROG":
                    return new ProgressiveTaxCalculationStrategy(_taxBracketLineRepository);
                default:
                    throw new ArgumentException("Invalid tax method");
            }
        }
    }
}
