import { computed, Directive, inject, OnInit, signal, Signal } from "@angular/core";
import { Router } from "@angular/router";
import { AccountService } from "../../../../account/services/account.service";
import { AccountResponse } from "../../../../account/models/account.model";
import { ComboBoxOption } from "../../../../../shared/ui/combobox/combobox.component";
import { CreatedTransactionResponse, TransactionType } from "../../../models/transaction.model";
import { TransactionIdStateService } from "../../../services/transaction-id-state.service";
import { TransactionService } from "../../../services/transaction.service";

export interface AccountComboBoxOption extends ComboBoxOption<string> {
    balance: number;
}

export const TYPE_LABEL: Record<TransactionType, string> = {
    Expense: 'расход',
    Income: 'приход',
    Transfer: 'перевод',
};

@Directive()
export abstract class TransactionFormBase<TRequest> implements OnInit {
    protected readonly transactionService = inject(TransactionService);
    private readonly transactionIdStateService = inject(TransactionIdStateService);
    private readonly accountService = inject(AccountService);
    private readonly router = inject(Router);

    // Определяют наследники
    protected abstract readonly type: TransactionType;
    abstract get canSubmit(): Signal<boolean>;
    protected abstract submitRequest(): Promise<CreatedTransactionResponse>;

    readonly isLoading = signal(false);
    readonly errorMessage = signal<string | null>(null);
    readonly accounts = signal<AccountComboBoxOption[]>([]);

    // Общие поля всех форм
    readonly createAt = signal(this.getTodayIso());
    readonly comment = signal('');
    readonly amount = signal('');

    protected readonly numericAmount = computed(() => this.round2(parseFloat(this.amount()) || 0));

    async ngOnInit() {
        await this.initializationAsync();
    }

    async initializationAsync() {
        try {
            const accountRaw = await this.accountService.getAllAccount();
            this.accounts.set(accountRaw.map((account: AccountResponse) => ({
                value: account.id,
                label: `${account.name} - ${account.currency?.unicode || ''}`,
                balance: account.balance,
            })));
        } catch (error) {
            console.error('Ошибка при загрузке счетов', error);
            this.errorMessage.set('Не удалось загрузить счета.');
        }
    }

    // === Общие обработчики ===

    onDateInput(value: string) {
        this.createAt.set(value);
    }

    onCommentInput(value: string) {
        this.comment.set(value);
    }

    onAmountInput(input: HTMLInputElement) {
        let sanitized = input.value.replace(',', '.').replace(/[^0-9.]/g, '');
        const [whole, ...fractions] = sanitized.split('.');
        sanitized = fractions.length > 0 ? `${whole}.${fractions.join('').slice(0, 2)}` : whole;
        input.value = sanitized;
        this.amount.set(sanitized);
    }

    // === Общий сценарий отправки ===

    async onSubmit(): Promise<void> {
        if (!this.canSubmit()) return;

        if (this.transactionIdStateService.canEdit()) {
            // TODO: эндпоинты обновления PUT .../expense|income|transfer/{id}
            this.errorMessage.set('Обновление транзакции пока не реализовано.');
            return;
        }

        this.isLoading.set(true);
        this.errorMessage.set(null);

        try {
            await this.submitRequest();
            this.transactionIdStateService.clear();
            await this.router.navigate(['/transaction']);
        } catch (error) {
            console.error(`Ошибка при создании операции «${TYPE_LABEL[this.type]}»`, error);
            this.errorMessage.set(`Не удалось сохранить ${TYPE_LABEL[this.type]}. Попробуйте ещё раз.`);
        } finally {
            this.isLoading.set(false);
        }
    }

    getButtonText(): string {
        if (this.isLoading()) return this.transactionIdStateService.canEdit() ? 'Обновление...' : 'Создание...';
        return this.transactionIdStateService.canEdit() ? 'Обновить' : 'Создать';
    }

    onCancellation() {
        this.transactionIdStateService.clear();
        this.router.navigate(['/transaction']);
    }

    protected round2(value: number): number {
        return Math.round((value + Number.EPSILON) * 100) / 100;
    }

    private getTodayIso(): string {
        const t = new Date();
        const d = String(t.getDate()).padStart(2, '0');
        const m = String(t.getMonth() + 1).padStart(2, '0');
        return `${t.getFullYear()}-${m}-${d}`;
    }
}