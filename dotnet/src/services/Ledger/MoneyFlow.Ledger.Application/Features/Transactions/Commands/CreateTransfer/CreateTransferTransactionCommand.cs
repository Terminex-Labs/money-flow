using MediatR;
using Terminex.Common.Results;
using Shared.Ledger.Contracts.Transactions.Response;

namespace MoneyFlow.Ledger.Application.Features.Transactions.Commands.CreateTransfer
{
    public sealed record CreateTransferTransactionCommand(Guid UserId, Guid TypeTransactionId, Guid FromAccountId, Guid ToAccountId, decimal Amount, DateOnly CreateAt) : IRequest<Result<CreatedTransferTransactionResponse>>;
}