using Condo.BuildingBlocks.Hosting;
using Condo.Contracts.Grpc.ExpenseAllocation;
using Condo.Modules.ExpenseAllocation.Application;
using Grpc.Core;
using ExpenseAllocationMessage = Condo.Contracts.Grpc.ExpenseAllocation.ExpenseAllocation;

namespace Condo.Services.ExpenseAllocation.Api.Grpc;

internal sealed class ExpenseAllocationReaderGrpcService : ExpenseAllocationReader.ExpenseAllocationReaderBase
{
    private readonly GetExpenseByIdHandler _getExpenseByIdHandler;
    private readonly ListExpenseAllocationsByExpenseHandler _listExpenseAllocationsByExpenseHandler;

    public ExpenseAllocationReaderGrpcService(
        GetExpenseByIdHandler getExpenseByIdHandler,
        ListExpenseAllocationsByExpenseHandler listExpenseAllocationsByExpenseHandler)
    {
        _getExpenseByIdHandler = getExpenseByIdHandler;
        _listExpenseAllocationsByExpenseHandler = listExpenseAllocationsByExpenseHandler;
    }

    public override async Task<GetExpenseResponse> GetExpense(GetExpenseRequest request, ServerCallContext context)
    {
        var expenseId = GrpcContractSerialization.ParseGuid(request.ExpenseId, "expense_id");
        var expense = await _getExpenseByIdHandler.Handle(expenseId, context.CancellationToken);
        if (expense is null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, "Expense was not found."));
        }

        return new GetExpenseResponse
        {
            ExpenseId = expense.Id.ToString(),
            BuildingId = expense.BuildingId.ToString(),
            Title = expense.Title,
            Amount = Convert.ToDouble(expense.Amount),
            Category = expense.Category,
            CreatedAtUtc = GrpcContractSerialization.FormatUtcDateTime(expense.CreatedAtUtc)
        };
    }

    public override async Task<ListAllocationsByExpenseResponse> ListAllocationsByExpense(ListAllocationsByExpenseRequest request, ServerCallContext context)
    {
        var expenseId = GrpcContractSerialization.ParseGuid(request.ExpenseId, "expense_id");
        var allocations = await _listExpenseAllocationsByExpenseHandler.Handle(expenseId, context.CancellationToken);

        var response = new ListAllocationsByExpenseResponse();
        response.Allocations.AddRange(allocations.Select(allocation => new ExpenseAllocationMessage
        {
            UnitId = allocation.UnitId.ToString(),
            UnitNumber = allocation.UnitNumber,
            AllocatedAmount = Convert.ToDouble(allocation.AllocatedAmount)
        }));

        return response;
    }
}
