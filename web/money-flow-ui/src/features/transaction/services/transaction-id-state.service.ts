import { Injectable } from "@angular/core";

@Injectable({providedIn: 'root'})

export class TransactionIdStateService {
    private transactionId: string | null = null;
    private isEditForm: boolean = false;

    set(transactionId: string) {
        this.transactionId = transactionId;

        if (!transactionId)
            this.isEditForm = false;
        else
            this.isEditForm = true;
    }

    get() : string | null {
        return this.transactionId;
    }

    canEdit() : boolean {
        return this.isEditForm;
    }

    clear() {
        this.transactionId = null;
        this.isEditForm = false;
    }
}