namespace MoneyFlow.Ledger.Domain.Enums
{
    public sealed class TypeTransactionEnum
    {
        public Guid Value { get; init; }
        public int Code { get; init; }

        private TypeTransactionEnum(Guid value, int code)
        {
            Value = value;
            Code = code;
        }

        public static readonly TypeTransactionEnum Income = new (Guid.Parse("01a0ddf4-303a-7992-9a44-2906472461f8"), 1);
        public static readonly TypeTransactionEnum Expense = new (Guid.Parse("01a0ddf4-7563-7243-85b1-ed8818db1864"), 2);
        public static readonly TypeTransactionEnum Transfer = new (Guid.Parse("01a0ddf4-dbaf-7222-a60b-1195b7c8c336"), 3);
    }
}