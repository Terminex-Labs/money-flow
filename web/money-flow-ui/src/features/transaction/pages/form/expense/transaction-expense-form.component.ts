import { Component, inject, signal } from "@angular/core";
import { AccountService } from "../../../../account/services/account.service";
import { ComboBoxComponent, ComboBoxOption } from "../../../../../shared/ui/combobox/combobox.component";
import { TransactionType, TransactionView } from "../../../models/transaction.model";
import { TransactionIdStateService } from "../../../services/transaction-id-state.service";
import { Router } from "@angular/router";

@Component({
    selector: 'app-transaction-expense-form',
    templateUrl: 'transaction-expense-form.component.html',
    styleUrls: ['transaction-expense-form.component.scss'],
    standalone: true,
    imports: [ComboBoxComponent]
})

export class TransactionExpenseFormComponent {
    private readonly transactionIdStateService = inject(TransactionIdStateService);
    private readonly accountService = inject(AccountService);
    private readonly router = inject(Router);

    isLoading = signal(false);
    accounts = signal<ComboBoxOption<string>[]>([]);
    activeType = signal<TransactionType>('expense');
    
    data = signal<TransactionView>({    
        id: '',
        transactionTypeId: '',
        accountId: '',
        createAt: '',
        comment: '',
        hasItems: true,
        items: [],
    });
    
    async ngOnInit() {
        await this.initializationAsync();
    }

    async initializationAsync() {
        const accountRaw = await this.accountService.getAllAccount();

        this.accounts.set(accountRaw.map(account => ({
            value: account.id,
            label: `${account.name} - ${account.currency.unicode} • ${account.balance}`
        })));
    }

    onCancellation() {
        this.transactionIdStateService.clear();
        this.router.navigate(['/transaction']);
    } 

    onTypeChange(type: TransactionType) {
        this.activeType.set(type);

        // Навигация по роутам при смене типа
        this.router.navigate([`/transaction/form/${type}`]);
    }

    getButtonText() : string {
        if (this.isLoading())
            return this.transactionIdStateService.canEdit() ? 'Обновление...' : 'Создание...';
        return this.transactionIdStateService.canEdit() ? 'Обновить' : 'Создать';
    }

    getTitle() : string {
        return this.transactionIdStateService.canEdit() ? 'Обновление транзакции' : 'Создание транзакции';
    }
}