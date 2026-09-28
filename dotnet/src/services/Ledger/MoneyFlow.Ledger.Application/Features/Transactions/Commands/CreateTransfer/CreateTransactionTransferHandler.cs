using MediatR;
using Terminex.Common.Results;
using Shared.Kernel.ValueObjects;
using MoneyFlow.Ledger.Domain.Models;
using MoneyFlow.Ledger.Domain.Abstractions.Services;
using MoneyFlow.Ledger.Domain.ValueObjects.Accounts;
using Shared.Ledger.Contracts.Transactions.Response;
using MoneyFlow.Ledger.Domain.ValueObjects.Transactions;
using MoneyFlow.Ledger.Application.Abstractions.UnitOfWork;
using MoneyFlow.Ledger.Application.Abstractions.Repositories.Accounts;
using MoneyFlow.Ledger.Application.Abstractions.Repositories.Transactions;

namespace MoneyFlow.Ledger.Application.Features.Transactions.Commands.CreateTransfer
{
    public sealed class CreateTransactionTransferHandler
    (
        ITransactionRepository transactionRepository,
        IAccountRepository accountRepository,
        ITransferAccountService transferAccountService,
        IUnitOfWork unitOfWork
    ) : IRequestHandler<CreateTransactionTransferCommand, Result<CreatedTransactionResponse>>
    {
        public async Task<Result<CreatedTransactionResponse>> Handle(CreateTransactionTransferCommand request, CancellationToken cancellationToken)
        {
            var maybeAccountFrom = await accountRepository.GetByAsync(account => account.Id == request.FromAccountId);
            var maybeAccountTo = await accountRepository.GetByAsync(account => account.Id == request.ToAccountId);

            if (maybeAccountFrom.IsNone || maybeAccountTo.IsNone)
                return Error.NotFound("Один из счетов не найден!");

            transferAccountService.Transfer(maybeAccountFrom.Value, maybeAccountTo.Value, request.Amount);

            var transaction = TransactionTransfer.Create
            (
                UserId.Create(request.UserId),
                AccountId.Create(request.FromAccountId),
                AccountId.Create(request.ToAccountId),
                Amount.Create(request.Amount),
                request.CreateAt,
                string.IsNullOrWhiteSpace(request.Comment) ? null : Comment.Create(request.Comment)
            );

            await transactionRepository.AddAsync(transaction, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return new CreatedTransactionResponse(transaction.Id);
        }
    }
}