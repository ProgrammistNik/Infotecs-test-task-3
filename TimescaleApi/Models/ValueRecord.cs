namespace TimescaleApi.Models;

public class ValueRecord
{
    public long Id { get; set; }
    public DateTimeOffset Date { get; set; }
    public double ExecutionTime { get; set; }
    public double Value { get; set; }
    public string FileName { get; set; } = string.Empty;
}
