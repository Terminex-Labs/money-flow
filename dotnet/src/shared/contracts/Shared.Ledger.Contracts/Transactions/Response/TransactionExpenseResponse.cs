namespace Shared.Ledger.Contracts.Transactions.Response
{
    public sealed record TransactionExpenseResponse(string Id, string TypeTransactionId, string AccountId, decimal Amount, DateOnly CreateAt, string? Comment);
}