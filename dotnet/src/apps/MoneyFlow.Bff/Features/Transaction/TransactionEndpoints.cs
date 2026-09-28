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

            // app.MapGet(_url, async 
            //     (
            //         [FromServices] IAccountClient accountClient, 
            //         [FromServices] ICurrencyClient currencyClient,
            //         [FromServices] ITypeAccountClient typeAccountClient,
            //         [FromServices] ITypeTransactionClient typeTransactionClient,
            //         [FromServices] ITransactionClient transactionClient,
            //         [FromServices] ILogger<Program> logger,
            //         CancellationToken ct = default
            //     ) =>
            // {
            //     // 1. Получаем все данные
            //     var resultAccount = await accountClient.GetAllAsync(ct);
            //     var resultCurrency = await currencyClient.GetAllAsync(ct);
            //     var resultTypeAccount = await typeAccountClient.GetAllAsync(ct);
            //     var resultTypeTransaction = await typeTransactionClient.GetAllAsync(ct);
            //     var resultTransaction = await transactionClient.GetAllAsync(ct);

            //     // 2. Проверяем, что все запросы успешны
            //     if (!resultAccount.IsSuccess || !resultCurrency.IsSuccess || 
            //         !resultTypeAccount.IsSuccess || !resultTypeTransaction.IsSuccess || 
            //         !resultTransaction.IsSuccess)
            //     {
            //         logger.LogError("Ошибка при получении данных в TransactionEndpoints. Account: {AccountError}, Currency: {CurrencyError}, TypeAccount: {TypeAccountError}, TypeTransaction: {TypeTransactionError}, Transaction: {TransactionError}",
            //             resultAccount.StringMessage, resultCurrency.StringMessage, 
            //             resultTypeAccount.StringMessage, resultTypeTransaction.StringMessage, 
            //             resultTransaction.StringMessage);
                    
            //         return Results.Problem("Ошибка при получении данных");
            //     }
            // }).RequireAuthorization();
        }
    }
}