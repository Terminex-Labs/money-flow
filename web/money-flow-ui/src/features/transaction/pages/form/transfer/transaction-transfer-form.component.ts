import { Component, computed, signal } from "@angular/core";
import { ComboBoxComponent } from "../../../../../shared/ui/combobox/combobox.component";
import { CreatedTransactionResponse, CreateTransactionTransferRequest, TransactionType } from "../../../models/transaction.model";
import { TransactionFormBase } from "../base/transaction-form.base";

@Component({
    selector: 'app-transaction-transfer-form',
    templateUrl: 'transaction-transfer-form.component.html',
    styleUrls: ['transaction-transfer-form.component.scss'],
    standalone: true,
    imports: [ComboBoxComponent]
})
export class TransactionTransferFormComponent extends TransactionFormBase<CreateTransactionTransferRequest> {
    protected override readonly type: TransactionType = 'Transfer';

    readonly fromAccountId = signal('');
    readonly toAccountId = signal('');

    // Куда переводим — нельзя выбрать тот же счёт, откуда переводим
    readonly toAccounts = computed(() =>
        this.accounts().filter(a => a.value !== this.fromAccountId())
    );

    readonly fromBalance = computed(() =>
        this.accounts().find(a => a.value === this.fromAccountId())?.balance ?? 0
    );

    readonly toBalance = computed(() =>
        this.accounts().find(a => a.value === this.toAccountId())?.balance ?? 0
    );

    readonly projectedFromBalance = computed(() => this.round2(this.fromBalance() - this.numericAmount()));
    readonly projectedToBalance = computed(() => this.round2(this.toBalance() + this.numericAmount()));

    override readonly canSubmit = computed(() =>
        !this.isLoading()
        && !!this.fromAccountId()
        && !!this.toAccountId()
        && this.fromAccountId() !== this.toAccountId()
        && !!this.createAt()
        && this.numericAmount() > 0
    );

    onFromAccountChange(accountId: string | null) {
        const id = accountId ?? '';
        this.fromAccountId.set(id);
        if (this.toAccountId() === id) this.toAccountId.set('');
    }

    onToAccountChange(accountId: string | null) {
        this.toAccountId.set(accountId ?? '');
    }

    protected override submitRequest(): Promise<CreatedTransactionResponse> {
        const request: CreateTransactionTransferRequest = {
            fromAccountId: this.fromAccountId(),
            toAccountId: this.toAccountId(),
            amount: this.numericAmount(),
            createAt: this.createAt(),
            comment: this.comment().trim() || null,
        };
        return this.transactionService.createTransfer(request);
    }
}