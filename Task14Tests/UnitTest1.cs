using System;
using Xunit;
using Task14;

namespace Task14Tests
{
    public class IntegralTests
    {
        [Fact]
        public void DefiniteIntegral_ShouldCalculateCorrectly()
        {
            var X = (double x) => x;
            var SIN = (double x) => Math.Sin(x);

            Assert.Equal(0, DefiniteIntegral.Solve(-1, 1, X, 1e-4, 2), 4);
            
            Assert.Equal(0, DefiniteIntegral.Solve(-1, 1, SIN, 1e-5, 4), 4);
            
            Assert.Equal(12.5, DefiniteIntegral.Solve(0, 5, X, 1e-6, 8), 5);
        }
    }
}