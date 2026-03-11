using Condo.BuildingBlocks.Hosting;
using Condo.Modules.Finance.Application;
using Condo.Modules.Finance.Application.Abstractions;
using Condo.Modules.Finance.Infrastructure;
using Condo.Modules.Finance.Persistence;
using System.Net.Http.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddServiceHost(builder.Configuration);
builder.Services.AddFinanceApplication();
builder.Services.AddFinancePersistence(builder.Configuration);
builder.Services.AddFinanceInfrastructure();
builder.Services.AddHttpClient<IExpenseAllocationReadService, ExpenseAllocationServiceHttpReadService>((sp, client) =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var baseUrl = configuration["DownstreamServices:ExpenseAllocationServiceBaseUrl"]
        ?? throw new InvalidOperationException("DownstreamServices:ExpenseAllocationServiceBaseUrl is not configured.");
    client.BaseAddress = new Uri(baseUrl);
});
builder.Services.AddHttpClient<IUnitAssignmentReadService, IdentityServiceHttpReadService>((sp, client) =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var baseUrl = configuration["DownstreamServices:IdentityServiceBaseUrl"]
        ?? throw new InvalidOperationException("DownstreamServices:IdentityServiceBaseUrl is not configured.");
    client.BaseAddress = new Uri(baseUrl);
});

var app = builder.Build();

app.UseServiceHost();
app.MapGet("/", () => Results.Ok(new { service = "LedgerService", status = "ok" })).AllowAnonymous();

app.Run();

public partial class Program { }

internal sealed class ExpenseAllocationServiceHttpReadService : IExpenseAllocationReadService
{
    private readonly HttpClient _httpClient;

    public ExpenseAllocationServiceHttpReadService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ExpenseSnapshot?> GetExpenseByIdAsync(Guid expenseId, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetAsync($"/api/v1/expenses/{expenseId}", cancellationToken);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        var expense = await response.Content.ReadFromJsonAsync<ExpenseResponse>(cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException("ExpenseAllocationService returned an empty expense payload.");

        return new ExpenseSnapshot(expense.Id, expense.BuildingId, expense.Title, expense.Amount, expense.Category, expense.CreatedAtUtc);
    }

    public async Task<IReadOnlyList<ExpenseAllocationSnapshot>> ListAllocationsByExpenseIdAsync(Guid expenseId, CancellationToken cancellationToken = default)
    {
        var allocations = await _httpClient.GetFromJsonAsync<List<ExpenseAllocationResponse>>($"/api/v1/expenses/{expenseId}/allocations", cancellationToken)
            ?? [];

        return allocations
            .Select(x => new ExpenseAllocationSnapshot(x.UnitId, x.UnitNumber, x.AllocatedAmount))
            .ToList();
    }
}

internal sealed class IdentityServiceHttpReadService : IUnitAssignmentReadService
{
    private readonly HttpClient _httpClient;

    public IdentityServiceHttpReadService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IReadOnlyList<UnitAssignmentSnapshot>> ListByUnitIdAsync(Guid unitId, CancellationToken cancellationToken = default)
    {
        var assignments = await _httpClient.GetFromJsonAsync<List<UnitAssignmentResponse>>($"/api/v1/units/{unitId}/assignments", cancellationToken)
            ?? [];

        return assignments
            .Select(x => new UnitAssignmentSnapshot(x.UserId, x.Role.Trim().ToLowerInvariant() switch
            {
                "owner" => UnitAssignmentRole.Owner,
                "tenant" => UnitAssignmentRole.Tenant,
                _ => UnitAssignmentRole.Unknown
            }))
            .ToList();
    }
}

internal sealed record ExpenseResponse(
    Guid Id,
    Guid BuildingId,
    string Title,
    decimal Amount,
    string Category,
    DateTime CreatedAtUtc);

internal sealed record ExpenseAllocationResponse(
    Guid Id,
    Guid ExpenseId,
    Guid UnitId,
    string UnitNumber,
    decimal OwnershipShareSnapshot,
    decimal AllocatedAmount,
    DateTime CreatedAtUtc);

internal sealed record UnitAssignmentResponse(
    Guid Id,
    Guid UnitId,
    Guid UserId,
    string Role,
    DateTime AssignedAtUtc);
