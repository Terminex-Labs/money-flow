import { Component, computed, inject } from "@angular/core";
import { NavigationEnd, Router, RouterOutlet } from "@angular/router";
import { toSignal } from "@angular/core/rxjs-interop";
import { filter, map, startWith } from "rxjs";
import { TransactionIdStateService } from "../services/transaction-id-state.service";
import { TransactionType } from "../models/transaction.model";

const ROUTE_TO_TYPE: Record<string, TransactionType> = {
    income: 'Income',
    expense: 'Expense',
    transfer: 'Transfer',
};

@Component({
    selector: 'app-transaction-layout',
    templateUrl: 'transaction-layout.component.html',
    styleUrls: ['transaction-layout.component.scss'],
    standalone: true,
    imports: [RouterOutlet]
})

export class TransactionLayoutComponent {
    private readonly router = inject(Router);
    private readonly transactionIdStateService = inject(TransactionIdStateService);

    private readonly url = toSignal(
        this.router.events.pipe(
            filter(e => e instanceof NavigationEnd),
            map(e => (e as NavigationEnd).urlAfterRedirects),
            startWith(this.router.url)
        ),
        { initialValue: this.router.url }
    );

    activeType = computed<TransactionType>(() => {
        const last = this.url().split('?')[0].split('/').pop() ?? '';
        return ROUTE_TO_TYPE[last.toLowerCase()] ?? 'Expense';
    });

    onTypeChange(type: TransactionType) {
        this.router.navigate(['/transaction/form', type.toLowerCase()]); // <-- lowercase!
    }

    getTitle(): string {
        return this.transactionIdStateService.canEdit()
            ? 'Обновление транзакции'
            : 'Создание транзакции';
    }
}