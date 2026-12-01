using MoneyFlow.Ledger.Domain.Models;
using MoneyFlow.Ledger.Domain.ValueObjects.Transactions;

namespace MoneyFlow.Ledger.Domain.Abstractions.Services
{
    public interface ITransferAccountService
    {
        void Transfer(Account from, Account to, Amount amount);
    }
}