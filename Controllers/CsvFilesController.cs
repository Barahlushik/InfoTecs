using InfoTecs.Models.dto;
using InfoTecs.Services;
using Microsoft.AspNetCore.Mvc;

namespace InfoTecs.Controllers;

[ApiController]
[Route("api/v1/files/csv")]
public class CsvFilesController : ControllerBase
{
    private readonly IFileProcessingService _fileProcessingService;
    private readonly IResultsQueryService _resultsQueryService;

    public CsvFilesController(IFileProcessingService fileProcessingService, 
        IResultsQueryService resultsQueryService)
    {
        _fileProcessingService = fileProcessingService;
        _resultsQueryService = resultsQueryService;
        
    }
    
    
    /// <summary>
    /// Загрузка CSV-файла и сохранение его содержимого в базе данных.
    /// </summary>
    /// <remarks>
    /// Эндпоинт принимает файл формата CSV через <c>multipart/form-data</c>.
    /// Файл проходит валидацию, затем данные из него парсятся и сохраняются в БД.
    ///
    /// Максимальный размер файла — 10 МБ.
    /// </remarks>
    /// <param name="file">CSV-файл для загрузки.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Информация о результате обработки файла.</returns>
    /// <response code="200">Файл успешно обработан.</response>
    /// <response code="400">Файл не передан или пустой.</response>
    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(10_000_000)]
    public async Task<IActionResult> Upload([FromForm] IFormFile file, CancellationToken ct)
    {
        if (file == null || file.Length == 0)
            return BadRequest(new { error = "Файл не передан или пуст." });

        await using var stream = file.OpenReadStream();

        var result = await _fileProcessingService
            .ProcessFileAsync(stream, file.FileName, ct);

        return Ok(result);
    }

    /// <summary>
    /// Получить последние 10 значений из указанного CSV-файла.
    /// </summary>
    /// <remarks>
    /// Метод возвращает последние 10 значений, ранее сохранённых в базе данных
    /// после обработки CSV-файла.
    /// </remarks>
    /// <param name="fileName">Имя CSV-файла.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Коллекция последних значений.</returns>
    /// <response code="200">Данные успешно получены.</response>
    /// <response code="400">Имя файла не указано.</response>
    /// <response code="404">Файл не найден.</response>
    [HttpGet("{fileName}/values")]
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
    
    
    /// <summary>
    /// Получить результаты с применением фильтров.
    /// </summary>
    /// <remarks>
    /// Эндпоинт позволяет получить данные, сохранённые из CSV-файлов,
    /// применяя различные фильтры (например:
    /// имя файла, диапазон времени).
    ///
    /// Все параметры фильтрации являются необязательными.
    /// </remarks>
    /// <param name="request">Параметры фильтрации.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Отфильтрованный набор данных.</returns>
    /// <response code="200">Результаты успешно получены.</response>
    [HttpGet("results")]
    public async Task<IActionResult> Get([FromQuery] ResultsFilterRequest request, CancellationToken ct)
    {
        var results = await _resultsQueryService.GetFilteredAsync(request, ct);
        return Ok(results);
    }
}