import { Component } from "@angular/core";
import { ComboBoxComponent } from "../../../../../shared/ui/combobox/combobox.component";
import { TransactionType } from "../../../models/transaction.model";
import { TransactionAccountFormBase } from "../base/transaction-account-form.base";

@Component({
    selector: 'app-transaction-income-form',
    templateUrl: '../base/transaction-account-form.html',
    styleUrls: ['../base/transaction-account-form.scss'],
    standalone: true,
    imports: [ComboBoxComponent]
})
export class TransactionIncomeFormComponent extends TransactionAccountFormBase {
    protected override readonly type: TransactionType = 'Income';
}