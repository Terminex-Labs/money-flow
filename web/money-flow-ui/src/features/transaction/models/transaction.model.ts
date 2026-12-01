export interface TransactionView {
    id: string;
    transactionTypeId: string;
    accountId: string;
    balance: string;
    amount: string;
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
export type TransactionType = 'Expense' | 'Income' | 'Transfer';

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
    transactionId: string;
    name: string;
    quantity: number;
    price: number;
    total: number;
}

export interface CreateTransactionAccountRequest {
    accountId: string;
    amount: number;
    createAt: string;
    comment: string | null;
    items: TransactionItemRequest[];
}

export type CreateTransactionExpenseRequest = CreateTransactionAccountRequest;
export type CreateTransactionIncomeRequest = CreateTransactionAccountRequest;

export interface CreateTransactionTransferRequest {
    fromAccountId: string;
    toAccountId: string;
    amount: number;
    createAt: string;
    comment: string | null;
}

export interface CreatedTransactionResponse {
    id: string;
}

export interface TransactionItemRequest {
    name: string, 
    quantity: number, 
    price: number, 
    total: number
};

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