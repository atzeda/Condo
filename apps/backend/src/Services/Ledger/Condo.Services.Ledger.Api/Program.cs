using Condo.BuildingBlocks.Hosting;
using Condo.Contracts.Grpc.ExpenseAllocation;
using Condo.Contracts.Grpc.Identity;
using Condo.Contracts.Grpc.Ledger;
using Condo.Modules.Finance.Application;
using Condo.Modules.Finance.Application.Abstractions;
using Condo.Modules.Finance.Infrastructure;
using Condo.Modules.Finance.Persistence;
using Condo.Services.Ledger.Api.Grpc;

var builder = WebApplication.CreateBuilder(args);

builder.ConfigureServiceHostEndpoints();
builder.Services.AddServiceHost(builder.Configuration);
builder.Services.AddFinanceApplication();
builder.Services.AddFinancePersistence(builder.Configuration);
builder.Services.AddFinanceInfrastructure();
builder.Services.AddGrpcClient<ExpenseAllocationReader.ExpenseAllocationReaderClient>((sp, options) =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var baseUrl = configuration["DownstreamServices:ExpenseAllocationServiceGrpcBaseUrl"]
        ?? throw new InvalidOperationException("DownstreamServices:ExpenseAllocationServiceGrpcBaseUrl is not configured.");
    options.Address = new Uri(baseUrl);
});
builder.Services.AddGrpcClient<AssignmentReader.AssignmentReaderClient>((sp, options) =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var baseUrl = configuration["DownstreamServices:IdentityServiceGrpcBaseUrl"]
        ?? throw new InvalidOperationException("DownstreamServices:IdentityServiceGrpcBaseUrl is not configured.");
    options.Address = new Uri(baseUrl);
});
builder.Services.AddScoped<IExpenseAllocationReadService, ExpenseAllocationReaderGrpcClientAdapter>();
builder.Services.AddScoped<IUnitAssignmentReadService, AssignmentReaderGrpcClientAdapter>();

var app = builder.Build();

app.UseServiceHost();
app.MapGrpcService<LedgerWriterGrpcService>();
app.MapGet("/", () => Results.Ok(new { service = "LedgerService", status = "ok" })).AllowAnonymous();

app.Run();

public partial class Program { }
