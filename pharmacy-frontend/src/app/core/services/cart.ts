import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class CartService {
  private cartKey = 'cart_items';
  private cartItemsSubject = new BehaviorSubject<any[]>(this.getStoredItems());
  public cartItems$ = this.cartItemsSubject.asObservable();

  constructor() {}

  private getStoredItems(): any[] {
    try {
      const items = localStorage.getItem(this.cartKey);
      return items ? JSON.parse(items) : [];
    } catch (error) {
      return [];
    }
  }

  private updateCartSubject() {
    this.cartItemsSubject.next(this.getStoredItems());
  }

  getCartItems(): any[] {
    return this.getStoredItems();
  }

  addToCart(item: any) {
    try {
      const items = this.getCartItems();
      const existing = items.find((i: any) => i.id === item.id);

      if (existing) {
        existing.quantity += item.quantity || 1;
      } else {
        items.push({ ...item, quantity: item.quantity || 1 });
      }

      localStorage.setItem(this.cartKey, JSON.stringify(items));
      this.updateCartSubject();
    } catch (error) {
      console.error('Failed to add item to cart:', error);
    }
  }

  removeFromCart(medicineId: number) {
    try {
      const items = this.getCartItems().filter(i => i.id !== medicineId);
      localStorage.setItem(this.cartKey, JSON.stringify(items));
      this.updateCartSubject();
    } catch (error) {
      console.error('Failed to remove item from cart:', error);
    }
  }

  clearCart() {
    try {
      localStorage.removeItem(this.cartKey);
      this.updateCartSubject();
    } catch (error) {
      console.error('Failed to clear cart:', error);
    }
  }

  getCartTotal(): number {
    return this.getCartItems().reduce((total, item) => total + (item.price * item.quantity), 0);
  }

  getCartItemCount(): number {
    return this.getCartItems().reduce((count, item) => count + item.quantity, 0);
  }

  updateItemQuantity(itemId: number, quantity: number) {
    try {
      const items = this.getCartItems();
      const item = items.find(i => i.id === itemId);
      if (item) {
        item.quantity = quantity;
        localStorage.setItem(this.cartKey, JSON.stringify(items));
        this.updateCartSubject();
      }
    } catch (error) {
      console.error('Failed to update item quantity:', error);
    }
  }
}
