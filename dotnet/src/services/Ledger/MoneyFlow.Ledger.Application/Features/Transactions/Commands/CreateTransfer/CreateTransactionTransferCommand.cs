using MediatR;
using Terminex.Common.Results;
using Shared.Ledger.Contracts.Transactions.Response;

namespace MoneyFlow.Ledger.Application.Features.Transactions.Commands.CreateTransfer
{
    public sealed record CreateTransactionTransferCommand(Guid UserId, Guid FromAccountId, Guid ToAccountId, decimal Amount, DateOnly CreateAt, string? Comment) : IRequest<Result<CreatedTransactionResponse>>;
}