import { computed, Directive, signal } from "@angular/core";
import {
    CreatedTransactionResponse,
    CreateTransactionAccountRequest,
    TransactionItemDto
} from "../../../models/transaction.model";
import { TransactionFormBase } from "./transaction-form.base";

@Directive()
export abstract class TransactionAccountFormBase extends TransactionFormBase<CreateTransactionAccountRequest> {
    readonly accountId = signal('');
    readonly items = signal<TransactionItemDto[]>([]);

    readonly hasItems = computed(() => this.items().length > 0);

    readonly itemsTotal = computed(() =>
        this.round2(this.items().reduce((sum, item) => sum + item.quantity * item.price, 0))
    );

    readonly effectiveAmount = computed(() =>
        this.hasItems() ? this.itemsTotal() : this.numericAmount()
    );

    readonly currentAccountBalance = computed(() =>
        this.accounts().find(a => a.value === this.accountId())?.balance ?? 0
    );

    readonly projectedBalance = computed(() => {
        const base = this.currentAccountBalance();
        const amount = this.effectiveAmount();
        return this.type === 'Income' ? base + amount : base - amount;
    });

    override readonly canSubmit = computed(() =>
        !this.isLoading()
        && !!this.accountId()
        && !!this.createAt()
        && this.effectiveAmount() > 0
        && this.items().every(item => item.name.trim().length > 0 && item.quantity > 0)
    );

    onAccountChange(accountId: string | null) {
        this.accountId.set(accountId ?? '');
    }

    // === Позиции ===

    addItem() {
        const newItem: TransactionItemDto = {
            id: crypto.randomUUID(),
            transactionId: '',
            name: '',
            quantity: 1,
            price: 0,
            total: 0,
        };
        this.items.update(items => [...items, newItem]);
    }

    removeItem(index: number) {
        this.items.update(items => items.filter((_, i) => i !== index));
    }

    updateItem(index: number, field: 'name' | 'quantity' | 'price', value: string) {
        this.items.update(items => items.map((item, i) => {
            if (i !== index) return item;

            const updated = { ...item };
            if (field === 'name') {
                updated.name = value;
            } else {
                const num = Math.max(0, parseFloat(value.replace(',', '.')) || 0);
                if (field === 'quantity') updated.quantity = num;
                if (field === 'price') updated.price = num;
            }
            updated.total = this.calculateItemTotal(updated);
            return updated;
        }));
    }

    calculateItemTotal(item: TransactionItemDto): number {
        return this.round2(item.quantity * item.price);
    }

    protected override submitRequest(): Promise<CreatedTransactionResponse> {
        const request: CreateTransactionAccountRequest = {
            accountId: this.accountId(),
            amount: this.effectiveAmount(),
            createAt: this.createAt(),
            comment: this.comment().trim() || null,
            items: this.items().map(item => ({
                name: item.name.trim(),
                quantity: item.quantity,
                price: item.price,
                total: this.calculateItemTotal(item),
            })),
        };

        return this.type === 'Income'
            ? this.transactionService.createIncome(request)
            : this.transactionService.createExpense(request);
    }
}