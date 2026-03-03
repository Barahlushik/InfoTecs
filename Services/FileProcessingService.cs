using InfoTecs.Models;
using InfoTecs.Models.dto;
using InfoTecs.Persistence;
using InfoTecs.Services;
using InfoTecs.Validator;
using Microsoft.EntityFrameworkCore;
using ResultDto = InfoTecs.Models.dto.ResultDto;

public class FileProcessingService : IFileProcessingService
{
    private readonly CsvValidator _validator = new();
    private readonly AppDbContext _db;

    public FileProcessingService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ResultDto> ProcessFileAsync(
        Stream fileStream,
        string fileName,
        CancellationToken ct)
    {
        var rows = _validator.ValidateAndParse(fileStream);
        var minDate = rows[0].Date;
        var maxDate = rows[0].Date;
        double sumExecution = 0;
        double sumValue = 0;
        double minValue = rows[0].Value;
        double maxValue = rows[0].Value;
        var values = new List<double>(rows.Count);
        foreach (var r in rows)
        {
            if (r.Date < minDate) minDate = r.Date;
            if (r.Date > maxDate) maxDate = r.Date;

            if (r.Value < minValue) minValue = r.Value;
            if (r.Value > maxValue) maxValue = r.Value;

            sumExecution += r.ExecutionTime;
            sumValue += r.Value;

            values.Add(r.Value);
        }

        values.Sort();

        double median = values.Count % 2 == 0
            ? (values[values.Count / 2 - 1] + values[values.Count / 2]) / 2
            : values[values.Count / 2];

        var resultEntity = new ResultEntity
        {
            Id = Guid.NewGuid(),
            FileName = fileName,
            MinDate = minDate,
            DeltaSeconds = (maxDate - minDate).TotalSeconds,
            AvgExecutionTime = sumExecution / rows.Count,
            AvgValue = sumValue / rows.Count,
            MedianValue = median,
            MinValue = minValue,
            MaxValue = maxValue,
            RowsCount = rows.Count,
            UploadedAt = DateTime.UtcNow
        };

        await using var transaction = await _db.Database.BeginTransactionAsync(ct);

        var existing = await _db.Results
            .Include(r => r.Values)
            .FirstOrDefaultAsync(r => r.FileName == fileName, ct);

        if (existing != null)
        {
            _db.Results.Remove(existing);
            await _db.SaveChangesAsync(ct);
        }

        await _db.Results.AddAsync(resultEntity, ct);

        var valueEntities = rows.Select(r => new ValueEntity
        {
            ResultId = resultEntity.Id,
            Date = r.Date,
            ExecutionTime = r.ExecutionTime,
            Value = r.Value
        });

        await _db.Values.AddRangeAsync(valueEntities, ct);

        await _db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        return new ResultDto
        {
            FileName = resultEntity.FileName,
            MinDate = resultEntity.MinDate,
            DeltaSeconds = resultEntity.DeltaSeconds,
            AvgExecutionTime = resultEntity.AvgExecutionTime,
            AvgValue = resultEntity.AvgValue,
            MedianValue = resultEntity.MedianValue,
            MinValue = resultEntity.MinValue,
            MaxValue = resultEntity.MaxValue,
            RowsCount = resultEntity.RowsCount
        };
    }

    public async Task<List<ValueDto>> GetLastValuesAsync(
        string fileName,
        int count,
        CancellationToken ct)
    {
        var resultId = await _db.Results
            .Where(r => r.FileName == fileName)
            .Select(r => r.Id)
            .FirstOrDefaultAsync(ct);

        if (resultId == Guid.Empty)
            return null;

        return await _db.Values
            .AsNoTracking()
            .Where(v => v.ResultId == resultId)
            .OrderByDescending(v => v.Date)
            .Take(count)
            .Select(v => new ValueDto
            {
                Date = v.Date,
                ExecutionTime = v.ExecutionTime,
                Value = v.Value
            })
            .ToListAsync(ct);
    }
}