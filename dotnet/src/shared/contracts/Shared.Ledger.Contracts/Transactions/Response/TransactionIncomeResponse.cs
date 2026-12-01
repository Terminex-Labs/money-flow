namespace Shared.Ledger.Contracts.Transactions.Response
{
    public sealed record TransactionIncomeResponse(string Id, string TypeTransactionId, string AccountId, decimal Amount, DateOnly CreateAt, string? Comment);
}