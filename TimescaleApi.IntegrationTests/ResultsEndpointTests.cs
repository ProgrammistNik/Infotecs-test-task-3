using System.Net.Http.Json;
using System.Text;
using TimescaleApi.DTOs;

namespace TimescaleApi.IntegrationTests;

public class ResultsEndpointTests : IClassFixture<TestApplicationFactory>
{
    private readonly HttpClient _client;

    public ResultsEndpointTests(TestApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetResults_FilteredByAverageValueRange_ReturnsMatchingFiles()
    {
        var lowFile = $"{Guid.NewGuid()}.csv";
        var highFile = $"{Guid.NewGuid()}.csv";

        await UploadAsync(lowFile, """
            Date;ExecutionTime;Value
            2024-02-01T00-00-00.0000Z;1.0;5
            """);
        await UploadAsync(highFile, """
            Date;ExecutionTime;Value
            2024-02-01T00-00-00.0000Z;1.0;500
            """);

        var results = await _client.GetFromJsonAsync<List<ResultDto>>(
            "/api/results?averageValueFrom=100&averageValueTo=1000");

        Assert.NotNull(results);
        Assert.Contains(results!, r => r.FileName == highFile);
        Assert.DoesNotContain(results!, r => r.FileName == lowFile);
    }

    private async Task UploadAsync(string fileName, string csvContent)
    {
        using var content = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent(Encoding.UTF8.GetBytes(csvContent));
        content.Add(fileContent, "File", fileName);

        await _client.PostAsync("/api/files", content);
    }
}
