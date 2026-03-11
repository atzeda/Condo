using Condo.BuildingBlocks.Hosting;
using Condo.Contracts.Grpc.Ledger;
using Condo.Modules.Orchestration.Application.Abstractions;
using Grpc.Core;

namespace Condo.Services.BillingOrchestration.Api.Grpc;

internal sealed class LedgerWriterGrpcClientAdapter : ILedgerWorkflowGateway
{
    private readonly LedgerWriter.LedgerWriterClient _client;

    public LedgerWriterGrpcClientAdapter(LedgerWriter.LedgerWriterClient client)
    {
        _client = client;
    }

    public async Task<GenerateLiabilitiesSnapshot?> GenerateLiabilitiesAsync(Guid buildingId, Guid expenseId, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _client.GenerateLiabilitiesAsync(
                new GenerateLiabilitiesRequest
                {
                    BuildingId = buildingId.ToString(),
                    ExpenseId = expenseId.ToString()
                },
                cancellationToken: cancellationToken);

            return new GenerateLiabilitiesSnapshot(
                Guid.Parse(response.ExpenseId),
                response.LiabilitiesCount,
                (decimal)response.TotalAmount,
                GrpcContractSerialization.ParseUtcDateTime(response.DueDateUtc, "due_date_utc"));
        }
        catch (RpcException exception) when (exception.StatusCode == StatusCode.NotFound)
        {
            return null;
        }
    }
}
