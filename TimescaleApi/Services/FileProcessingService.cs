using Microsoft.EntityFrameworkCore;
using TimescaleApi.Data;
using TimescaleApi.Models;

namespace TimescaleApi.Services;

public interface IFileProcessingService
{
    Task ProcessAsync(string fileName, Stream stream, CancellationToken cancellationToken = default);
}

public class FileProcessingService : IFileProcessingService
{
    private readonly AppDbContext _db;
    private readonly ICsvParserService _csvParser;
    private readonly IResultsCalculator _resultsCalculator;

    public FileProcessingService(
        AppDbContext db,
        ICsvParserService csvParser,
        IResultsCalculator resultsCalculator)
    {
        _db = db;
        _csvParser = csvParser;
        _resultsCalculator = resultsCalculator;
    }

    public async Task ProcessAsync(string fileName, Stream stream, CancellationToken cancellationToken = default)
    {
        var rows = _csvParser.Parse(stream);
        var result = _resultsCalculator.Calculate(fileName, rows);

        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            await _db.Values.Where(v => v.FileName == fileName).ExecuteDeleteAsync(cancellationToken);
            await _db.Results.Where(r => r.FileName == fileName).ExecuteDeleteAsync(cancellationToken);

            var valueEntities = rows.Select(r => new ValueRecord
            {
                Date = r.Date,
                ExecutionTime = r.ExecutionTime,
                Value = r.Value,
                FileName = fileName
            }).ToList();

            await _db.Values.AddRangeAsync(valueEntities, cancellationToken);
            await _db.Results.AddAsync(result, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
