using InfoTecs.Models.dto;
using InfoTecs.Services;
using Microsoft.AspNetCore.Mvc;

namespace InfoTecs.Controllers;

[ApiController]
[Route("api/results")]
public class ResultsController : ControllerBase
{
    private readonly IResultsQueryService _resultsQueryService;

    public ResultsController(IResultsQueryService resultsQueryService)
    {
        _resultsQueryService = resultsQueryService;
    }

    /// <summary>
    /// Получить список результатов по фильтрам
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] ResultsFilterRequest request, CancellationToken ct)
    {
        var results = await _resultsQueryService.GetFilteredAsync(request, ct);
        return Ok(results);
    }
}