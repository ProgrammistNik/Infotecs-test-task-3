using Microsoft.AspNetCore.Mvc;
using TimescaleApi.DTOs;
using TimescaleApi.Services;

namespace TimescaleApi.Controllers;

[ApiController]
[Route("api")]
public class FilesController : ControllerBase
{
    private readonly IFileProcessingService _fileProcessingService;

    public FilesController(IFileProcessingService fileProcessingService)
    {
        _fileProcessingService = fileProcessingService;
    }

    [HttpPost("files")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Upload(
        [FromForm] CsvFileRequest request,
        CancellationToken cancellationToken)
    {
        if (request.File is null || request.File.Length == 0)
            return BadRequest(new { error = "File is required." });

        var fileName = Path.GetFileName(request.File.FileName);
        if (string.IsNullOrWhiteSpace(fileName))
            return BadRequest(new { error = "File name is required." });

        await using var stream = request.File.OpenReadStream();
        await _fileProcessingService.ProcessAsync(fileName, stream, cancellationToken);
        return Ok(new { fileName, message = "File processed successfully." });
    }
}
