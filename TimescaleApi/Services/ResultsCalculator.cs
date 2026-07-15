using TimescaleApi.Models;

namespace TimescaleApi.Services;

public interface IResultsCalculator
{
    ResultRecord Calculate(string fileName, IReadOnlyList<ParsedCsvRow> rows);
}

public class ResultsCalculator : IResultsCalculator
{
    public ResultRecord Calculate(string fileName, IReadOnlyList<ParsedCsvRow> rows)
    {
        var minDate = rows.Min(r => r.Date);
        var maxDate = rows.Max(r => r.Date);
        var values = rows.Select(r => r.Value).OrderBy(v => v).ToArray();

        return new ResultRecord
        {
            FileName = fileName,
            TimeDeltaSeconds = (maxDate - minDate).TotalSeconds,
            MinDate = minDate,
            AverageExecutionTime = rows.Average(r => r.ExecutionTime),
            AverageValue = rows.Average(r => r.Value),
            MedianValue = CalculateMedian(values),
            MaxValue = values[^1],
            MinValue = values[0]
        };
    }

    private static double CalculateMedian(double[] sortedValues)
    {
        var n = sortedValues.Length;
        if (n % 2 == 1)
            return sortedValues[n / 2];

        return (sortedValues[n / 2 - 1] + sortedValues[n / 2]) / 2.0;
    }
}
