using MediatR;
using Terminex.Common.Results;
using Shared.Kernel.ValueObjects;
using MoneyFlow.Ledger.Domain.Enums;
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
    public sealed class CreateTransferTransactionHandler
    (
        ITransactionRepository transactionRepository,
        IAccountRepository accountRepository,
        ITransferAccountService transferAccountService,
        IUnitOfWork unitOfWork
    ) : IRequestHandler<CreateTransferTransactionCommand, Result<CreatedTransferTransactionResponse>>
    {
        public async Task<Result<CreatedTransferTransactionResponse>> Handle(CreateTransferTransactionCommand request, CancellationToken cancellationToken)
        {
            var maybeAccountFrom = await accountRepository.GetByAsync(account => account.Id == request.FromAccountId);
            var maybeAccountTo = await accountRepository.GetByAsync(account => account.Id == request.ToAccountId);

            if (maybeAccountFrom.IsNone && maybeAccountTo.IsNone)
                return Error.NotFound("Один из счетов не найден!");

            transferAccountService.Transfer(maybeAccountFrom.Value, maybeAccountTo.Value, request.Amount);

            var transactionExpense = Transaction.Create
            (
                TypeTransactionId.Create(TypeTransactionEnum.Expense.Value),
                AccountId.Create(request.FromAccountId),
                Amount.Create(request.Amount),
                request.CreateAt
            );

            var transactionIncome = Transaction.Create
            (
                TypeTransactionId.Create(TypeTransactionEnum.Income.Value),
                AccountId.Create(request.ToAccountId),
                Amount.Create(request.Amount),
                request.CreateAt
            );

            await transactionRepository.AddRangeAsync(cancellationToken, transactionExpense, transactionIncome);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return new CreatedTransferTransactionResponse(transactionExpense.Id, transactionIncome.Id);
        }
    }
}