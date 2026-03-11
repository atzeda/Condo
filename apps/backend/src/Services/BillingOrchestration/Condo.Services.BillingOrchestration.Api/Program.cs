using Condo.BuildingBlocks.Hosting;
using Condo.Contracts.Grpc.BillingOrchestration;
using Condo.Contracts.Grpc.ExpenseAllocation;
using Condo.Contracts.Grpc.Ledger;
using Condo.Modules.Orchestration.Application;
using Condo.Modules.Orchestration.Application.Abstractions;
using Condo.Modules.Orchestration.Infrastructure;
using Condo.Services.BillingOrchestration.Api.Grpc;

var builder = WebApplication.CreateBuilder(args);

builder.ConfigureServiceHostEndpoints();
builder.Services.AddServiceHost(builder.Configuration);
builder.Services.AddOrchestrationApplication();
builder.Services.AddOrchestrationInfrastructure();
builder.Services.AddGrpcClient<ExpenseAllocationWorkflow.ExpenseAllocationWorkflowClient>((sp, options) =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var baseUrl = configuration["DownstreamServices:ExpenseAllocationServiceGrpcBaseUrl"]
        ?? throw new InvalidOperationException("DownstreamServices:ExpenseAllocationServiceGrpcBaseUrl is not configured.");
    options.Address = new Uri(baseUrl);
});
builder.Services.AddGrpcClient<LedgerWriter.LedgerWriterClient>((sp, options) =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var baseUrl = configuration["DownstreamServices:LedgerServiceGrpcBaseUrl"]
        ?? throw new InvalidOperationException("DownstreamServices:LedgerServiceGrpcBaseUrl is not configured.");
    options.Address = new Uri(baseUrl);
});
builder.Services.AddScoped<IExpenseAllocationWorkflowGateway, ExpenseAllocationWorkflowGrpcClientAdapter>();
builder.Services.AddScoped<ILedgerWorkflowGateway, LedgerWriterGrpcClientAdapter>();

var app = builder.Build();

app.UseServiceHost();
app.MapGrpcService<BillingWorkflowGrpcService>();
app.MapGet("/", () => Results.Ok(new { service = "BillingOrchestrationService", status = "ok" })).AllowAnonymous();
app.MapGet("/api/v1/billing-workflows/status", () => Results.Ok(new { state = "scaffolded" })).AllowAnonymous();

app.Run();

public partial class Program { }
