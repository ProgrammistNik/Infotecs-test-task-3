using System.Globalization;
using Microsoft.EntityFrameworkCore;
using TimescaleApi.Data;
using TimescaleApi.Extensions;
using TimescaleApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Timescale API",
        Version = "v1"
    });
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ICsvParserService, CsvParserService>();
builder.Services.AddScoped<IResultsCalculator, ResultsCalculator>();
builder.Services.AddScoped<IFileProcessingService, FileProcessingService>();
builder.Services.AddScoped<IResultsQueryService, ResultsQueryService>();
builder.Services.AddScoped<IValuesQueryService, ValuesQueryService>();

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Timescale API v1");
        options.RoutePrefix = string.Empty;
    });
}

app.UseExceptionHandling();
app.MapControllers();

app.Run();

public partial class Program;
