using Condo.BuildingBlocks.Hosting;
using Condo.Modules.Orchestration.Application;
using Condo.Modules.Orchestration.Application.Abstractions;
using Condo.Modules.Orchestration.Infrastructure;
using System.Net.Http.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddServiceHost(builder.Configuration);
builder.Services.AddOrchestrationApplication();
builder.Services.AddOrchestrationInfrastructure();
builder.Services.AddHttpClient<IExpenseAllocationWorkflowGateway, ExpenseAllocationWorkflowHttpGateway>((sp, client) =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var baseUrl = configuration["DownstreamServices:ExpenseAllocationServiceBaseUrl"]
        ?? throw new InvalidOperationException("DownstreamServices:ExpenseAllocationServiceBaseUrl is not configured.");
    client.BaseAddress = new Uri(baseUrl);
});
builder.Services.AddHttpClient<ILedgerWorkflowGateway, LedgerWorkflowHttpGateway>((sp, client) =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var baseUrl = configuration["DownstreamServices:LedgerServiceBaseUrl"]
        ?? throw new InvalidOperationException("DownstreamServices:LedgerServiceBaseUrl is not configured.");
    client.BaseAddress = new Uri(baseUrl);
});

var app = builder.Build();

app.UseServiceHost();
app.MapGet("/", () => Results.Ok(new { service = "BillingOrchestrationService", status = "ok" })).AllowAnonymous();
app.MapGet("/api/v1/billing-workflows/status", () => Results.Ok(new { state = "scaffolded" })).AllowAnonymous();

app.Run();

public partial class Program { }

internal sealed class ExpenseAllocationWorkflowHttpGateway : IExpenseAllocationWorkflowGateway
{
    private readonly HttpClient _httpClient;

    public ExpenseAllocationWorkflowHttpGateway(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<FinalizeExpenseAllocationSnapshot?> FinalizeAllocationAsync(Guid buildingId, Guid expenseId, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.PostAsync($"/api/v1/buildings/{buildingId}/expenses/{expenseId}/finalize-allocation", content: null, cancellationToken);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        var payload = await response.Content.ReadFromJsonAsync<FinalizeExpenseAllocationResponse>(cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException("ExpenseAllocationService returned an empty finalize-allocation payload.");

        return new FinalizeExpenseAllocationSnapshot(payload.ExpenseId, payload.AllocationsCreated, payload.TotalAllocated);
    }
}

internal sealed class LedgerWorkflowHttpGateway : ILedgerWorkflowGateway
{
    private readonly HttpClient _httpClient;

    public LedgerWorkflowHttpGateway(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<GenerateLiabilitiesSnapshot?> GenerateLiabilitiesAsync(Guid buildingId, Guid expenseId, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.PostAsync($"/api/v1/buildings/{buildingId}/expenses/{expenseId}/generate-liabilities", content: null, cancellationToken);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        var payload = await response.Content.ReadFromJsonAsync<GenerateLiabilitiesResponse>(cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException("LedgerService returned an empty generate-liabilities payload.");

        return new GenerateLiabilitiesSnapshot(payload.ExpenseId, payload.LiabilitiesCount, payload.TotalAmount, payload.DueDateUtc);
    }
}

internal sealed record FinalizeExpenseAllocationResponse(
    Guid ExpenseId,
    int AllocationsCreated,
    decimal TotalAllocated);

internal sealed record GenerateLiabilitiesResponse(
    Guid ExpenseId,
    int LiabilitiesCount,
    decimal TotalAmount,
    DateTime DueDateUtc);
