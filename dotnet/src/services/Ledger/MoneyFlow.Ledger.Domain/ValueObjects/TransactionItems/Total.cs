using Shared.Kernel.Errors;
using Terminex.Common.Guard;
using Terminex.Common.Results;
using Shared.Kernel.Exceptions;

namespace MoneyFlow.Ledger.Domain.ValueObjects.TransactionItems
{
    public readonly record struct Total
    {
        public decimal Value { get; }

        private Total(decimal value) => Value = value;

        public static Total Create(decimal value)
        {
            Guard.Against.That(value <= decimal.Zero, () => new DomainException(Error.New(AppErrors.PriceZero, "Цена товара не может быть меньше нуля!")) );

            return new (value);
        }

        public override string ToString() => Value.ToString();
        public static implicit operator decimal(Total value) => value.Value;
    }
}