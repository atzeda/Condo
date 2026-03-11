using Condo.BuildingBlocks.Hosting;
using Condo.Modules.ExpenseAllocation.Application;
using Condo.Modules.ExpenseAllocation.Application.Abstractions;
using Condo.Modules.ExpenseAllocation.Infrastructure;
using Condo.Modules.ExpenseAllocation.Persistence;
using System.Net;
using System.Net.Http.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddServiceHost(builder.Configuration);
builder.Services.AddExpenseAllocationApplication();
builder.Services.AddExpenseAllocationPersistence(builder.Configuration);
builder.Services.AddExpenseAllocationInfrastructure();
builder.Services.AddHttpClient<IPropertyReadService, PropertyServiceHttpReadService>((sp, client) =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var baseUrl = configuration["DownstreamServices:PropertyServiceBaseUrl"]
        ?? throw new InvalidOperationException("DownstreamServices:PropertyServiceBaseUrl is not configured.");
    client.BaseAddress = new Uri(baseUrl);
});

var app = builder.Build();

app.UseServiceHost();
app.MapGet("/", () => Results.Ok(new { service = "ExpenseAllocationService", status = "ok" })).AllowAnonymous();

app.Run();

public partial class Program { }

internal sealed class PropertyServiceHttpReadService : IPropertyReadService
{
    private readonly HttpClient _httpClient;

    public PropertyServiceHttpReadService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<bool> BuildingExistsAsync(Guid buildingId, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetAsync($"/api/v1/buildings/{buildingId}", cancellationToken);
        return response.StatusCode switch
        {
            HttpStatusCode.OK => true,
            HttpStatusCode.NotFound => false,
            _ => throw new HttpRequestException($"PropertyService returned {(int)response.StatusCode} for building lookup.")
        };
    }

    public async Task<IReadOnlyList<PropertyUnitAllocationSnapshot>> ListPropertyUnitsByBuildingIdAsync(Guid buildingId, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetFromJsonAsync<List<PropertyUnitResponse>>($"/api/v1/buildings/{buildingId}/units", cancellationToken)
            ?? [];

        return response
            .Select(x => new PropertyUnitAllocationSnapshot(x.Id, x.UnitNumber, x.OwnershipShare, x.IsClosed))
            .ToList();
    }
}

internal sealed record PropertyUnitResponse(
    Guid Id,
    Guid BuildingId,
    string UnitNumber,
    string Type,
    decimal OwnershipShare,
    bool IsClosed);
