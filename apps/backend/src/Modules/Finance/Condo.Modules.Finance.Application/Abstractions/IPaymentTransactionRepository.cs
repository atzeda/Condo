using Condo.Modules.Finance.Domain.Payments;

namespace Condo.Modules.Finance.Application.Abstractions;

public interface IPaymentTransactionRepository
{
    Task AddAsync(PaymentTransaction transaction, CancellationToken cancellationToken = default);
}
