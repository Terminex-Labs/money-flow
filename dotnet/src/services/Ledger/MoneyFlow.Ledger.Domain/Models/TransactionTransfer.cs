using Shared.Kernel.ValueObjects;
using MoneyFlow.Ledger.Domain.Enums;
using MoneyFlow.Ledger.Domain.ValueObjects.Accounts;
using MoneyFlow.Ledger.Domain.ValueObjects.Transactions;

namespace MoneyFlow.Ledger.Domain.Models
{
    public sealed class TransactionTransfer : Transaction
    {
        public AccountId? FromAccountId { get; private set; }
        public AccountId? ToAccountId { get; private set; }

        private TransactionTransfer() { }
        private TransactionTransfer(UserId userId, AccountId fromAccountId, AccountId toAccountId, Amount amount, DateOnly createAt, Comment? comment) 
            : base(userId, TypeTransactionId.Create(TypeTransactionEnum.Transfer.Value), amount, createAt, comment)
        {
            FromAccountId = fromAccountId;
            ToAccountId = toAccountId;
        }

        public static TransactionTransfer Create(UserId userId, AccountId fromAccountId, AccountId toAccountId, Amount amount, DateOnly createAt, Comment? comment)
            => new (userId, fromAccountId, toAccountId, amount, createAt, comment);
    }
}