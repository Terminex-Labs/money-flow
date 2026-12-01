import { Routes } from "@angular/router";

export const TRANSACTION_ROUTES: Routes = [
    { path: 'transaction', loadComponent: () => import('./pages/management/transaction-manage.component').then(m => m.TransactionManageComponent) },
    {
        path: 'transaction/form',
        loadComponent: () => import('./layouts/transaction-layout.component').then(m => m.TransactionLayoutComponent),
        children: 
        [
            { path: '', pathMatch: 'full', redirectTo: 'expense' },
            { path: 'expense', loadComponent: () => import('./pages/form/expense/transaction-expense-form.component').then(m => m.TransactionExpenseFormComponent) },
            { path: 'income', loadComponent: () => import('./pages/form/income/transaction-income-form.component').then(m => m.TransactionIncomeFormComponent) },
            { path: 'transfer', loadComponent: () => import('./pages/form/transfer/transaction-transfer-form.component').then(m => m.TransactionTransferFormComponent) },
        ]
    }
];

// export const TRANSACTION_ROUTES: Routes = [
//     { path: 'transaction', loadComponent: () => import('./pages/management/transaction-manage.component').then(component => component.TransactionManageComponent) },
//     { path: 'transaction/form/expense', loadComponent: () => import('./pages/form/expense/transaction-expense-form.component').then(component => component.TransactionExpenseFormComponent) },
//     { path: 'transaction/form/income', loadComponent: () => import('./pages/form/income/transaction-income-form.component').then(component => component.TransactionIncomeFormComponent) },
//     { path: 'transaction/form/transfer', loadComponent: () => import('./pages/form/transfer/transaction-transfer-form.component').then(component => component.TransactionTransferFormComponent) }
// ];