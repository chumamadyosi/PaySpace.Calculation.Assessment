using Moq;
using PaySpace.Calculation.Assessment.Services.Strategy.ProgressiveTax;
using PaySpace.Calculation.Infrastructure.Data.Models;
using PaySpace.Calculation.Infrastructure.Data.Repository.TaxBracketLines;

namespace PaySpace.Calculation.Assessment.Test
{

        public class ProgressiveTaxCalculationTests
        {
            private ProgressiveTaxCalculationStrategy _strategy;
            private Mock<ITaxBracketLineRepository> _taxBracketLineRepositoryMock;

            [SetUp]
            public void Setup()
            {
                _taxBracketLineRepositoryMock = new Mock<ITaxBracketLineRepository>();
                _strategy = new ProgressiveTaxCalculationStrategy(_taxBracketLineRepositoryMock.Object);
            }

            [Test]
            public async Task CalculateTax_IncomeWithinBracket_ReturnsCorrectValues()
            {
                // Arrange
                var rate = new TaxCalculationModel
                {
                    LowerLimit = 1000,
                    UpperLimit = 2000,
                    Rate = 20,
                    Income = 1500
                };
                var expectedTax = 300; // 1500 * (20 / 100) = 300
                var expectedNetPay = 1200; // 1500 - 300 = 1200

                // Act
                var result = await _strategy.CalculateTax(rate);

                // Assert
                Assert.AreEqual((expectedNetPay, expectedTax), result);
            }

            [Test]
            public async Task CalculateTax_IncomeBelowBracket_ReturnsZeroTax()
            {
                // Arrange
                var rate = new TaxCalculationModel
                {
                    LowerLimit = 1000,
                    UpperLimit = 2000,
                    Rate = 20,
                    Income = 800
                };
                var expectedTax = 0; // No tax applicable
                var expectedNetPay = 800; // Income remains unchanged

                // Act
                var result = await _strategy.CalculateTax(rate);

                // Assert
                Assert.AreEqual((expectedNetPay, expectedTax), result);
            }

        }
    }


