using MediatR;
using Terminex.Common.Results;
using Shared.Ledger.Contracts.Transactions.Response;

namespace MoneyFlow.Ledger.Application.Features.Transactions.Queries.ById
{
    public sealed record GetByIdTransactionQuery(Guid UserId, Guid TransactionId) : IRequest<Result<TransactionResponse>>;
}