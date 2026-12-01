using MediatR;
using Terminex.Common.Results;
using Shared.Ledger.Contracts.Transactions.Response;

namespace MoneyFlow.Ledger.Application.Features.Transactions.Queries.All
{
    public sealed record GetAllTransactionQuery(Guid UserId) : IRequest<Result<List<TransactionResponse>>>;
}