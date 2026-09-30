import { Component, inject, signal } from "@angular/core";
import { TransactionResponse, AccountDto } from "../../models/transaction.model";
import { TransactionService } from "../../services/transaction.service";
import { CommonModule } from "@angular/common";

@Component({
    selector: 'app-transaction-manage',
    templateUrl: 'transaction-manage.component.html',
    styleUrls: ['transaction-manage.component.scss'],
    standalone: true,
    imports: [CommonModule]
})

export class TransactionManageComponent {
    private readonly transactionService = inject(TransactionService);
    
    transactions = signal<TransactionResponse[]>([]);
    selectedTransaction = signal<TransactionResponse | null>(null);

    constructor() {
        this.initialization();
    }

    async initialization() {
        this.transactions.set(await this.transactionService.getAll());
    }

    getAmount(transaction: TransactionResponse): number {
        // Возвращаем сумму с правильным знаком
        switch (transaction.transactionType) {
            case 'Expense':
                // Расход - отрицательное число
                return -(transaction.expense?.amount ?? 0);
            case 'Income':
                // Доход - положительное число
                return transaction.income?.amount ?? 0;
            case 'Transfer':
                // Перевод - отрицательное (списание со счета)
                return -(transaction.transfer?.amount ?? 0);
            default:
                return 0;
        }
    }

    getCurrencySymbol(transaction: TransactionResponse): string {
        let account: AccountDto | null = null;
        
        switch (transaction.transactionType) {
            case 'Expense':
                account = transaction.expense?.account ?? null;
                break;
            case 'Income':
                account = transaction.income?.account ?? null;
                break;
            case 'Transfer':
                // Для перевода берем валюту счета откуда
                account = transaction.transfer?.fromAccount ?? null;
                break;
        }
        
        return account?.currency?.unicode ?? '₽';
    }

    formatAmount(amount: number): string {
        // Форматируем число с разделителями тысяч
        return Math.abs(amount).toLocaleString('ru-RU', {
            minimumFractionDigits: 2,
            maximumFractionDigits: 2
        });
    }

    getItemsLabel(count: number): string {
        if (count === 1) return 'товар';
        if (count >= 2 && count <= 4) return 'товара';
        return 'товаров';
    }

    onCreateTransaction() {
        // Логика создания
        console.log('Create transaction');
    }

    onEditBtn(transaction: TransactionResponse) {
        // Логика редактирования
        console.log('Edit transaction:', transaction);
    }

    onDeleteBtn(transaction: TransactionResponse) {
        // Логика удаления
        console.log('Delete transaction:', transaction);
    }
}