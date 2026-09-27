using Shared.Kernel.Errors;
using Terminex.Common.Guard;
using Terminex.Common.Results;
using Shared.Kernel.Exceptions;

namespace MoneyFlow.Ledger.Domain.ValueObjects.TransactionItems
{
    public readonly record struct Quantity
    {
        public int Value { get; }

        private Quantity(int value) => Value = value;

        public static Quantity Create(int value)
        {
            Guard.Against.That(value <= 0, () => new DomainException(Error.New(AppErrors.PriceZero, "Количество товара не может быть равно нулю!")) );

            return new (value);
        }

        public override string ToString() => Value.ToString();
        public static implicit operator int(Quantity value) => value.Value;
    }
}