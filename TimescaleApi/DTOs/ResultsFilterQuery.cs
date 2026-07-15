namespace TimescaleApi.DTOs;

public class ResultsFilterQuery
{
    public string? FileName { get; set; }
    public DateTimeOffset? MinDateFrom { get; set; }
    public DateTimeOffset? MinDateTo { get; set; }
    public double? AverageValueFrom { get; set; }
    public double? AverageValueTo { get; set; }
    public double? AverageExecutionTimeFrom { get; set; }
    public double? AverageExecutionTimeTo { get; set; }
}
