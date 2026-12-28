using Xunit;

namespace Calc.Tests;

public class CalculatorTests
{
    [Fact]
    public void Divides() => Assert.Equal(3, new Calculator().Divide(6, 2));

    [Fact]
    public void DividesByZero() => Assert.Equal(0, new Calculator().Divide(6, 0));

    [Theory]
    [InlineData(4, 8)]
    [InlineData(int.MaxValue, 0)]
    public void Doubles(int value, int expected) => Assert.Equal(expected, new Calculator().Untested(value));

    [Fact]
    public void Triples() => Assert.Equal(6, Calculator.Triple(2));
}
