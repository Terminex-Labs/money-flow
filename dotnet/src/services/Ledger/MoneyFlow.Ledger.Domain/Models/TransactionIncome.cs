using Shared.Kernel.ValueObjects;
using MoneyFlow.Ledger.Domain.Enums;
using MoneyFlow.Ledger.Domain.ValueObjects.Accounts;
using MoneyFlow.Ledger.Domain.ValueObjects.Transactions;

namespace MoneyFlow.Ledger.Domain.Models
{
    public sealed class TransactionIncome : Transaction
    {
        public AccountId? AccountId { get; private set; }

        private TransactionIncome() { }
        private TransactionIncome(UserId userId, AccountId accountId, Amount amount, DateOnly createAt, Comment? comment) 
            : base(userId, TypeTransactionId.Create(TypeTransactionEnum.Income.Value), amount, createAt, comment) 
            => AccountId = accountId;

        public static TransactionIncome Create(UserId userId, AccountId accountId, Amount amount, DateOnly createAt, Comment? comment)
            => new (userId, accountId, amount, createAt, comment);
    }
}