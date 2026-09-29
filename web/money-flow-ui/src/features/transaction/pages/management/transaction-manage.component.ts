import { Component, inject, signal } from "@angular/core";
import { TransactionResponse, AccountDto } from "../../models/transaction.model";
import { TransactionService } from "../../services/transaction.service";

@Component({
    selector: 'app-transaction-manage',
    templateUrl: 'transaction-manage.component.html',
    styleUrls: ['transaction-manage.component.scss'],
    standalone: true
})

export class TransactionManageComponent {
    private readonly transactionService = inject(TransactionService);
    
    transactions = signal<TransactionResponse[] | null>([]);

    constructor() {
        this.initialization();
    }

    async initialization() {
        this.transactions.set(await this.transactionService.getAll());
    }

    getAmount(transaction: TransactionResponse): number {
        switch (transaction.transactionType) {
            case 'Expense':
                return -(transaction.expense?.amount || 0);
            case 'Income':
                return transaction.income?.amount || 0;
            case 'Transfer':
                return -(transaction.transfer?.amount || 0);
            default:
                return 0;
        }
    }

    getCurrencySymbol(transaction: TransactionResponse): string {
        let account: AccountDto | null = null;
        
        switch (transaction.transactionType) {
            case 'Expense':
                account = transaction.expense?.account || null;
                break;
            case 'Income':
                account = transaction.income?.account || null;
                break;
            case 'Transfer':
                account = transaction.transfer?.fromAccount || null;
                break;
        }
        
        return account?.currency?.unicode || '₽';
    }

    getItemsLabel(count: number): string {
        if (count === 1) return 'товар';
        if (count >= 2 && count <= 4) return 'товара';
        return 'товаров';
    }
}