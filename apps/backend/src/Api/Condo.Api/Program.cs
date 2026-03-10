using Condo.Api.Configuration;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApi()
    .AddCondoAuthentication(builder.Configuration)
    .AddPropertyModule(builder.Configuration)
    .AddIdentityModule(builder.Configuration)
    .AddExpenseAllocationModule()
    .AddFinanceModule();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler();
app.UseStatusCodePages();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();

public partial class Program;
