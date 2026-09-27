using MediatR;
using Terminex.Common.Results;
using Shared.Ledger.Contracts.Transactions.Response;

namespace MoneyFlow.Ledger.Application.Features.Transactions.Commands.CreateExpense
{
    public sealed record CreateExpenseTransactionCommand(Guid UserId, Guid TypeTransactionId, Guid AccountId, decimal Amount, DateOnly CreateAt, List<TransactionItemCommand> Items) : IRequest<Result<CreatedTransactionResponse>>;

    public sealed record TransactionItemCommand(string Id, string TransactionId, string Name, decimal Price, int Quantity);
}