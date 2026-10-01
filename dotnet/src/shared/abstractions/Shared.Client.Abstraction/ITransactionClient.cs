using Terminex.Common.Results;
using Shared.Ledger.Contracts.Transactions.Request;
using Shared.Ledger.Contracts.Transactions.Response;

namespace Shared.Client.Abstraction
{
    public interface ITransactionClient
    {
        Task<Result<CreatedTransactionResponse>> CreateExpenseAsync(CreateTransactionExpenseRequest request, CancellationToken ctn = default);
        Task<Result<CreatedTransactionResponse>> CreateIncomeAsync(CreateTransactionIncomeRequest request, CancellationToken ctn = default);
        Task<Result<CreatedTransactionResponse>> CreateTransferAsync(CreateTransactionTransferRequest request, CancellationToken ctn = default);
        Task<Result<List<TransactionResponse>>> GetAllAsync(CancellationToken ctn = default);
        Task<Result<TransactionResponse>> GetByIdAsync(Guid transactionId, CancellationToken ctn = default);
        Task<Result<List<TransactionItemResponse>>> GetAllItemsAsync(Guid id, CancellationToken ctn = default);
    }
}