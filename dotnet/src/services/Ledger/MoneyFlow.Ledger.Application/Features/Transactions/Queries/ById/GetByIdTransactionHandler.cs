using MediatR;
using Terminex.Common.Results;
using Shared.Ledger.Contracts.Transactions.Response;
using MoneyFlow.Ledger.Application.Abstractions.Repositories.Transactions;

namespace MoneyFlow.Ledger.Application.Features.Transactions.Queries.ById
{
    public sealed class GetByIdTransactionHandler(ITransactionReadOnlyRepository repository) 
        : IRequestHandler<GetByIdTransactionQuery, Result<TransactionResponse>>
    {
        public async Task<Result<TransactionResponse>> Handle(GetByIdTransactionQuery request, CancellationToken cancellationToken)
        {
            var transaction = await repository.GetByIdAsync(request.UserId, request.TransactionId, cancellationToken);

            if (transaction == null)
                return Error.NotFound("Транзакция не найдена!");

            return transaction;
        }
    }
}