using Condo.BuildingBlocks.Hosting;
using Condo.Contracts.Grpc.Property;
using Condo.Modules.ExpenseAllocation.Application;
using Condo.Modules.ExpenseAllocation.Application.Abstractions;
using Condo.Modules.ExpenseAllocation.Infrastructure;
using Condo.Modules.ExpenseAllocation.Persistence;
using Condo.Services.ExpenseAllocation.Api.Grpc;

var builder = WebApplication.CreateBuilder(args);

builder.ConfigureServiceHostEndpoints();
builder.Services.AddServiceHost(builder.Configuration);
builder.Services.AddExpenseAllocationApplication();
builder.Services.AddExpenseAllocationPersistence(builder.Configuration);
builder.Services.AddExpenseAllocationInfrastructure();
builder.Services.AddGrpcClient<PropertyReader.PropertyReaderClient>((sp, options) =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var baseUrl = configuration["DownstreamServices:PropertyServiceGrpcBaseUrl"]
        ?? throw new InvalidOperationException("DownstreamServices:PropertyServiceGrpcBaseUrl is not configured.");
    options.Address = new Uri(baseUrl);
});
builder.Services.AddScoped<IPropertyReadService, PropertyReaderGrpcClientAdapter>();

var app = builder.Build();

app.UseServiceHost();
app.MapGrpcService<ExpenseAllocationReaderGrpcService>();
app.MapGrpcService<ExpenseAllocationWorkflowGrpcService>();
app.MapGet("/", () => Results.Ok(new { service = "ExpenseAllocationService", status = "ok" })).AllowAnonymous();

app.Run();

public partial class Program { }
