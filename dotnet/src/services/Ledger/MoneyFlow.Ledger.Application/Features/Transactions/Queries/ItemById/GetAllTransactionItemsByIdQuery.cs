using MediatR;
using Terminex.Common.Results;
using Shared.Ledger.Contracts.Transactions.Response;

namespace MoneyFlow.Ledger.Application.Features.Transactions.Queries.ItemById
{
    public sealed record GetAllTransactionItemsByIdQuery(Guid TransactionId) : IRequest<Result<List<TransactionItemResponse>>>;
}