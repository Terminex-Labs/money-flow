namespace Shared.Ledger.Contracts.Transactions.Request
{
    public sealed record TransactionItemRequest(string Name, decimal Price, int Quantity);
}