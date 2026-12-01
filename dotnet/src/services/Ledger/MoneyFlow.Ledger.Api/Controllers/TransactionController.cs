using MediatR;
using Shared.Api;
using Shared.Api.Extensions;
using Terminex.Common.Results;
using Microsoft.AspNetCore.Mvc;
using Shared.Ledger.Contracts.Transactions.Request;
using MoneyFlow.Ledger.Application.Features.Transactions.Commands;
using MoneyFlow.Ledger.Application.Features.Transactions.Commands.CreateExpense;
using MoneyFlow.Ledger.Application.Features.Transactions.Commands.CreateIncome;
using MoneyFlow.Ledger.Application.Features.Transactions.Commands.CreateTransfer;
using MoneyFlow.Ledger.Application.Features.Transactions.Queries.All;
using MoneyFlow.Ledger.Application.Features.Transactions.Queries.ItemById;
using MoneyFlow.Ledger.Application.Features.Transactions.Queries.ById;

namespace MoneyFlow.Ledger.Api.Controllers
{
    [ApiController]
    [Route("api/v1/transaction")]
    public class TransactionController(IMediator mediator) : Controller
    {
        [HttpPost("expense")]
        public async Task<IActionResult> CreateExpense([FromBody] CreateTransactionExpenseRequest request, CancellationToken ct = default)
        {
            Result<ExtractData> extractResult = this.CredentialsAccessData(User);

            if (extractResult.IsFailure)
                return extractResult.Value.ActionResult;

            var command = new CreateTransactionExpenseCommand
            (
                extractResult.Value.UserId,
                Guid.Parse(request.AccountId),
                request.Amount,
                request.CreateAt,
                request.Comment,
                [.. 
                    request.Items.Select
                    (
                        item => new TransactionItemCommand
                        (
                            item.Name,
                            item.Quantity,
                            item.Price,
                            item.Total
                        )
                    )
                ]
            );

            var result = await mediator.Send(command, ct);

            return result.Match
            (
                onSuccess: () => Ok(result.Value),
                onFailure: error => this.MapActionResult(error)
            );
        }
        
        [HttpPost("income")]
        public async Task<IActionResult> CreateIncome([FromBody] CreateTransactionIncomeRequest request, CancellationToken ct = default)
        {
            Result<ExtractData> extractResult = this.CredentialsAccessData(User);

            if (extractResult.IsFailure)
                return extractResult.Value.ActionResult;

            var command = new CreateTransactionIncomeCommand
            (
                extractResult.Value.UserId,
                Guid.Parse(request.AccountId),
                request.Amount,
                request.CreateAt,
                request.Comment,
                [.. 
                    request.Items.Select
                    (
                        item => new TransactionItemCommand
                        (
                            item.Name,
                            item.Quantity,
                            item.Price,
                            item.Total
                        )
                    )
                ]
            );

            var result = await mediator.Send(command, ct);

            return result.Match
            (
                onSuccess: () => Ok(result.Value),
                onFailure: error => this.MapActionResult(error)
            );
        }

        [HttpPost("transfer")]
        public async Task<IActionResult> CreateTransfer([FromBody] CreateTransactionTransferRequest request, CancellationToken ct = default)
        {
            Result<ExtractData> extractResult = this.CredentialsAccessData(User);

            if (extractResult.IsFailure)
                return extractResult.Value.ActionResult;

            var command = new CreateTransactionTransferCommand
            (
                extractResult.Value.UserId,
                Guid.Parse(request.FromAccountId),
                Guid.Parse(request.ToAccountId),
                request.Amount,
                request.CreateAt,
                request.Comment
            );

            var result = await mediator.Send(command, ct);

            return result.Match
            (
                onSuccess: () => Ok(result.Value),
                onFailure: error => this.MapActionResult(error)
            );
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken ct = default)
        {
            Result<ExtractData> extractResult = this.CredentialsAccessData(User);

            if (extractResult.IsFailure)
                return extractResult.Value.ActionResult;

            var query = new GetAllTransactionQuery(extractResult.Value.UserId);

            var result = await mediator.Send(query, ct);

            return result.Match
            (
                onSuccess: () => Ok(result.Value),
                onFailure: error => this.MapActionResult(error)
            );
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken ct = default)
        {
            Result<ExtractData> extractResult = this.CredentialsAccessData(User);

            if (extractResult.IsFailure)
                return extractResult.Value.ActionResult;

            var query = new GetByIdTransactionQuery(extractResult.Value.UserId, id);

            var result = await mediator.Send(query, ct);

            return result.Match
            (
                onSuccess: () => Ok(result.Value),
                onFailure: error => this.MapActionResult(error)
            );
        }

        [HttpGet("items/{id}")]
        public async Task<IActionResult> GetAllItems([FromRoute] Guid id, CancellationToken ct = default)
        {
            var query = new GetAllTransactionItemsByIdQuery(id);

            var result = await mediator.Send(query, ct);

            return result.Match
            (
                onSuccess: () => Ok(result.Value),
                onFailure: error => this.MapActionResult(error)
            );
        }
    }
}