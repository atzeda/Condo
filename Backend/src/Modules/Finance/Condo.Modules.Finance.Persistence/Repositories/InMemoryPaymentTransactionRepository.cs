using Condo.Modules.Finance.Application.Abstractions;
using Condo.Modules.Finance.Domain.Payments;

namespace Condo.Modules.Finance.Persistence.Repositories;

public sealed class InMemoryPaymentTransactionRepository(InMemoryFinanceStore store) : IPaymentTransactionRepository
{
    public Task AddAsync(PaymentTransaction transaction, CancellationToken cancellationToken = default)
    {
        store.Payments.Add(transaction);
        return Task.CompletedTask;
    }
}
