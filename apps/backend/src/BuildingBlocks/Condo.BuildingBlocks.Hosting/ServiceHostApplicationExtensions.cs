using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;

namespace Condo.BuildingBlocks.Hosting;

public static class ServiceHostApplicationExtensions
{
    public static WebApplication UseServiceHost(this WebApplication app)
    {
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
        app.MapHealthChecks("/health").AllowAnonymous();

        return app;
    }
}
