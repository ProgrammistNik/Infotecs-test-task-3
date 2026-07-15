using Microsoft.EntityFrameworkCore;
using TimescaleApi.Data;
using TimescaleApi.DTOs;

namespace TimescaleApi.Services;

public interface IValuesQueryService
{
    Task<IReadOnlyList<ValueDto>> GetLastTenByFileNameAsync(string fileName, CancellationToken cancellationToken = default);
}

public class ValuesQueryService : IValuesQueryService
{
    private readonly AppDbContext _db;

    public ValuesQueryService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<ValueDto>> GetLastTenByFileNameAsync(
        string fileName,
        CancellationToken cancellationToken = default)
    {
        var values = await _db.Values
            .AsNoTracking()
            .Where(v => v.FileName == fileName)
            .OrderByDescending(v => v.Date)
            .Take(10)
            .Select(v => new ValueDto
            {
                Date = v.Date,
                ExecutionTime = v.ExecutionTime,
                Value = v.Value
            })
            .ToListAsync(cancellationToken);

        return values.OrderBy(v => v.Date).ToList();
    }
}
