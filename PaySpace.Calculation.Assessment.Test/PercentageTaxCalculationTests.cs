using Moq;
using PaySpace.Calculation.Assessment.Console.Services.TaxRates;
using PaySpace.Calculation.Assessment.Services.Strategy.PercentageTax;
using PaySpace.Calculation.Infrastructure.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaySpace.Calculation.Assessment.Test
{
    [TestFixture]
    public class PercentageTaxCalculationTests
    {
        private Mock<ITaxRateService> _taxRateServiceMock;
        private PercentageTaxCalculationStrategy _strategy;

        [SetUp]
        public void Setup()
        {
            _taxRateServiceMock = new Mock<ITaxRateService>();
            _strategy = new PercentageTaxCalculationStrategy(_taxRateServiceMock.Object);
        }

        [Test]
        public async Task CalculateTax_ReturnsCorrectValues()
        {
            // Arrange
            var rate = new TaxCalculationModel
            {
                Rate = 20, // Example tax rate: 20%
                Income = 1000 // Example income
            };
            var expectedTax = 200; // Expected tax: 20% of 1000
            var expectedNetPay = 800; // Expected net pay: 1000 - 200

            // Act
            var result = await _strategy.CalculateTax(rate);

            // Assert
            Assert.AreEqual((expectedNetPay, expectedTax), result);
        }
        [Test]
        public async Task CalculateTax_ReturnsZeroTaxForZeroIncome()
        {
            // Arrange
            var rate = new TaxCalculationModel
            {
                Rate = 20, // Example tax rate: 20%
                Income = 0 // Zero income
            };

            // Act
            var result = await _strategy.CalculateTax(rate);

            // Assert
            Assert.AreEqual((0, 0), result); // Expect zero tax and net pay for zero income
        }

        [Test]
        public async Task CalculateTax_ReturnsCorrectValuesForNegativeIncome()
        {
            // Arrange
            var rate = new TaxCalculationModel
            {
                Rate = 20, // Example tax rate: 20%
                Income = -1000 // Negative income
            };
            var expectedTax = -200; // Expected tax: 20% of -1000
            var expectedNetPay = -800; // Expected net pay: -1000 - (-200)

            // Act
            var result = await _strategy.CalculateTax(rate);

            // Assert
            Assert.AreEqual((expectedNetPay, expectedTax), result); // Expect calculated tax and net pay for negative income
        }

        [Test]
        public async Task CalculateTax_ReturnsZeroTaxForNegativeRate()
        {
            // Arrange
            var rate = new TaxCalculationModel
            {
                Rate = -20, // Negative tax rate
                Income = 1000 // Example income
            };

            // Act
            var result = await _strategy.CalculateTax(rate);

            // Assert
            Assert.AreEqual((1000, 0), result); // Expect zero tax for negative tax rate
        }

    
    }
}
