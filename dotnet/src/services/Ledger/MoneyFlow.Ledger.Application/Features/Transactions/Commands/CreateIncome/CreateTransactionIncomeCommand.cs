using MediatR;
using Terminex.Common.Results;
using Shared.Ledger.Contracts.Transactions.Response;

namespace MoneyFlow.Ledger.Application.Features.Transactions.Commands.CreateIncome
{
    public sealed record CreateTransactionIncomeCommand(Guid UserId, Guid AccountId, decimal Amount, DateOnly CreateAt, string? Comment, List<TransactionItemCommand> Items) : IRequest<Result<CreatedTransactionResponse>>;
}