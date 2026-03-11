using Condo.BuildingBlocks.Hosting;
using Condo.Modules.Identity.Application;
using Condo.Modules.Identity.Infrastructure;
using Condo.Modules.Identity.Persistence;
using Condo.Services.Identity.Api.Grpc;

var builder = WebApplication.CreateBuilder(args);

builder.ConfigureServiceHostEndpoints();
builder.Services.AddServiceHost(builder.Configuration);
builder.Services.AddIdentityApplication();
builder.Services.AddIdentityPersistence(builder.Configuration);
builder.Services.AddIdentityInfrastructure();

var app = builder.Build();

app.UseServiceHost();
app.MapGrpcService<AssignmentReaderGrpcService>();
app.MapGet("/", () => Results.Ok(new { service = "IdentityService", status = "ok" })).AllowAnonymous();

app.Run();

public partial class Program { }
