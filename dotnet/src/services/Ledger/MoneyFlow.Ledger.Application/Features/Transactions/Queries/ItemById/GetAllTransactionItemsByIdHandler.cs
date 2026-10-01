using MediatR;
using Terminex.Common.Results;
using Shared.Ledger.Contracts.Transactions.Response;
using MoneyFlow.Ledger.Application.Abstractions.Repositories.Transactions;

namespace MoneyFlow.Ledger.Application.Features.Transactions.Queries.ItemById
{
    public sealed class GetAllTransactionItemsByIdHandler(ITransactionReadOnlyRepository repository) 
        : IRequestHandler<GetAllTransactionItemsByIdQuery, Result<List<TransactionItemResponse>>>
    {
        public async Task<Result<List<TransactionItemResponse>>> Handle(GetAllTransactionItemsByIdQuery request, CancellationToken cancellationToken)
        {
            var transactionItems = await repository.GetAllTransactionAsync(request.TransactionId, cancellationToken);

            return transactionItems;
        }
    }
}