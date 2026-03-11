using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Condo.Modules.ExpenseAllocation.Persistence.Persistence.DesignTime;

public sealed class ExpenseAllocationDbContextFactory : IDesignTimeDbContextFactory<ExpenseAllocationDbContext>
{
    public ExpenseAllocationDbContext CreateDbContext(string[] args)
    {
        var currentDirectory = Directory.GetCurrentDirectory();
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";

        var startupProjectPath = File.Exists(Path.Combine(currentDirectory, "appsettings.json"))
            ? currentDirectory
            : ResolveStartupProjectPath(currentDirectory);

        var configuration = new ConfigurationBuilder()
            .SetBasePath(startupProjectPath)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile($"appsettings.{environment}.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("ExpenseAllocationDatabase")
            ?? throw new InvalidOperationException("Connection string 'ExpenseAllocationDatabase' was not found.");

        var optionsBuilder = new DbContextOptionsBuilder<ExpenseAllocationDbContext>();
        optionsBuilder.UseNpgsql(connectionString, npgsql =>
        {
            npgsql.MigrationsHistoryTable("__ef_migrations_history", "expense_allocation");
        });

        return new ExpenseAllocationDbContext(optionsBuilder.Options);
    }

    private static string ResolveStartupProjectPath(string currentDirectory)
    {
        var dir = new DirectoryInfo(currentDirectory);

        while (dir is not null)
        {
            var candidate = Path.Combine(dir.FullName, "src", "Api", "Condo.Api");
            if (Directory.Exists(candidate) &&
                File.Exists(Path.Combine(candidate, "appsettings.json")))
            {
                return candidate;
            }

            dir = dir.Parent;
        }

        throw new DirectoryNotFoundException(
            $"Could not resolve startup project path from current directory '{currentDirectory}'.");
    }
}
