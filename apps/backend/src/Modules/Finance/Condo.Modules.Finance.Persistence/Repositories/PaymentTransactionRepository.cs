using Condo.Modules.Finance.Application.Abstractions;
using Condo.Modules.Finance.Domain.Payments;
using Condo.Modules.Finance.Persistence.Persistence;

namespace Condo.Modules.Finance.Persistence.Repositories;

public sealed class PaymentTransactionRepository : IPaymentTransactionRepository
{
    private readonly FinanceDbContext _dbContext;

    public PaymentTransactionRepository(FinanceDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(PaymentTransaction transaction, CancellationToken cancellationToken = default)
    {
        await _dbContext.PaymentTransactions.AddAsync(transaction, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
