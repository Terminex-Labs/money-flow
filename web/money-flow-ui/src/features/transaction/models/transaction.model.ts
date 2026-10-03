export interface TransactionView {
    id: string;
    transactionTypeId: string;
    accountId: string;
    createAt: string;
    comment: string | null;
    hasItems: boolean;
    items: TransactionItemDto[];
}

export interface TransactionResponse {
    id: string;
    transactionType: TransactionType;
    typeInfo: TransactionTypeDto | null;
    createAt: string; // DateOnly в формате ISO (YYYY-MM-DD)
    comment: string | null;
    items: TransactionItemDto[];
    expense: ExpenseDataDto | null;
    income: IncomeDataDto | null;
    transfer: TransferDataDto | null;
    hasItems: boolean
}

// Union type для типобезопасности (вместо обычной string)
export type TransactionType = 'expense' | 'income' | 'transfer';

export interface ExpenseDataDto {
    id: string;
    account: AccountDto | null;
    amount: number;
}

export interface IncomeDataDto {
    id: string;
    account: AccountDto | null;
    amount: number;
}

export interface TransferDataDto {
    id: string;
    fromAccount: AccountDto | null;
    toAccount: AccountDto | null;
    amount: number;
}

export interface TransactionTypeDto {
    id: string;
    name: string;
}

export interface TransactionItemDto {
    id: string;
    transactionId: string,
    name: string;
    price: number;
    quantity: number;
}

// ==================== СПРАВОЧНИКИ (Account & References) ====================

export interface AccountDto {
    id: string;
    name: string;
    type: AccountTypeDto | null;
    currency: CurrencyDto | null;
    balance: number;
    isActive: boolean;
}

export interface AccountTypeDto {
    id: string;
    name: string;
}

export interface CurrencyDto {
    id: string;
    shortName: string;
    unicode: string;
    fullName: string;
}