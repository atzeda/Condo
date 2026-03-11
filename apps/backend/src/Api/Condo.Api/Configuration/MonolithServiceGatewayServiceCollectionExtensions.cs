using Condo.Modules.ExpenseAllocation.Application.Abstractions;
using Condo.Modules.ExpenseAllocation.Domain;
using Condo.Modules.Finance.Application.Abstractions;
using Condo.Modules.Finance.Application.Liabilities;
using Condo.Modules.Finance.Contracts.Liabilities;
using Condo.Modules.Identity.Application.Abstractions.Repositories;
using Condo.Modules.Orchestration.Application.Abstractions;
using Condo.Modules.Property.Application.Abstractions;
using Condo.Modules.Property.Application.Abstractions.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Condo.Api.Configuration;

public static class MonolithServiceGatewayServiceCollectionExtensions
{
    public static IServiceCollection AddMonolithServiceGateways(this IServiceCollection services)
    {
        services.AddScoped<IPropertyReadService, MonolithPropertyReadService>();
        services.AddScoped<IExpenseAllocationReadService, MonolithExpenseAllocationReadService>();
        services.AddScoped<IUnitAssignmentReadService, MonolithUnitAssignmentReadService>();
        services.AddScoped<IExpenseAllocationWorkflowGateway, MonolithExpenseAllocationWorkflowGateway>();
        services.AddScoped<ILedgerWorkflowGateway, MonolithLedgerWorkflowGateway>();
        return services;
    }

    private sealed class MonolithPropertyReadService : IPropertyReadService
    {
        private readonly IBuildingRepository _buildingRepository;
        private readonly IPropertyUnitRepository _propertyUnitRepository;

        public MonolithPropertyReadService(
            IBuildingRepository buildingRepository,
            IPropertyUnitRepository propertyUnitRepository)
        {
            _buildingRepository = buildingRepository;
            _propertyUnitRepository = propertyUnitRepository;
        }

        public async Task<bool> BuildingExistsAsync(Guid buildingId, CancellationToken cancellationToken = default)
            => await _buildingRepository.GetByIdAsync(buildingId, cancellationToken) is not null;

        public async Task<IReadOnlyList<PropertyUnitAllocationSnapshot>> ListPropertyUnitsByBuildingIdAsync(Guid buildingId, CancellationToken cancellationToken = default)
        {
            var units = await _propertyUnitRepository.ListByBuildingIdAsync(buildingId, cancellationToken);
            return units
                .Select(x => new PropertyUnitAllocationSnapshot(x.Id, x.UnitNumber, x.OwnershipShare, x.IsClosed))
                .ToList();
        }
    }

    private sealed class MonolithExpenseAllocationReadService : IExpenseAllocationReadService
    {
        private readonly Condo.Modules.ExpenseAllocation.Application.Abstractions.IExpenseRepository _expenseRepository;
        private readonly Condo.Modules.ExpenseAllocation.Application.Abstractions.IExpenseAllocationRepository _expenseAllocationRepository;

        public MonolithExpenseAllocationReadService(
            Condo.Modules.ExpenseAllocation.Application.Abstractions.IExpenseRepository expenseRepository,
            Condo.Modules.ExpenseAllocation.Application.Abstractions.IExpenseAllocationRepository expenseAllocationRepository)
        {
            _expenseRepository = expenseRepository;
            _expenseAllocationRepository = expenseAllocationRepository;
        }

        public async Task<ExpenseSnapshot?> GetExpenseByIdAsync(Guid expenseId, CancellationToken cancellationToken = default)
        {
            var expense = await _expenseRepository.GetByIdAsync(expenseId, cancellationToken);
            return expense is null
                ? null
                : MapExpense(expense);
        }

        public async Task<IReadOnlyList<ExpenseAllocationSnapshot>> ListAllocationsByExpenseIdAsync(Guid expenseId, CancellationToken cancellationToken = default)
        {
            var allocations = await _expenseAllocationRepository.ListByExpenseIdAsync(expenseId, cancellationToken);
            return allocations
                .Select(x => new ExpenseAllocationSnapshot(x.UnitId, x.UnitNumber, x.AllocatedAmount))
                .ToList();
        }

        private static ExpenseSnapshot MapExpense(Expense expense)
            => new(expense.Id, expense.BuildingId, expense.Title, expense.Amount, expense.Category, expense.CreatedAtUtc);
    }

    private sealed class MonolithUnitAssignmentReadService : IUnitAssignmentReadService
    {
        private readonly IUnitAssignmentRepository _unitAssignmentRepository;

        public MonolithUnitAssignmentReadService(IUnitAssignmentRepository unitAssignmentRepository)
        {
            _unitAssignmentRepository = unitAssignmentRepository;
        }

        public async Task<IReadOnlyList<UnitAssignmentSnapshot>> ListByUnitIdAsync(Guid unitId, CancellationToken cancellationToken = default)
        {
            var assignments = await _unitAssignmentRepository.ListByUnitIdAsync(unitId, cancellationToken);
            return assignments
                .Select(x => new UnitAssignmentSnapshot(x.UserId, MapRole(x.Role)))
                .ToList();
        }

        private static UnitAssignmentRole MapRole(string role)
            => role.Trim().ToLowerInvariant() switch
            {
                "owner" => UnitAssignmentRole.Owner,
                "tenant" => UnitAssignmentRole.Tenant,
                _ => UnitAssignmentRole.Unknown
            };
    }

    private sealed class MonolithExpenseAllocationWorkflowGateway : IExpenseAllocationWorkflowGateway
    {
        private readonly Condo.Modules.ExpenseAllocation.Application.FinalizeExpenseAllocationHandler _handler;

        public MonolithExpenseAllocationWorkflowGateway(Condo.Modules.ExpenseAllocation.Application.FinalizeExpenseAllocationHandler handler)
        {
            _handler = handler;
        }

        public async Task<FinalizeExpenseAllocationSnapshot?> FinalizeAllocationAsync(Guid buildingId, Guid expenseId, CancellationToken cancellationToken = default)
        {
            var result = await _handler.Handle(buildingId, expenseId, cancellationToken);
            return result is null
                ? null
                : new FinalizeExpenseAllocationSnapshot(result.ExpenseId, result.AllocationsCreated, result.TotalAllocated);
        }
    }

    private sealed class MonolithLedgerWorkflowGateway : ILedgerWorkflowGateway
    {
        private readonly GenerateLiabilitiesFromExpenseHandler _handler;

        public MonolithLedgerWorkflowGateway(GenerateLiabilitiesFromExpenseHandler handler)
        {
            _handler = handler;
        }

        public async Task<GenerateLiabilitiesSnapshot?> GenerateLiabilitiesAsync(Guid buildingId, Guid expenseId, CancellationToken cancellationToken = default)
        {
            var result = await _handler.Handle(buildingId, expenseId, cancellationToken);
            return result is null
                ? null
                : new GenerateLiabilitiesSnapshot(result.ExpenseId, result.LiabilitiesCount, result.TotalAmount, result.DueDateUtc);
        }
    }
}
