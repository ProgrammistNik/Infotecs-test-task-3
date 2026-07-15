using System.Net;
using System.Net.Http.Json;
using System.Text;
using TimescaleApi.DTOs;

namespace TimescaleApi.IntegrationTests;

public class FilesEndpointTests : IClassFixture<TestApplicationFactory>
{
    private readonly HttpClient _client;

    public FilesEndpointTests(TestApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Upload_ValidCsv_ReturnsOkAndCreatesResultAndValues()
    {
        var fileName = $"{Guid.NewGuid()}.csv";
        var csv = """
            Date;ExecutionTime;Value
            2024-01-15T10-30-00.0000Z;1.5;10
            2024-01-15T11-00-00.0000Z;2.5;20
            2024-01-15T12-00-00.0000Z;3.5;30
            """;

        var uploadResponse = await UploadAsync(fileName, csv);
        Assert.Equal(HttpStatusCode.OK, uploadResponse.StatusCode);

        var results = await _client.GetFromJsonAsync<List<ResultDto>>($"/api/results?fileName={fileName}");
        Assert.NotNull(results);
        var result = Assert.Single(results!);
        Assert.Equal(fileName, result.FileName);
        Assert.Equal(20, result.AverageValue);
        Assert.Equal(20, result.MedianValue);
        Assert.Equal(30, result.MaxValue);
        Assert.Equal(10, result.MinValue);

        var values = await _client.GetFromJsonAsync<List<ValueDto>>($"/api/values?fileName={fileName}");
        Assert.NotNull(values);
        Assert.Equal(3, values!.Count);
    }

    [Fact]
    public async Task Upload_SameFileTwice_OverwritesPreviousData()
    {
        var fileName = $"{Guid.NewGuid()}.csv";
        var firstCsv = """
            Date;ExecutionTime;Value
            2024-01-15T10-30-00.0000Z;1.0;10
            """;
        var secondCsv = """
            Date;ExecutionTime;Value
            2024-01-15T10-30-00.0000Z;2.0;50
            2024-01-15T11-30-00.0000Z;4.0;70
            """;

        await UploadAsync(fileName, firstCsv);
        await UploadAsync(fileName, secondCsv);

        var results = await _client.GetFromJsonAsync<List<ResultDto>>($"/api/results?fileName={fileName}");
        var result = Assert.Single(results!);
        Assert.Equal(60, result.AverageValue);

        var values = await _client.GetFromJsonAsync<List<ValueDto>>($"/api/values?fileName={fileName}");
        Assert.Equal(2, values!.Count);
    }

    [Fact]
    public async Task Upload_NegativeValue_ReturnsBadRequest()
    {
        var fileName = $"{Guid.NewGuid()}.csv";
        var csv = """
            Date;ExecutionTime;Value
            2024-01-15T10-30-00.0000Z;1.0;-5
            """;

        var response = await UploadAsync(fileName, csv);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Upload_EmptyFile_ReturnsBadRequest()
    {
        using var content = new MultipartFormDataContent();
        content.Add(new ByteArrayContent([]), "File", "empty.csv");

        var response = await _client.PostAsync("/api/files", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetLastValues_MissingFileName_ReturnsBadRequest()
    {
        var response = await _client.GetAsync("/api/values");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private async Task<HttpResponseMessage> UploadAsync(string fileName, string csvContent)
    {
        using var content = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent(Encoding.UTF8.GetBytes(csvContent));
        content.Add(fileContent, "File", fileName);

        return await _client.PostAsync("/api/files", content);
    }
}
