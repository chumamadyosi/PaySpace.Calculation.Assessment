using Infrastructure.Data.Entities.TaxContext;
using Moq;
using PaySpace.Calculation.Assessment.Services.TaxCalculations;
using PaySpace.Calculation.Infrastructure.Data.Repository.TaxCalculations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaySpace.Calculation.Assessment.Test
{
  
        [TestFixture]
        public class TaxCalculationServiceTests
        {
            private Mock<ITaxCalculationRepository> _repositoryMock;
            private TaxCalculationService _service;

            [SetUp]
            public void Setup()
            {
                _repositoryMock = new Mock<ITaxCalculationRepository>();
                _service = new TaxCalculationService(_repositoryMock.Object);
            }

            [Test]
            public async Task GetUnauditedTaxCalculationsAsync_ReturnsTaxCalculations()
            {
                // Arrange
                var expectedTaxCalculations = new List<TaxCalculation> { new TaxCalculation(), new TaxCalculation() };
                _repositoryMock.Setup(repo => repo.GetUnauditedTaxCalculationsAsync()).ReturnsAsync(expectedTaxCalculations);

                // Act
                var result = await _service.GetUnauditedTaxCalculationsAsync();

                // Assert
                Assert.IsNotNull(result);
                Assert.AreEqual(expectedTaxCalculations, result);
            }

            [Test]
            public async Task GetUnCalculatedTaxCalculationsAsync_ReturnsTaxCalculations()
            {
                // Arrange
                var expectedTaxCalculations = new List<TaxCalculation> { new TaxCalculation(), new TaxCalculation() };
                _repositoryMock.Setup(repo => repo.GetUnCalculatedTaxCalculationsAsync()).ReturnsAsync(expectedTaxCalculations);

                // Act
                var result = await _service.GetUnCalculatedTaxCalculationsAsync();

                // Assert
                Assert.IsNotNull(result);
                Assert.AreEqual(expectedTaxCalculations, result);
            }

            [Test]
            public async Task UpdateTaxCalculationAsync_CallsRepositoryMethod()
            {
                // Arrange
                int taxCalculationId = 1;
                decimal calculatedTax = 100;
                decimal netPay = 90;

                // Act
                await _service.UpdateTaxCalculationAsync(taxCalculationId, calculatedTax, netPay);

                // Assert
                _repositoryMock.Verify(repo => repo.UpdateTaxCalculationAsync(taxCalculationId, calculatedTax, netPay), Times.Once);
            }
        }
    }

