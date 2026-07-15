using Microsoft.AspNetCore.Mvc;
using TimescaleApi.DTOs;
using TimescaleApi.Services;

namespace TimescaleApi.Controllers;

[ApiController]
[Route("api/values")]
public class ValuesController : ControllerBase
{
    private readonly IValuesQueryService _valuesQueryService;

    public ValuesController(IValuesQueryService valuesQueryService)
    {
        _valuesQueryService = valuesQueryService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ValueDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<ValueDto>>> GetLastTen(
        [FromQuery] string fileName,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return BadRequest(new { error = "File name is required." });

        var values = await _valuesQueryService.GetLastTenByFileNameAsync(fileName, cancellationToken);
        return Ok(values);
    }
}
