using Microsoft.AspNetCore.Mvc;
using TimescaleApi.DTOs;
using TimescaleApi.Services;

namespace TimescaleApi.Controllers;

[ApiController]
[Route("api/results")]
public class ResultsController : ControllerBase
{
    private readonly IResultsQueryService _resultsQueryService;

    public ResultsController(IResultsQueryService resultsQueryService)
    {
        _resultsQueryService = resultsQueryService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ResultDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ResultDto>>> Get(
        [FromQuery] ResultsFilterQuery filter,
        CancellationToken cancellationToken)
    {
        var results = await _resultsQueryService.GetFilteredAsync(filter, cancellationToken);
        return Ok(results);
    }
}
