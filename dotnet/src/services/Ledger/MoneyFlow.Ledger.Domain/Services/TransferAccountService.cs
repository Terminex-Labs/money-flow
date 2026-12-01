using Shared.Kernel.Errors;
using Terminex.Common.Results;
using Shared.Kernel.Exceptions;
using MoneyFlow.Ledger.Domain.Models;
using MoneyFlow.Ledger.Domain.Abstractions.Services;
using MoneyFlow.Ledger.Domain.ValueObjects.Transactions;

namespace MoneyFlow.Ledger.Domain.Services
{
    public sealed class TransferAccountService : ITransferAccountService
    {
        public void Transfer(Account from, Account to, Amount amount)
        {
            if (from.UserId != to.UserId)
                throw new DomainException(Error.New(AppErrors.IncorrectOperation, "Ошибка при переводе средств на стороне сервера!"));

            from.ReduceBalance(amount);
            to.IncreaseBalance(amount);
        }
    }
}