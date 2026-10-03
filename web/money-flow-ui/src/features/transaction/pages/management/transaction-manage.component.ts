import { Component, HostListener, inject, signal } from "@angular/core";
import { TransactionResponse, AccountDto, TransactionItemDto } from "../../models/transaction.model";
import { TransactionService } from "../../services/transaction.service";
import { Router } from "@angular/router";
import { TransactionIdStateService } from "../../services/transaction-id-state.service";

@Component({
    selector: 'app-transaction-manage',
    templateUrl: 'transaction-manage.component.html',
    styleUrls: ['transaction-manage.component.scss'],
    standalone: true
})
export class TransactionManageComponent {
    private readonly transactionService = inject(TransactionService);
    private readonly transactionIdStateService = inject(TransactionIdStateService);
    private readonly router = inject(Router);
    
    transactions = signal<TransactionResponse[]>([]);
    selectedTransaction = signal<TransactionResponse | null>(null);
    
    // Храним загруженные items для каждой транзакции
    transactionItems = signal<Map<string, TransactionItemDto[]>>(new Map<string, TransactionItemDto[]>());
    // ID раскрытой транзакции
    expandedTransactionId = signal<string | null>(null);
    // ID транзакции, которая сейчас загружается (для спиннера)
    loadingTransactionId = signal<string | null>(null);

    constructor() {
        this.initialization();
    }

    async initialization() {
        this.transactions.set(await this.transactionService.getAll());
    }

    // Переключение раскрытия/скрытия товаров
    async toggleItems(transaction: TransactionResponse) {
        const id = transaction.id;
        
        // Если уже раскрыта - закрываем
        if (this.expandedTransactionId() === id) {
            this.expandedTransactionId.set(null);
            return;
        }

        // Если еще не загружены - запрашиваем с сервера
        if (!this.transactionItems().has(id)) {
            this.loadingTransactionId.set(id);
            try {
                const items = await this.transactionService.getAllItems(id);
                const newMap = new Map(this.transactionItems());
                newMap.set(id, items);
                this.transactionItems.set(newMap);
            } catch (error) {
                console.error('Error loading items:', error);
            } finally {
                this.loadingTransactionId.set(null);
            }
        }

        // Раскрываем
        this.expandedTransactionId.set(id);
    }

    // Безопасное получение items из Map для шаблона
    getItemsForTransaction(transactionId: string): TransactionItemDto[] {
        return this.transactionItems().get(transactionId) || [];
    }

    getAmount(transaction: TransactionResponse): number {
        switch (transaction.transactionType) {
            case 'expense':
                return -(transaction.expense?.amount ?? 0);
            case 'income':
                return transaction.income?.amount ?? 0;
            case 'transfer':
                return -(transaction.transfer?.amount ?? 0);
            default:
                return 0;
        }
    }

    getCurrencySymbol(transaction: TransactionResponse): string {
        let account: AccountDto | null = null;
        
        switch (transaction.transactionType) {
            case 'expense':
                account = transaction.expense?.account ?? null;
                break;
            case 'income':
                account = transaction.income?.account ?? null;
                break;
            case 'transfer':
                account = transaction.transfer?.fromAccount ?? null;
                break;
        }
        
        return account?.currency?.unicode ?? '₽';
    }

    formatAmount(amount: number): string {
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
        this.transactionIdStateService.clear();
        this.router.navigate(['/transaction/form/expense']);
    }

    onEditBtn() {
        const transaction = this.selectedTransaction();

        if (!transaction) 
            return;
        
        console.log('Edit transaction:', transaction);
    }

    onDeleteBtn(transaction: TransactionResponse) {
        console.log('Delete transaction:', transaction);
    }

    onRowClick(transaction: TransactionResponse) {
        this.selectedTransaction.set(transaction);
    }

    @HostListener('document:click', ['$event'])
    onResetSelectedClick(event: MouseEvent) {
        const target = event.target as HTMLElement;
        if (target.closest('.datagrid__row'))
            return;

        this.selectedTransaction.set(null);
    }
}