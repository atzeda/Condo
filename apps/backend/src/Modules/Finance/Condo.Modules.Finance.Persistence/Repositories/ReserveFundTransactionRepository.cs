using Condo.Modules.Finance.Application.Abstractions;
using Condo.Modules.Finance.Domain.ReserveFund;
using Condo.Modules.Finance.Persistence.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Condo.Modules.Finance.Persistence.Repositories;

public sealed class ReserveFundTransactionRepository : IReserveFundTransactionRepository
{
    private readonly FinanceDbContext _dbContext;

    public ReserveFundTransactionRepository(FinanceDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(ReserveFundTransaction transaction, CancellationToken cancellationToken = default)
    {
        await _dbContext.ReserveFundTransactions.AddAsync(transaction, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ReserveFundTransaction>> ListByBuildingIdAsync(Guid buildingId, CancellationToken cancellationToken = default)
        => await _dbContext.ReserveFundTransactions
            .AsNoTracking()
            .Where(x => x.BuildingId == buildingId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);
}
