using Xunit;
using Task11;

namespace Task11Tests
{
    public class CalculatorTests
    {
        [Fact]
        public void GeneratedCalculator_ShouldPerformCorrectMathOperations()
        {
            var generator = new CalculatorGenerator();

            var calculator = generator.Generate();

            Assert.NotNull(calculator);
            Assert.Equal(5, calculator.Add(2, 3));
            Assert.Equal(1, calculator.Minus(4, 3));
            Assert.Equal(6, calculator.Mul(2, 3));
            Assert.Equal(2, calculator.Div(6, 3));
        }
    }
}