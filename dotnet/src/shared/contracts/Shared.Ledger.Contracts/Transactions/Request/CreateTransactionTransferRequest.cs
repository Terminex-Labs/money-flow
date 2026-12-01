namespace Shared.Ledger.Contracts.Transactions.Request
{
    public sealed record CreateTransactionTransferRequest(string FromAccountId, string ToAccountId, decimal Amount, DateOnly CreateAt, string? Comment);
}