using Condo.BuildingBlocks.Hosting;
using Condo.Modules.Property.Application;
using Condo.Modules.Property.Infrastructure;
using Condo.Modules.Property.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddServiceHost(builder.Configuration);
builder.Services.AddPropertyApplication();
builder.Services.AddPropertyPersistence(builder.Configuration);
builder.Services.AddPropertyInfrastructure();

var app = builder.Build();

app.UseServiceHost();
app.MapGet("/", () => Results.Ok(new { service = "PropertyService", status = "ok" })).AllowAnonymous();

app.Run();

public partial class Program { }
