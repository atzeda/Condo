using Condo.Api.Configuration;
using Condo.BuildingBlocks.Hosting;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddServiceHost(builder.Configuration)
    .AddPropertyModule(builder.Configuration)
    .AddIdentityModule(builder.Configuration)
    .AddExpenseAllocationModule(builder.Configuration)
    .AddFinanceModule(builder.Configuration)
    .AddOrchestrationModule()
    .AddMonolithServiceGateways();

var app = builder.Build();

app.UseServiceHost();

app.Run();

public partial class Program { }
