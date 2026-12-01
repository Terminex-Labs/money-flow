namespace MoneyFlow.Ledger.Domain.ValueObjects.Transactions
{
    public readonly record struct Amount
    {
        public decimal Value { get; }

        private Amount(decimal value) => Value = value;

        public static Amount Create(decimal value) => new (value);

        public override string ToString() => Value.ToString();
        public static implicit operator decimal(Amount value) => value.Value;
        public static implicit operator Amount(decimal value) => Create(value);
    }
}