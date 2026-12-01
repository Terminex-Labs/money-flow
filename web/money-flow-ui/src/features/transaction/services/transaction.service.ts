import { HttpClient } from "@angular/common/http";
import { inject, Injectable } from "@angular/core";
import { 
    CreatedTransactionResponse, 
    CreateTransactionExpenseRequest, 
    CreateTransactionIncomeRequest, 
    CreateTransactionTransferRequest, 
    TransactionItemDto, 
    TransactionResponse 
} from "../models/transaction.model";
import { firstValueFrom } from "rxjs";

@Injectable({providedIn: 'root'})

export class TransactionService {
    private readonly httpClient = inject(HttpClient);
    private readonly url = 'api/v1/transaction';

    async createExpense(request: CreateTransactionExpenseRequest): Promise<CreatedTransactionResponse> {
        return await firstValueFrom(
            this.httpClient.post<CreatedTransactionResponse>(`${this.url}/expense`, request)
        );
    }

    async createIncome(request: CreateTransactionIncomeRequest): Promise<CreatedTransactionResponse> {
        return await firstValueFrom(
            this.httpClient.post<CreatedTransactionResponse>(`${this.url}/income`, request)
        );
    }

    async createTransfer(request: CreateTransactionTransferRequest): Promise<CreatedTransactionResponse> {
        return await firstValueFrom(
            this.httpClient.post<CreatedTransactionResponse>(`${this.url}/transfer`, request)
        );
    }

    // async createExpense(request: CreateTransactionExpenseRequest) : Promise<void> {
    //     await firstValueFrom(this.httpClient.post(`${this.url}/expense`, request));
    // }
        
    // async createIncome(request: CreateTransactionIncomeRequest): Promise<void> {
    //     await firstValueFrom(this.httpClient.post<CreatedTransactionResponse>(`${this.url}/income`, request));
    // }

    async getAll() : Promise<TransactionResponse[]> {
        return await firstValueFrom(this.httpClient.get<TransactionResponse[]>(this.url));
    }

    async getAllItems(id: string) : Promise<TransactionItemDto[]> {
        return await firstValueFrom(this.httpClient.get<TransactionItemDto[]>(`${this.url}/items/${id}`));
    }
}