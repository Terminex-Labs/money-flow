namespace MoneyFlow.Ledger.Domain.Enums
{
    public class TypeAccountEnum
    {
        public Guid Value { get; init; }
        public int Code { get; init; }

        private TypeAccountEnum(Guid value, int code)
        {
            Value = value;
            Code = code;
        }

        public static readonly TypeAccountEnum Debit = new (Guid.Parse("01a0b48d-bcf8-7514-b421-badadee1f16a"), 1);
        public static readonly TypeAccountEnum Credit = new (Guid.Parse("01a0b48e-3738-757d-8baa-85dde4b22bdd"), 2);
        public static readonly TypeAccountEnum Savings = new (Guid.Parse("01a0b48e-768d-7ca1-99b5-732a2437b50f"), 3);
        public static readonly TypeAccountEnum Investment = new (Guid.Parse("01a0b48e-ae5d-7465-86f5-ffd9d1d857de"), 4);
        public static readonly TypeAccountEnum Cash = new (Guid.Parse("01a0b48e-e0b0-7d67-8c6a-11e82684c06a"), 5);
    }
}