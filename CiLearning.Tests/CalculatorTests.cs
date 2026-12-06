using CiLearning.Api.Services;

namespace CiLearning.Tests;

public class CalculatorTests
{
    private readonly Calculator _calculator;

    public CalculatorTests()
    {
        _calculator = new Calculator();
    }

    [Fact]
    public void Add_TwoNumbers_ReturnsCorrectResult()
    {
        // Arrange
        int a = 10;
        int b = 20;

        // Act
        var result = _calculator.Add(a, b);

        // Assert
        Assert.Equal(30, result);
    }

     [Fact]
    public void Sub_TwoNumbers_ReturnsCorrectResult()
    {
        // Arrange
        int a = 20;
        int b = 10;

        // Act
        var result = _calculator.Add(a, b);

        // Assert
        Assert.Equal(10, result);
    }


    [Fact]
    public void Multiply_TwoNumbers_ReturnsCorrectResult()
    {
        var result = _calculator.Multiply(5, 4);

        Assert.Equal(20, result);
    }
}
