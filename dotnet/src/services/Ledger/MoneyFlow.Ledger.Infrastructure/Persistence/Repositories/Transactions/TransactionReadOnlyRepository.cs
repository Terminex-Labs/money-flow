using Dapper;
using System.Data;
using Shared.Dapper;
using Shared.Ledger.Contracts.Transactions.Response;
using MoneyFlow.Ledger.Infrastructure.Persistence.Constants;
using MoneyFlow.Ledger.Application.Abstractions.Repositories.Transactions;

namespace MoneyFlow.Ledger.Infrastructure.Persistence.Repositories.Transactions
{
    internal sealed class TransactionReadOnlyRepository(IDbConnection connection) 
        : ReadOnlyRepository<TransactionResponse>(connection, TableNames.Transaction), ITransactionReadOnlyRepository
    {
        public async Task<List<TransactionResponse>> GetAllAsync(Guid userId, CancellationToken ct)
        {
            string query = SqlLoader.Load<TransactionReadOnlyRepository>("GetAllTransactionByUserId.sql");

            var transactions = await _connection.QueryAsync<TransactionResponse>(query, new { userId });

            return [.. transactions];
        }
        
        public async Task<TransactionResponse> GetByIdAsync(Guid userId, Guid transactionId, CancellationToken ct)
        {
            string query = SqlLoader.Load<TransactionReadOnlyRepository>("GetByIdTransactionByUserId.sql");

            var transactions = await _connection.QueryFirstAsync<TransactionResponse>(query, new { userId, transactionId });

            return transactions;
        }

        public async Task<List<TransactionItemResponse>> GetAllTransactionAsync(Guid transactionId, CancellationToken ct)
        {
            string query = SqlLoader.Load<TransactionReadOnlyRepository>("GetAllTransactionItemsByTransactionId.sql");

            var transactionItems = await _connection.QueryAsync<TransactionItemResponse>(query, new { transactionId });

            return [.. transactionItems];
        }
    }
}