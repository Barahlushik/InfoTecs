using InfoTecs.Extensions;
using InfoTecs.Models;
using InfoTecs.Models.dto;
using InfoTecs.Persistence;
using InfoTecs.Validator.Exceptions;
using Microsoft.EntityFrameworkCore;
using ResultDto = InfoTecs.Models.dto.ResultDto;

namespace InfoTecs.Services;

public class ResultsQueryService : IResultsQueryService
{
    private readonly AppDbContext _db;

    public ResultsQueryService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<ResultDto>> GetFilteredAsync(
        ResultsFilterRequest r,
        CancellationToken ct)
    {
        return await _db.Results
            .AsNoTracking()
            .WhereIf(!string.IsNullOrWhiteSpace(r.FileName),
                x => x.FileName == r.FileName)

            .WhereIf(r.StartDateFrom.HasValue,
                x => x.MinDate >= r.StartDateFrom!.Value)

            .WhereIf(r.StartDateTo.HasValue,
                x => x.MinDate <= r.StartDateTo!.Value)

            .WhereIf(r.AvgValueFrom.HasValue,
                x => x.AvgValue >= r.AvgValueFrom!.Value)

            .WhereIf(r.AvgValueTo.HasValue,
                x => x.AvgValue <= r.AvgValueTo!.Value)

            .WhereIf(r.AvgExecutionTimeFrom.HasValue,
                x => x.AvgExecutionTime >= r.AvgExecutionTimeFrom!.Value)

            .WhereIf(r.AvgExecutionTimeTo.HasValue,
                x => x.AvgExecutionTime <= r.AvgExecutionTimeTo!.Value)

            .OrderByDescending(x => x.UploadedAt)

            .Select(x => new ResultDto
            {
                FileName = x.FileName,
                MinDate = x.MinDate,
                DeltaSeconds = x.DeltaSeconds,
                AvgExecutionTime = x.AvgExecutionTime,
                AvgValue = x.AvgValue,
                MedianValue = x.MedianValue,
                MinValue = x.MinValue,
                MaxValue = x.MaxValue,
                RowsCount = x.RowsCount
            })

            .ToListAsync(ct);
    }
}