using Shared.Kernel.Primitives;
using MoneyFlow.Ledger.Domain.ValueObjects.Transactions;
using MoneyFlow.Ledger.Domain.ValueObjects.TransactionItems;

namespace MoneyFlow.Ledger.Domain.Models
{
    public sealed class TransactionItem : Entity<TransactionItemId>
    {
        public TransactionId TransactionId { get; private set; }
        public TransactionItemName Name { get; private set; }
        public Quantity Quantity { get; private set; }
        public Price Price { get; private set ;}
        public Total Total { get; private set; }

        private TransactionItem() { }
        private TransactionItem(TransactionId transactionId, TransactionItemName name, Quantity quantity, Price price, Total total) : base(TransactionItemId.New)
        {
            TransactionId = transactionId;
            Name = name;
            Quantity = quantity;
            Price = price;
            Total = total;
        }

        internal static TransactionItem Create(TransactionId transactionId, TransactionItemName name, Quantity quantity, Price price, Total total) 
            => new (transactionId, name, quantity, price, total);
    }
}