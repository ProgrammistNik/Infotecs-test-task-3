namespace TimescaleApi.DTOs;

public class CsvFileRequest
{
    public IFormFile File { get; set; } = default!;
}
