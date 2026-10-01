namespace MoneyFlow.Bff.Features.Transaction.Models
{
    public sealed record TransactionItemResponse(string Id, string TransactionId, string Name, decimal Price, int Quantity);
}