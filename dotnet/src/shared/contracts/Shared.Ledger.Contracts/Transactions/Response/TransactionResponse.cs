namespace Shared.Ledger.Contracts.Transactions.Response
{
    public sealed record TransactionResponse
    (
        string Id,
        string TransactionType,
        string TypeTransactionId,
        decimal Amount,
        DateOnly CreateAt,
        string? Comment,
        
        string? AccountId,
        string? FromAccountId,
        string? ToAccountId,
        bool HasItems
    );
}