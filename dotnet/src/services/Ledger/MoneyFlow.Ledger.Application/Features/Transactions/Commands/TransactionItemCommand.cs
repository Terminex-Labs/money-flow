namespace MoneyFlow.Ledger.Application.Features.Transactions.Commands
{
    public sealed record TransactionItemCommand(string Name, int Quantity, decimal Price, decimal Total);
}