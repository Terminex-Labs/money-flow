namespace Shared.Ledger.Contracts.Transactions.Request
{
    public sealed record TransactionItemRequest(string Name, int Quantity, decimal Price, decimal Total);
}