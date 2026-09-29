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
        string? ToAccountId
        // List<TransactionItemResponse> Items
    );

    // public sealed record TransactionItemResponse
    // (
    //     string Id 
    //     string Name 
    //     decimal Price 
    //     int Quantity 
    // )


    // public sealed record TransactionResponse
    // (
    //     List<TransactionExpenseResponse> Expense,
    //     List<TransactionIncomeResponse> Income,
    //     List<TransactionTransferResponse> Transfer,
    //     List<TransactionItemResponse> Items
    // );
}