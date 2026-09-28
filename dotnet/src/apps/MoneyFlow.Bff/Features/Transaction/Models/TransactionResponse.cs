namespace MoneyFlow.Bff.Features.Transaction.Models
{
    public sealed record TransactionResponse
    (
        string Id, 
        string TransactionType, // "Expense", "Income" или "Transfer"
        TransactionDataTypeTransactionResponse? TypeTransaction, 
        DateOnly CreateAt, 
        string? Comment,
        List<TransactionItemResponse> Items, // Список, не nullable объект!
        TransactionDataExpenseResponse? Expense,
        TransactionDataIncomeResponse? Income,
        TransactionDataTransferResponse? Transfer
    );

    public sealed record TransactionDataTypeTransactionResponse(string Id, string Name);

    // Account теперь внутри каждого типа транзакции
    public sealed record TransactionDataExpenseResponse(string Id, AccountDto? Account, decimal Amount);
    public sealed record TransactionDataIncomeResponse(string Id, AccountDto? Account, decimal Amount);
    public sealed record TransactionDataTransferResponse(string Id, AccountDto? FromAccount, AccountDto? ToAccount, decimal Amount);

    public sealed record TransactionItemResponse(string Id, string TransactionId, string Name, decimal Price, int Quantity);
    
    #region Account
    public sealed record AccountDto
    (
        string Id, 
        string Name, 
        AccountTypeDto? Type, 
        CurrencyDto? Currency, 
        decimal Balance, 
        bool IsActive
    );

    public sealed record AccountTypeDto(string Id, string Name);
    public sealed record CurrencyDto(string Id, string ShortName, string Unicode, string FullName);
    #endregion
}

// namespace MoneyFlow.Bff.Features.Transaction.Models
// {
//     // Главный объект транзакции для фронта
//     public sealed record TransactionResponse
//     (
//         string Id, 
//         string TransactionType,
//         TransactionTypeDto TypeInfo, 
//         DateOnly CreateAt, 
//         string? Comment,
        
//         List<TransactionItemDto> Items,

//         ExpenseDataDto? Expense,
//         IncomeDataDto? Income,
//         TransferDataDto? Transfer
//     );

//     // --- СПЕЦИФИКА ТИПОВ ---

//     public sealed record ExpenseDataDto(string Id, AccountDto? Account, decimal Amount);
    
//     public sealed record IncomeDataDto(string Id, AccountDto? Account, decimal Amount);
    
//     public sealed record TransferDataDto(string Id, AccountDto? FromAccount, AccountDto? ToAccount, decimal Amount);

//     // --- СПРАВОЧНИКИ И СУЩНОСТИ ---

//     public sealed record TransactionTypeDto(string Id, string Name);

//     public sealed record TransactionItemDto(string Id, string Name, decimal Price, int Quantity);

//     #region Account & References
    
//     public sealed record AccountDto
//     (
//         string Id, 
//         string Name, 
//         AccountTypeDto? Type, 
//         CurrencyDto? Currency, 
//         decimal Balance, 
//         bool IsActive
//     );

//     public sealed record AccountTypeDto(string Id, string Name);

//     public sealed record CurrencyDto(string Id, string ShortName, string Unicode, string FullName);

//     #endregion
// }