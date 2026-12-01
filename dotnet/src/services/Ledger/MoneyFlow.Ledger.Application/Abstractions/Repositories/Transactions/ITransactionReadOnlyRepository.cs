using Shared.Kernel.Abstractions;
using Shared.Ledger.Contracts.Transactions.Response;

namespace MoneyFlow.Ledger.Application.Abstractions.Repositories.Transactions
{
    public interface ITransactionReadOnlyRepository : IReadOnlyRepository<TransactionResponse>
    {
        Task<List<TransactionResponse>> GetAllAsync(Guid userId, CancellationToken ct);
        Task<TransactionResponse> GetByIdAsync(Guid userId, Guid transactionId, CancellationToken ct);
        Task<List<TransactionItemResponse>> GetAllTransactionAsync(Guid transactionId, CancellationToken ct);
    }
}