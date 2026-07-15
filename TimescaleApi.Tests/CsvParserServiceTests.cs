using System.Text;
using TimescaleApi.Exceptions;
using TimescaleApi.Services;

namespace TimescaleApi.Tests;

public class CsvParserServiceTests
{
    private readonly CsvParserService _parser = new();

    [Fact]
    public void Parse_ValidCsv_ReturnsRows()
    {
        var csv = """
            Date;ExecutionTime;Value
            2024-01-15T10-30-00.1234Z;1.5;42.0
            2024-01-15T11-00-00.0000Z;2.0;10.5
            """;

        var rows = _parser.Parse(ToStream(csv));

        Assert.Equal(2, rows.Count);
        Assert.Equal(1.5, rows[0].ExecutionTime);
        Assert.Equal(42.0, rows[0].Value);
    }

    [Fact]
    public void Parse_NegativeExecutionTime_Throws()
    {
        var csv = """
            Date;ExecutionTime;Value
            2024-01-15T10-30-00.1234Z;-1;42.0
            """;

        var ex = Assert.Throws<ValidationException>(() => _parser.Parse(ToStream(csv)));
        Assert.Contains("ExecutionTime", ex.Message);
    }

    [Fact]
    public void Parse_NegativeValue_Throws()
    {
        var csv = """
            Date;ExecutionTime;Value
            2024-01-15T10-30-00.1234Z;1.0;-5
            """;

        var ex = Assert.Throws<ValidationException>(() => _parser.Parse(ToStream(csv)));
        Assert.Contains("Value", ex.Message);
    }

    [Fact]
    public void Parse_OnlyHeader_Throws()
    {
        var csv = "Date;ExecutionTime;Value\n";

        var ex = Assert.Throws<ValidationException>(() => _parser.Parse(ToStream(csv)));
        Assert.Contains("Row count", ex.Message);
    }

    private static MemoryStream ToStream(string content) =>
        new(Encoding.UTF8.GetBytes(content));
}
