namespace Shared.Ledger.Contracts.Transactions.Response
{
    public sealed record TransactionTransferResponse(string Id, string TypeTransactionId, string FromAccountId, string ToAccountId, decimal Amount, DateOnly CreateAt, string? Comment);
}