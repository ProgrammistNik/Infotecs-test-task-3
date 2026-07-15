using System.Globalization;
using TimescaleApi.Models;
using TimescaleApi.Services;

namespace TimescaleApi.Tests;

public class ResultsCalculatorTests
{
    private readonly ResultsCalculator _calculator = new();

    [Fact]
    public void Calculate_OddCount_ComputesMedianAndAverages()
    {
        var rows = new List<ParsedCsvRow>
        {
            Row("2024-01-01T00-00-00.0000Z", 1, 10),
            Row("2024-01-01T00-00-10.0000Z", 3, 30),
            Row("2024-01-01T00-00-20.0000Z", 5, 20)
        };

        var result = _calculator.Calculate("sample.csv", rows);

        Assert.Equal("sample.csv", result.FileName);
        Assert.Equal(20, result.TimeDeltaSeconds);
        Assert.Equal(20, result.AverageValue);
        Assert.Equal(20, result.MedianValue);
        Assert.Equal(3, result.AverageExecutionTime);
        Assert.Equal(30, result.MaxValue);
        Assert.Equal(10, result.MinValue);
    }

    [Fact]
    public void Calculate_EvenCount_UsesAverageOfTwoMiddleValues()
    {
        var rows = new List<ParsedCsvRow>
        {
            Row("2024-01-01T00-00-00.0000Z", 1, 10),
            Row("2024-01-01T00-00-05.0000Z", 1, 20),
            Row("2024-01-01T00-00-10.0000Z", 1, 30),
            Row("2024-01-01T00-00-15.0000Z", 1, 40)
        };

        var result = _calculator.Calculate("even.csv", rows);

        Assert.Equal(25, result.MedianValue);
        Assert.Equal(15, result.TimeDeltaSeconds);
    }

    private static ParsedCsvRow Row(string date, double executionTime, double value) =>
        new()
        {
            Date = DateTimeOffset.ParseExact(
                date,
                "yyyy-MM-ddTHH-mm-ss.ffffZ",
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal),
            ExecutionTime = executionTime,
            Value = value
        };
}
