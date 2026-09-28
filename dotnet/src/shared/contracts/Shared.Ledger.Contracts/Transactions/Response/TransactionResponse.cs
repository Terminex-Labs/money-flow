namespace Shared.Ledger.Contracts.Transactions.Response
{
    public sealed record TransactionResponse
    (
        List<TransactionExpenseResponse> Expense,
        List<TransactionIncomeResponse> Income,
        List<TransactionTransferResponse> Transfer,
        List<TransactionItemResponse> Items
    );
}