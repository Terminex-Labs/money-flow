namespace Shared.Ledger.Contracts.Transactions.Request
{
    public sealed record CreateTransactionExpenseRequest(string AccountId, decimal Amount, DateOnly CreateAt, string? Comment, List<TransactionItemRequest> Items);
}