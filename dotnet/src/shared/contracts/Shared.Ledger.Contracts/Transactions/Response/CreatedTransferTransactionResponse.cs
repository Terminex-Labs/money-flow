namespace Shared.Ledger.Contracts.Transactions.Response
{
    public sealed record CreatedTransferTransactionResponse(string ExpenseId, string IncomeId);
}