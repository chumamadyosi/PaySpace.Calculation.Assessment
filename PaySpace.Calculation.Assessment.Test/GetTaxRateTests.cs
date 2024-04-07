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
    internal class GetTaxRateTests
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
        public async Task GetFlatAndThreshholdTax_ReturnsTaxPropertiesFromService()
        {
            // Arrange
            var payload = new TaxPayload { CountryId = 3 };

            // Mock the behavior of the tax rate service
            var expectedTaxProperties = new TaxCalculationModel { Rate = 20, RateCode = "FLATRATE" };
            _taxRateServiceMock.Setup(service => service.GetFlatThresholdAndTaxRateByCountryIdAsync(payload.CountryId)).ReturnsAsync(expectedTaxProperties);

            // Act
            var result = await _strategy.GetTaxProperties(payload);

            // Assert
            Assert.AreEqual(expectedTaxProperties, result);
        }
        [Test]
        public async Task GetTaxRateByCounty_ReturnsTaxPropertiesFromService()
        {
            // Arrange
            var payload = new TaxPayload { CountryId = 1 }; // Example payload

            // Mock the behavior of the tax rate service
            var expectedTaxProperties = new TaxCalculationModel { Rate = 20 }; // Example tax properties
            _taxRateServiceMock.Setup(service => service.GetTaxRateByCountryIdAsync(payload.CountryId)).ReturnsAsync(expectedTaxProperties);

            // Act
            var result = await _strategy.GetTaxProperties(payload);

            // Assert
            Assert.AreEqual(expectedTaxProperties, result);
        }

    }
}
