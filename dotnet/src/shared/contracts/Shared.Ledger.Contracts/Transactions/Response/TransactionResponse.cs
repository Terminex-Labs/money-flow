namespace Shared.Ledger.Contracts.Transactions.Response
{
    public sealed record TransactionResponse(string Id, string TypeTransactionId, string AccountId, decimal Amount, DateOnly CreateAt, List<TransactionItemResponse> Items);

    public sealed record TransactionItemResponse(string Id, string TransactionId, string Name, decimal Price, int Quantity);
}