using System.Xml.Linq;
using Xunit;

namespace Condo.Architecture.Tests;

public sealed class CrossServiceReferenceTests
{
    [Fact]
    public void ExpenseAllocationApplication_DoesNotReferencePropertyApplication()
    {
        var project = LoadProject("apps/backend/src/Modules/ExpenseAllocation/Condo.Modules.ExpenseAllocation.Application/Condo.Modules.ExpenseAllocation.Application.csproj");

        Assert.DoesNotContain(project.Descendants("ProjectReference"),
            x => ((string?)x.Attribute("Include"))?.Contains("Property/Condo.Modules.Property.Application", StringComparison.OrdinalIgnoreCase) == true);
    }

    [Fact]
    public void FinanceApplication_DoesNotReferenceOtherModuleInternals()
    {
        var project = LoadProject("apps/backend/src/Modules/Finance/Condo.Modules.Finance.Application/Condo.Modules.Finance.Application.csproj");
        var references = project.Descendants("ProjectReference")
            .Select(x => (string?)x.Attribute("Include") ?? string.Empty)
            .ToList();

        Assert.DoesNotContain(references, x => x.Contains("ExpenseAllocation/Condo.Modules.ExpenseAllocation.Application", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(references, x => x.Contains("Identity/Condo.Modules.Identity.Application", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(references, x => x.Contains("Identity/Condo.Modules.Identity.Domain", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void ServiceHosts_ArePresentForAllTargetBoundedContexts()
    {
        Assert.True(File.Exists(ResolvePath("apps/backend/src/Services/Property/Condo.Services.Property.Api/Condo.Services.Property.Api.csproj")));
        Assert.True(File.Exists(ResolvePath("apps/backend/src/Services/Identity/Condo.Services.Identity.Api/Condo.Services.Identity.Api.csproj")));
        Assert.True(File.Exists(ResolvePath("apps/backend/src/Services/ExpenseAllocation/Condo.Services.ExpenseAllocation.Api/Condo.Services.ExpenseAllocation.Api.csproj")));
        Assert.True(File.Exists(ResolvePath("apps/backend/src/Services/Ledger/Condo.Services.Ledger.Api/Condo.Services.Ledger.Api.csproj")));
        Assert.True(File.Exists(ResolvePath("apps/backend/src/Services/BillingOrchestration/Condo.Services.BillingOrchestration.Api/Condo.Services.BillingOrchestration.Api.csproj")));
    }

    private static XDocument LoadProject(string relativePath)
        => XDocument.Load(ResolvePath(relativePath));

    private static string ResolvePath(string relativePath)
        => Path.Combine(ResolveRepositoryRoot(), relativePath.Replace('/', Path.DirectorySeparatorChar));

    private static string ResolveRepositoryRoot()
    {
        var current = new DirectoryInfo(AppContext.BaseDirectory);

        while (current is not null)
        {
            if (File.Exists(Path.Combine(current.FullName, "apps", "backend", "Condo.sln")))
            {
                return current.FullName;
            }

            current = current.Parent;
        }

        throw new DirectoryNotFoundException("Could not locate the repository root.");
    }
}
