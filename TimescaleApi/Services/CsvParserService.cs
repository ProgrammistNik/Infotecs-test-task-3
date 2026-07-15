using System.Globalization;
using TimescaleApi.Exceptions;
using TimescaleApi.Models;

namespace TimescaleApi.Services;

public interface ICsvParserService
{
    IReadOnlyList<ParsedCsvRow> Parse(Stream stream);
}

public class CsvParserService : ICsvParserService
{
    private static readonly DateTimeOffset MinAllowedDate = new(2000, 1, 1, 0, 0, 0, TimeSpan.Zero);
    private static readonly string[] DateFormats =
    [
        "yyyy-MM-ddTHH-mm-ss.ffffZ",
        "yyyy-MM-ddTHH-mm-ss.fffZ",
        "yyyy-MM-ddTHH-mm-ss.ffZ",
        "yyyy-MM-ddTHH-mm-ss.fZ",
        "yyyy-MM-ddTHH-mm-ssZ",
        "yyyy-MM-ddTHH:mm:ss.ffffZ",
        "yyyy-MM-ddTHH:mm:ss.fffZ",
        "yyyy-MM-ddTHH:mm:ss.ffZ",
        "yyyy-MM-ddTHH:mm:ss.fZ",
        "yyyy-MM-ddTHH:mm:ssZ",
        "o",
        "yyyy-MM-ddTHH:mm:ss.fffffffZ"
    ];

    public IReadOnlyList<ParsedCsvRow> Parse(Stream stream)
    {
        using var reader = new StreamReader(stream);
        var header = reader.ReadLine();
        if (string.IsNullOrWhiteSpace(header))
            throw new ValidationException("CSV file is empty or missing header.");

        var headerParts = header.Split(';');
        if (headerParts.Length != 3
            || !headerParts[0].Trim().Equals("Date", StringComparison.OrdinalIgnoreCase)
            || !headerParts[1].Trim().Equals("ExecutionTime", StringComparison.OrdinalIgnoreCase)
            || !headerParts[2].Trim().Equals("Value", StringComparison.OrdinalIgnoreCase))
        {
            throw new ValidationException("Invalid CSV header. Expected: Date;ExecutionTime;Value");
        }

        var rows = new List<ParsedCsvRow>();
        var lineNumber = 1;
        string? line;

        while ((line = reader.ReadLine()) is not null)
        {
            lineNumber++;
            if (string.IsNullOrWhiteSpace(line))
                continue;

            rows.Add(ParseRow(line, lineNumber));
        }

        if (rows.Count < 1 || rows.Count > 10_000)
            throw new ValidationException($"Row count must be between 1 and 10000. Actual: {rows.Count}");

        return rows;
    }

    private static ParsedCsvRow ParseRow(string line, int lineNumber)
    {
        var parts = line.Split(';');
        if (parts.Length != 3)
            throw new ValidationException($"Line {lineNumber}: expected 3 columns separated by ';'.");

        var dateRaw = parts[0].Trim();
        var executionTimeRaw = parts[1].Trim();
        var valueRaw = parts[2].Trim();

        if (string.IsNullOrEmpty(dateRaw) || string.IsNullOrEmpty(executionTimeRaw) || string.IsNullOrEmpty(valueRaw))
            throw new ValidationException($"Line {lineNumber}: all values are required.");

        if (!TryParseDate(dateRaw, out var date))
            throw new ValidationException($"Line {lineNumber}: invalid Date format.");

        if (!double.TryParse(executionTimeRaw, NumberStyles.Float, CultureInfo.InvariantCulture, out var executionTime))
            throw new ValidationException($"Line {lineNumber}: ExecutionTime must be a number.");

        if (!double.TryParse(valueRaw, NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
            throw new ValidationException($"Line {lineNumber}: Value must be a number.");

        var now = DateTimeOffset.UtcNow;
        if (date > now)
            throw new ValidationException($"Line {lineNumber}: Date cannot be later than the current date.");

        if (date < MinAllowedDate)
            throw new ValidationException($"Line {lineNumber}: Date cannot be earlier than 01.01.2000.");

        if (executionTime < 0)
            throw new ValidationException($"Line {lineNumber}: ExecutionTime cannot be less than 0.");

        if (value < 0)
            throw new ValidationException($"Line {lineNumber}: Value cannot be less than 0.");

        return new ParsedCsvRow
        {
            Date = date.ToUniversalTime(),
            ExecutionTime = executionTime,
            Value = value
        };
    }

    private static bool TryParseDate(string raw, out DateTimeOffset date)
    {
        if (DateTimeOffset.TryParseExact(
                raw,
                DateFormats,
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
                out date))
        {
            return true;
        }

        return DateTimeOffset.TryParse(
            raw,
            CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
            out date);
    }
}
