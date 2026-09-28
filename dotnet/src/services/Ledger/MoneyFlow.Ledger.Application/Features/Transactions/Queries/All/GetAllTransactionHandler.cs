using MediatR;
using Terminex.Common.Results;
using Shared.Ledger.Contracts.Transactions.Response;
using MoneyFlow.Ledger.Application.Abstractions.Repositories.Transactions;

namespace MoneyFlow.Ledger.Application.Features.Transactions.Queries.All
{
    public sealed class GetAllTransactionHandler(ITransactionReadOnlyRepository repository) 
        : IRequestHandler<GetAllTransactionQuery, Result<List<TransactionResponse>>>
    {
        public async Task<Result<List<TransactionResponse>>> Handle(GetAllTransactionQuery request, CancellationToken cancellationToken)
        {
            var transactions = await repository.GetAllAsync(request.UserId, cancellationToken);

            return transactions;
        }
    }
}