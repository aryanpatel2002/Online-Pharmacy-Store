import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { map } from "rxjs/operators";
import { environment } from '../../../environments/environment';
import { Order, OrderRequest } from '../../models/order.model';

@Injectable({ providedIn: 'root' })
export class OrderService {
  private apiUrl = `${environment.apiBase}/Order`;

  constructor(private http: HttpClient) {}

  createOrder(orderRequest: OrderRequest): Observable<{ message: string; orderId: number }> {
    return this.http.post<{ message: string; orderId: number }>(this.apiUrl, orderRequest);
  }

  getOrdersByUser(userId: number): Observable<Order[]> {
    return this.http.get<Order[]>(`${this.apiUrl}/user/${userId}`);
  }

  getOrderById(id: number): Observable<Order> {
    return this.http.get<Order>(`${this.apiUrl}/${id}`);
  }
}
