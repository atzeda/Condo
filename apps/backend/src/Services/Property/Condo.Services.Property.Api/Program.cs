using Condo.BuildingBlocks.Hosting;
using Condo.Modules.Property.Application;
using Condo.Modules.Property.Infrastructure;
using Condo.Modules.Property.Persistence;
using Condo.Services.Property.Api.Grpc;

var builder = WebApplication.CreateBuilder(args);

builder.ConfigureServiceHostEndpoints();
builder.Services.AddServiceHost(builder.Configuration);
builder.Services.AddPropertyApplication();
builder.Services.AddPropertyPersistence(builder.Configuration);
builder.Services.AddPropertyInfrastructure();

var app = builder.Build();

app.UseServiceHost();
app.MapGrpcService<PropertyReaderGrpcService>();
app.MapGet("/", () => Results.Ok(new { service = "PropertyService", status = "ok" })).AllowAnonymous();

app.Run();

public partial class Program { }
