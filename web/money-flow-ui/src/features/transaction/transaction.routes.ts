import { Routes } from "@angular/router";

export const TRANSACTION_ROUTES: Routes = [
    { path: 'transaction', loadComponent: () => import('./pages/management/transaction-manage.component').then(component => component.TransactionManageComponent) },
    { path: 'transaction/form/expense', loadComponent: () => import('./pages/form/expense/transaction-expense-form.component').then(component => component.TransactionExpenseFormComponent) },
    { path: 'transaction/form/income', loadComponent: () => import('./pages/form/income/transaction-income-form.component').then(component => component.TransactionIncomeFormComponent) },
    { path: 'transaction/form/transfer', loadComponent: () => import('./pages/form/transfer/transaction-transfer-form.component').then(component => component.TransactionTransferFormComponent) }
];