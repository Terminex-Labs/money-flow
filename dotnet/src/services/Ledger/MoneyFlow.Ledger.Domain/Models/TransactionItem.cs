using Shared.Kernel.Primitives;
using MoneyFlow.Ledger.Domain.ValueObjects.Transactions;
using MoneyFlow.Ledger.Domain.ValueObjects.TransactionItems;

namespace MoneyFlow.Ledger.Domain.Models
{
    public sealed class TransactionItem : Entity<TransactionItemId>
    {
        public TransactionId TransactionId { get; private set; }
        public TransactionItemName Name { get; private set; }
        public Price Price { get; private set ;}
        public Quantity Quantity { get; private set; }

        private TransactionItem() { }
        private TransactionItem(TransactionId transactionId, TransactionItemName name, Price price, Quantity quantity) : base(TransactionItemId.New)
        {
            TransactionId = transactionId;
            Name = name;
            Price = price;
            Quantity = quantity;
        }

        internal static TransactionItem Create(TransactionId transactionId, TransactionItemName name, Price price, Quantity quantity) 
            => new (transactionId, name, price, quantity);
    }
}