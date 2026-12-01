namespace Shared.Ledger.Contracts.Transactions.Response
{
    public sealed record TransactionItemResponse(string Id, string TransactionId, string Name, int Quantity, decimal Price, decimal Total);
}