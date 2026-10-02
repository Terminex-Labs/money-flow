import { HttpClient } from "@angular/common/http";
import { inject, Injectable } from "@angular/core";
import { TransactionItemDto, TransactionResponse } from "../models/transaction.model";
import { firstValueFrom } from "rxjs";

@Injectable({providedIn: 'root'})

export class TransactionService {
    private readonly httpClient = inject(HttpClient);
    private readonly url = 'api/v1/transaction';

    async getAll() : Promise<TransactionResponse[]> {
        return await firstValueFrom(this.httpClient.get<TransactionResponse[]>(this.url));
    }

    async getAllItems(id: string) : Promise<TransactionItemDto[]> {
        return await firstValueFrom(this.httpClient.get<TransactionItemDto[]>(`${this.url}/items/${id}`));
    }
}