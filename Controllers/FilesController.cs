using InfoTecs.Services;
using Microsoft.AspNetCore.Mvc;

namespace InfoTecs.Controllers;

[ApiController]
[Route("api/v1/files/csv")]
public class FilesController : ControllerBase
{
    private readonly IFileProcessingService _fileProcessingService;

    public FilesController(IFileProcessingService fileProcessingService)
    {
        _fileProcessingService = fileProcessingService;
    }
    
    
    /// <summary>
    /// Загрузка CSV файла и сохранение данных в БД
    /// </summary>
    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(5_000_000)]
    public async Task<IActionResult> Upload([FromForm] IFormFile file, CancellationToken ct)
    {
        if (file == null || file.Length == 0)
            return BadRequest(new { error = "Файл не передан или пуст." });

        await using var stream = file.OpenReadStream();

        var result = await _fileProcessingService
            .ProcessFileAsync(stream, file.FileName, ct);

        return Ok(result);
    }

    [HttpGet("{fileName}/values/last10")]
    public async Task<IActionResult> GetLastValues(
        string fileName,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return BadRequest(new { error = "File name is required." });

        var values = await _fileProcessingService
            .GetLastValuesAsync(fileName, 10, ct);

        if (values == null)
            return NotFound(new { error = $"File '{fileName}' not found." });

        return Ok(values);
    }
}