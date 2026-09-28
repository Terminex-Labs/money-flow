using MediatR;
using Terminex.Common.Results;
using Shared.Ledger.Contracts.Transactions.Response;

namespace MoneyFlow.Ledger.Application.Features.Transactions.Commands.CreateExpense
{
    public sealed record CreateTransactionExpenseCommand(Guid UserId, Guid AccountId, decimal Amount, DateOnly CreateAt, string? Comment, List<TransactionItemCommand> Items) : IRequest<Result<CreatedTransactionResponse>>;
}