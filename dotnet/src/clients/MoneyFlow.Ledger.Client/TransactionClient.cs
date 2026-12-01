using Shared.Http;
using System.Text.Json;
using System.Net.Http.Json;
using Terminex.Common.Results;
using Shared.Client.Abstraction;
using Microsoft.Extensions.Options;
using Shared.Ledger.Contracts.Transactions.Request;
using Shared.Ledger.Contracts.Transactions.Response;

namespace MoneyFlow.Ledger.Client
{
    public sealed class TransactionClient(HttpClient http, IOptions<JsonSerializerOptions> options) : HttpService(http, options.Value), ITransactionClient
    {
        private readonly string _url = "api/v1/transaction";

        public async Task<Result<CreatedTransactionResponse>> CreateExpenseAsync(CreateTransactionExpenseRequest request, CancellationToken ctn = default)
            => await CatchResponseAsync<CreatedTransactionResponse>(async ct => await _http.PostAsJsonAsync($"{_url}/expense", request, ct), ctn);

        public async Task<Result<CreatedTransactionResponse>> CreateIncomeAsync(CreateTransactionIncomeRequest request, CancellationToken ctn = default)
            => await CatchResponseAsync<CreatedTransactionResponse>(async ct => await _http.PostAsJsonAsync($"{_url}/income", request, ct), ctn);

        public async Task<Result<CreatedTransactionResponse>> CreateTransferAsync(CreateTransactionTransferRequest request, CancellationToken ctn = default)
            => await CatchResponseAsync<CreatedTransactionResponse>(async ct => await _http.PostAsJsonAsync($"{_url}/transfer", request, ct), ctn);

        public async Task<Result<List<TransactionResponse>>> GetAllAsync(CancellationToken ctn = default)
            => await CatchResponseAsync<List<TransactionResponse>>(async ct => await _http.GetAsync(_url, ct), ctn);

        public async Task<Result<TransactionResponse>> GetByIdAsync(Guid id, CancellationToken ctn = default)
            => await CatchResponseAsync<TransactionResponse>(async ct => await _http.GetAsync($"{_url}/{id}", ct), ctn);

        public async Task<Result<List<TransactionItemResponse>>> GetAllItemsAsync(Guid id, CancellationToken ctn = default)
            => await CatchResponseAsync<List<TransactionItemResponse>>(async ct => await _http.GetAsync($"{_url}/items/{id}", ct), ctn);
    }
}