using InfoTecs.Models.dto;

namespace InfoTecs.Services;

public interface IResultsQueryService
{
    Task<List<ResultDto>> GetFilteredAsync(ResultsFilterRequest request, CancellationToken ct);
}