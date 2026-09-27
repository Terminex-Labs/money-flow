using MediatR;
using Terminex.Common.Results;
using Shared.Kernel.ValueObjects;
using MoneyFlow.Ledger.Domain.Models;
using MoneyFlow.Ledger.Domain.ValueObjects.Accounts;
using Shared.Ledger.Contracts.Transactions.Response;
using MoneyFlow.Ledger.Domain.ValueObjects.Transactions;
using MoneyFlow.Ledger.Application.Abstractions.UnitOfWork;
using MoneyFlow.Ledger.Domain.ValueObjects.TransactionItems;
using MoneyFlow.Ledger.Application.Abstractions.Repositories.Accounts;
using MoneyFlow.Ledger.Application.Abstractions.Repositories.Transactions;

namespace MoneyFlow.Ledger.Application.Features.Transactions.Commands.CreateExpense
{
    public sealed class CreateExpenseTransactionHandler
    (
        ITransactionRepository transactionRepository,
        IAccountRepository accountRepository,
        IUnitOfWork unitOfWork
    ) : IRequestHandler<CreateExpenseTransactionCommand, Result<CreatedTransactionResponse>>
    {
        public async Task<Result<CreatedTransactionResponse>> Handle(CreateExpenseTransactionCommand request, CancellationToken cancellationToken)
        {
            var maybeAccount = await accountRepository.GetByAsync(account => account.Id == request.AccountId);

            if (maybeAccount.IsNone)
                return Error.NotFound("Счет не найден!");

            maybeAccount.Value.ReduceBalance(Amount.Create(request.Amount));

            var transaction = Transaction.Create
            (
                TypeTransactionId.Create(request.TypeTransactionId),
                AccountId.Create(request.AccountId),
                Amount.Create(request.Amount),
                request.CreateAt
            );

            foreach (var item in request.Items)
                transaction.AddTransaction(TransactionItemName.Create(item.Name), Price.Create(item.Price), Quantity.Create(item.Quantity));

            await transactionRepository.AddAsync(transaction, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return new CreatedTransactionResponse(transaction.Id);
        }
    }
}