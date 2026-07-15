namespace TimescaleApi.Models;

public class ParsedCsvRow
{
    public DateTimeOffset Date { get; set; }
    public double ExecutionTime { get; set; }
    public double Value { get; set; }
}
