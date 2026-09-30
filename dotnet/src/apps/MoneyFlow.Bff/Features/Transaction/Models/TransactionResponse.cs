namespace MoneyFlow.Bff.Features.Transaction.Models
{
    // Главный объект транзакции для фронта
    public sealed record TransactionResponse
    (
        string Id, 
        string TransactionType,
        TransactionTypeResponse TypeInfo, 
        DateOnly CreateAt, 
        string? Comment,
        
        List<TransactionItemResponse> Items,

        ExpenseDataResponse? Expense,
        IncomeDataResponse? Income,
        TransferDataResponse? Transfer
    );

    // --- СПЕЦИФИКА ТИПОВ ---

    public sealed record ExpenseDataResponse(string Id, AccountResponse? Account, decimal Amount);
    
    public sealed record IncomeDataResponse(string Id, AccountResponse? Account, decimal Amount);
    
    public sealed record TransferDataResponse(string Id, AccountResponse? FromAccount, AccountResponse? ToAccount, decimal Amount);

    // --- СПРАВОЧНИКИ И СУЩНОСТИ ---

    public sealed record TransactionTypeResponse(string Id, string Name);

    public sealed record TransactionItemResponse(string Id, string Name, decimal Price, int Quantity);

    #region Account & References
    
    public sealed record AccountResponse
    (
        string Id, 
        string Name, 
        AccountTypeResponse? Type, 
        CurrencyResponse? Currency, 
        decimal Balance, 
        bool IsActive
    );

    public sealed record AccountTypeResponse(string Id, string Name);

    public sealed record CurrencyResponse(string Id, string ShortName, string Unicode, string FullName);

    #endregion
}