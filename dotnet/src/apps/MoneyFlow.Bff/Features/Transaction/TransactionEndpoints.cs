using Microsoft.AspNetCore.Mvc;
using MoneyFlow.Bff.Features.Account.Models;
using Shared.Api.Extensions;
using Shared.Client.Abstraction;
using Shared.Ledger.Contracts.Transactions.Request;

namespace MoneyFlow.Bff.Features.Transaction
{
    public static class TransactionEndpoints
    {
        public static readonly string _url = "api/v1/transaction";

        public static void MapTransaction(this IEndpointRouteBuilder app)
        {
            app.MapPost($"{_url}/expense", async 
                (
                    [FromBody] CreateTransactionExpenseRequest request,
                    [FromServices] ITransactionClient transactionClient,
                    [FromServices] ILogger<Program> logger,
                    CancellationToken ct = default
                ) =>
            {
                var result = await transactionClient.CreateExpenseAsync(request, ct);

                return result.Match
                (
                    onSuccess: () => Results.Ok(result.Value),
                    onFailure: errors =>
                    {
                        logger.LogError("Во время выполнения `TransactionEndpoints` в `api/v1/transaction/post/expense`, пришел не удачный ответ от `ITransactionClient` в методе `CreateExpenseAsync`! Ошибка: {Errors}", result.StringMessage);
                        return errors.MapToMinimalApiResult();
                    }
                );
            }).RequireAuthorization();
            
            app.MapPost($"{_url}/income", async 
                (
                    [FromBody] CreateTransactionIncomeRequest request,
                    [FromServices] ITransactionClient transactionClient,
                    [FromServices] ILogger<Program> logger,
                    CancellationToken ct = default
                ) =>
            {
                var result = await transactionClient.CreateIncomeAsync(request, ct);

                return result.Match
                (
                    onSuccess: () => Results.Ok(result.Value),
                    onFailure: errors =>
                    {
                        logger.LogError("Во время выполнения `TransactionEndpoints` в `api/v1/transaction/post/income`, пришел не удачный ответ от `ITransactionClient` в методе `CreateIncomeAsync`! Ошибка: {Errors}", result.StringMessage);
                        return errors.MapToMinimalApiResult();
                    }
                );
            }).RequireAuthorization();
            
            app.MapPost($"{_url}/transfer", async 
                (
                    [FromBody] CreateTransactionTransferRequest request,
                    [FromServices] ITransactionClient transactionClient,
                    [FromServices] ILogger<Program> logger,
                    CancellationToken ct = default
                ) =>
            {
                var result = await transactionClient.CreateTransferAsync(request, ct);

                return result.Match
                (
                    onSuccess: () => Results.Ok(result.Value),
                    onFailure: errors =>
                    {
                        logger.LogError("Во время выполнения `TransactionEndpoints` в `api/v1/transaction/post/transfer`, пришел не удачный ответ от `ITransactionClient` в методе `CreateTransferAsync`! Ошибка: {Errors}", result.StringMessage);
                        return errors.MapToMinimalApiResult();
                    }
                );
            }).RequireAuthorization();

            app.MapGet(_url, async 
                (
                    [FromServices] IAccountClient accountClient, 
                    [FromServices] ICurrencyClient currencyClient,
                    [FromServices] ITypeAccountClient typeAccountClient,
                    [FromServices] ITypeTransactionClient typeTransactionClient,
                    [FromServices] ITransactionClient transactionClient,
                    [FromServices] ILogger<Program> logger,
                    CancellationToken ct = default
                ) =>
            {
                // 1. Получаем все данные
                var resultAccount = await accountClient.GetAllAsync(ct);
                var resultCurrency = await currencyClient.GetAllAsync(ct);
                var resultTypeAccount = await typeAccountClient.GetAllAsync(ct);
                var resultTypeTransaction = await typeTransactionClient.GetAllAsync(ct);
                var resultTransaction = await transactionClient.GetAllAsync(ct);

                if (resultAccount.IsFailure || resultCurrency.IsFailure || 
                    resultTypeAccount.IsFailure || resultTypeTransaction.IsFailure || 
                    resultTransaction.IsFailure)
                {
                    logger.LogError("Ошибка при получении данных в TransactionEndpoints. Account: {AccountError}, Currency: {CurrencyError}, TypeAccount: {TypeAccountError}, TypeTransaction: {TypeTransactionError}, Transaction: {TransactionError}",
                        resultAccount.StringMessage, resultCurrency.StringMessage, 
                        resultTypeAccount.StringMessage, resultTypeTransaction.StringMessage, 
                        resultTransaction.StringMessage);
                    
                    return Results.Problem("Ошибка при получении данных");
                }

                var accounts = resultAccount.Value;
                var currencies = resultCurrency.Value;
                var typeAccounts = resultTypeAccount.Value;
                var typeTransactions = resultTypeTransaction.Value;
                var transactions = resultTransaction.Value;

                Models.AccountResponse? MapAccount(string? accountId)
                {
                    if (string.IsNullOrWhiteSpace(accountId)) return null;
                    
                    var acc = accounts.FirstOrDefault(a => a.Id.ToString() == accountId);
                    if (acc == null) return null;

                    var typeAcc = typeAccounts.FirstOrDefault(t => t.Id == acc.TypeAccountId);
                    var curr = currencies.FirstOrDefault(c => c.Id == acc.CurrencyId);

                    return new Models.AccountResponse(
                        acc.Id.ToString(),
                        acc.Name,
                        typeAcc == null ? null : new Models.AccountTypeResponse(typeAcc.Id.ToString(), typeAcc.Name),
                        curr == null ? null : new Models.CurrencyResponse(curr.Id.ToString(), curr.ShortName, curr.Unicode, curr.FullName),
                        acc.Balance,
                        acc.IsActive
                    );
                }

                var response = transactions.Select(t =>
                {
                    var typeInfo = typeTransactions.FirstOrDefault(tt => tt.Id.ToString() == t.TypeTransactionId);
                    var typeDto = new Models.TransactionTypeResponse(typeInfo!.Id.ToString(), typeInfo.Name);

                    string transactionType = typeInfo.Name switch
                    {
                        "Расход" => "Expense",
                        "Доход" => "Income", 
                        "Перевод" => "Transfer",
                        _ => "Transfer"
                    };

                    // var items = t.Items.Select(i => new Models.TransactionItemDto(i.Id, i.Name, i.Price, i.Quantity)).ToList();

                    Models.ExpenseDataResponse? expenseData = transactionType == "Expense" 
                        ? new Models.ExpenseDataResponse(t.Id, MapAccount(t.AccountId), t.Amount) : null;
                        
                    Models.IncomeDataResponse? incomeData = transactionType == "Income" 
                        ? new Models.IncomeDataResponse(t.Id, MapAccount(t.AccountId), t.Amount) : null;
                        
                    Models.TransferDataResponse? transferData = transactionType == "Transfer" 
                        ? new Models.TransferDataResponse(t.Id, MapAccount(t.FromAccountId), MapAccount(t.ToAccountId), t.Amount) : null;

                    return new Models.TransactionResponse(
                        t.Id,
                        transactionType,
                        typeDto,
                        t.CreateAt,
                        t.Comment,
                        [],
                        // items,
                        expenseData,
                        incomeData,
                        transferData,
                        t.HasItems
                    );
                }).ToList();

                return Results.Ok(response);
            }).RequireAuthorization();

            app.MapGet("api/v1/transaction/items/{id}", async 
                (
                    [FromRoute] Guid id,
                    [FromServices] ITransactionClient transactionClient,
                    [FromServices] ILogger<Program> logger,
                    CancellationToken ct = default
                ) =>
            {
                var transactionResult = await transactionClient.GetByIdAsync(id, ct);
                var itemsResult = await transactionClient.GetAllItemsAsync(Guid.Parse(transactionResult.Value.Id), ct);

                return itemsResult.Match
                (
                    onSuccess: () => Results.Ok(itemsResult.Value),
                    onFailure: errors =>
                    {
                        logger.LogError("Во время выполнения `TransactionEndpoints` в `api/v1/transaction/get/items`, пришел не удачный ответ от `ITransactionClient` в методе `GetAllItems`! Ошибка: {Errors}", itemsResult.StringMessage);
                        return errors.MapToMinimalApiResult();
                    }
                );
            }).RequireAuthorization();
        }
    }
}