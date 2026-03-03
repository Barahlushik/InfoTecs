using InfoTecs.Models.dto;

namespace InfoTecs.Services;


public interface IFileProcessingService
{
    Task<ResultDto> ProcessFileAsync(Stream fileStream, string fileName, CancellationToken ct);

    Task<List<ValueDto>> GetLastValuesAsync(string fileName, int count, CancellationToken ct);
    
}