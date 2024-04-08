using Moq;
using PaySpace.Calculation.Assessment.Console.Services.TaxRates;
using PaySpace.Calculation.Assessment.Services.Strategy.FlatTax;
using PaySpace.Calculation.Infrastructure.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaySpace.Calculation.Assessment.Test
{
    [TestFixture]
    public class FlatTaxCalculationTests
    {
        private Mock<ITaxRateService> _taxRateServiceMock;
        private FlatTaxCalculationStrategy _strategy;

        [SetUp]
        public void Setup()
        {
            _taxRateServiceMock = new Mock<ITaxRateService>();
            _strategy = new FlatTaxCalculationStrategy(_taxRateServiceMock.Object);
        }

        [Test]
        public async Task CalculateTax_IncomeAboveThreshold_ReturnsCorrectValues()
        {
            // Arrange
            var rate = new TaxCalculationModel
            {
                Rate = 20, 
                Income = 1000 
            };
            var expectedTax = 200; //todo
            var expectedNetPay = 800;//todo

            // Act
            var result = await _strategy.CalculateTax(rate);

            // Assert
            Assert.AreEqual((expectedNetPay, expectedTax), result);
        }

        [Test]
        public async Task CalculateTax_IncomeBelowThreshold_ReturnsZeroTax()
        {
            // Arrange
            var rate = new TaxCalculationModel
            {
                Rate = 20, 
                Income = 500 
            };
            var expectedTax = 0; 
            var expectedNetPay = 500; 

            // Act
            var result = await _strategy.CalculateTax(rate);

            // Assert
            Assert.AreEqual((expectedNetPay, expectedTax), result);
        }


    }
}
