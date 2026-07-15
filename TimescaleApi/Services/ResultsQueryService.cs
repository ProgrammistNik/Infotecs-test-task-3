using Microsoft.EntityFrameworkCore;
using TimescaleApi.Data;
using TimescaleApi.DTOs;

namespace TimescaleApi.Services;

public interface IResultsQueryService
{
    Task<IReadOnlyList<ResultDto>> GetFilteredAsync(ResultsFilterQuery filter, CancellationToken cancellationToken = default);
}

public class ResultsQueryService : IResultsQueryService
{
    private readonly AppDbContext _db;

    public ResultsQueryService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<ResultDto>> GetFilteredAsync(
        ResultsFilterQuery filter,
        CancellationToken cancellationToken = default)
    {
        var query = _db.Results.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.FileName))
            query = query.Where(r => r.FileName == filter.FileName);

        if (filter.MinDateFrom.HasValue)
            query = query.Where(r => r.MinDate >= filter.MinDateFrom.Value);

        if (filter.MinDateTo.HasValue)
            query = query.Where(r => r.MinDate <= filter.MinDateTo.Value);

        if (filter.AverageValueFrom.HasValue)
            query = query.Where(r => r.AverageValue >= filter.AverageValueFrom.Value);

        if (filter.AverageValueTo.HasValue)
            query = query.Where(r => r.AverageValue <= filter.AverageValueTo.Value);

        if (filter.AverageExecutionTimeFrom.HasValue)
            query = query.Where(r => r.AverageExecutionTime >= filter.AverageExecutionTimeFrom.Value);

        if (filter.AverageExecutionTimeTo.HasValue)
            query = query.Where(r => r.AverageExecutionTime <= filter.AverageExecutionTimeTo.Value);

        return await query
            .OrderBy(r => r.FileName)
            .Select(r => new ResultDto
            {
                FileName = r.FileName,
                TimeDeltaSeconds = r.TimeDeltaSeconds,
                MinDate = r.MinDate,
                AverageExecutionTime = r.AverageExecutionTime,
                AverageValue = r.AverageValue,
                MedianValue = r.MedianValue,
                MaxValue = r.MaxValue,
                MinValue = r.MinValue
            })
            .ToListAsync(cancellationToken);
    }
}
