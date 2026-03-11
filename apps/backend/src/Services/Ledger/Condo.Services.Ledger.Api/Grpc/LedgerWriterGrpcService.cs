using Condo.BuildingBlocks.Hosting;
using Condo.Contracts.Grpc.Ledger;
using Condo.Modules.Finance.Application.Liabilities;
using Grpc.Core;

namespace Condo.Services.Ledger.Api.Grpc;

internal sealed class LedgerWriterGrpcService : LedgerWriter.LedgerWriterBase
{
    private readonly GenerateLiabilitiesFromExpenseHandler _generateLiabilitiesFromExpenseHandler;

    public LedgerWriterGrpcService(GenerateLiabilitiesFromExpenseHandler generateLiabilitiesFromExpenseHandler)
    {
        _generateLiabilitiesFromExpenseHandler = generateLiabilitiesFromExpenseHandler;
    }

    public override async Task<GenerateLiabilitiesResponse> GenerateLiabilities(GenerateLiabilitiesRequest request, ServerCallContext context)
    {
        var buildingId = GrpcContractSerialization.ParseGuid(request.BuildingId, "building_id");
        var expenseId = GrpcContractSerialization.ParseGuid(request.ExpenseId, "expense_id");

        var result = await _generateLiabilitiesFromExpenseHandler.Handle(buildingId, expenseId, context.CancellationToken);
        if (result is null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, "Ledger workflow target was not found."));
        }

        return new GenerateLiabilitiesResponse
        {
            ExpenseId = result.ExpenseId.ToString(),
            LiabilitiesCount = result.LiabilitiesCount,
            TotalAmount = Convert.ToDouble(result.TotalAmount),
            DueDateUtc = GrpcContractSerialization.FormatUtcDateTime(result.DueDateUtc)
        };
    }
}
