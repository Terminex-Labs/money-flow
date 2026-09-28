namespace MoneyFlow.Ledger.Application.Features.Transactions.Commands
{
    public sealed record TransactionItemCommand(string Name, decimal Price, int Quantity);
}