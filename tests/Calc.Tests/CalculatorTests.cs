using Xunit;

namespace Calc.Tests;

public class CalculatorTests
{
    [Fact]
    public void Divides() => Assert.Equal(3, new Calculator().Divide(6, 2));

    [Fact]
    public void Twice() => Assert.Equal(6, Calculator.Twice(3));
}
