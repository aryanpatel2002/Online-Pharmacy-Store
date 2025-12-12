import { Component, OnInit } from '@angular/core';
import { CommonModule, DecimalPipe } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { CartService } from '../../core/services/cart';
import { OrderService } from '../../core/services/order';

@Component({
  selector: 'app-cart',
  standalone: true,
  imports: [CommonModule, DecimalPipe, RouterModule],
  templateUrl: './cart.html',
  styleUrls: ['./cart.css']
})
export class CartComponent implements OnInit {
  items: any[] = [];
  total = 0;
  loading = false;

  constructor(
    private cartService: CartService,
    private orderService: OrderService,
    private router: Router
  ) {}

  ngOnInit() {
    this.loadCart();
  }

  loadCart() {
    this.items = this.cartService.getCartItems();
    this.total = this.items.reduce((sum, i) => sum + (i.price * i.quantity), 0);
  }

  remove(medicineId: number) {
    try {
      this.cartService.removeFromCart(medicineId);
      this.loadCart();
    } catch (error) {
      console.error('Failed to remove item from cart');
      alert('Failed to remove item from cart.');
    }
  }

  updateQuantity(item: any, change: number) {
    const newQuantity = item.quantity + change;
    if (newQuantity > 0) {
      this.cartService.updateItemQuantity(item.id, newQuantity);
      this.loadCart();
    }
  }

  getTotalItems(): number {
    return this.items.reduce((count, item) => count + item.quantity, 0);
  }

  trackByItemId(index: number, item: any): number {
    return item.id;
  }

  browseMedicines() {
    this.router.navigate(['/home']);
  }

  checkout() {
    try {
      if (this.items.length === 0) {
        return;
      }
      
      this.loading = true;
      const userStr = localStorage.getItem('currentUser');
      if (!userStr) {
        this.router.navigate(['/login']);
        return;
      }
      
      const user = JSON.parse(userStr);
      if (!user.id) {
        this.router.navigate(['/login']);
        return;
      }

      const orderRequest = {
        userId: user.id,
        prescriptionId: undefined,
        items: this.items.map(i => ({
          medicineId: i.id, 
          quantity: i.quantity,
          price: i.price
        }))
      };

      console.log('Creating order:', orderRequest);
      this.orderService.createOrder(orderRequest).subscribe({
        next: res => {
          console.log('Order created successfully:', res);
          
          const order = {
            id: res.orderId,
            userId: user.id,
            items: this.items,
            total: this.total,
            status: 'Order Placed',
            createdAt: new Date().toISOString()
          };
          
          const existingOrders = JSON.parse(localStorage.getItem(`orders_${user.id}`) || '[]');
          existingOrders.push(order);
          localStorage.setItem(`orders_${user.id}`, JSON.stringify(existingOrders));
          
          this.loading = false;
          this.cartService.clearCart();
          alert('Order placed successfully!');
          this.router.navigate(['/profile']);
        },
        error: err => {
          this.loading = false;
          console.error('Order error:', err);
          alert('Failed to place order. Please try again.');
        }
      });
    } catch (error) {
      this.loading = false;
      console.error('Checkout error:', error);
    }
  }
}
