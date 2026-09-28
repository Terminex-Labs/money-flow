using Shared.Kernel.ValueObjects;
using MoneyFlow.Ledger.Domain.Enums;
using MoneyFlow.Ledger.Domain.ValueObjects.Accounts;
using MoneyFlow.Ledger.Domain.ValueObjects.Transactions;

namespace MoneyFlow.Ledger.Domain.Models
{
    public sealed class TransactionExpense : Transaction
    {
        public AccountId? AccountId { get; private set; } 

        private TransactionExpense() { }
        private TransactionExpense(UserId userId, AccountId accountId, Amount amount, DateOnly createAt, Comment? comment) 
            : base(userId, TypeTransactionId.Create(TypeTransactionEnum.Expense.Value), amount, createAt, comment) 
            => AccountId = accountId;

        public static TransactionExpense Create(UserId userId, AccountId accountId, Amount amount, DateOnly createAt, Comment? comment)
            => new (userId, accountId, amount, createAt, comment);
    }
}