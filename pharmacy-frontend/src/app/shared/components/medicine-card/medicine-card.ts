import { Component, Input, Output, EventEmitter, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Medicine } from '../../../models/medicine.model';
import { CartService } from '../../../core/services/cart';

@Component({
  standalone: true,
  selector: 'app-medicine-card',
  imports: [CommonModule],
  templateUrl: './medicine-card.html',
  styleUrls: ['./medicine-card.css']
})
export class MedicineCardComponent implements OnInit {
  @Input() medicine!: Medicine;
  @Output() add = new EventEmitter<Medicine>();
  quantity = 0;

  constructor(private cartService: CartService) {}

  ngOnInit() {
    const cartItems = this.cartService.getCartItems();
    const existingItem = cartItems.find(item => item.id === this.medicine.id);
    this.quantity = existingItem ? existingItem.quantity : 0;
  }

  addToCart() {
    if (this.medicine.stock !== 0) {
      this.quantity++;
      this.add.emit(this.medicine);
    }
  }

  decreaseQuantity() {
    if (this.quantity > 0) {
      this.quantity--;
      this.cartService.updateItemQuantity(this.medicine.id, this.quantity);
      if (this.quantity === 0) {
        this.cartService.removeFromCart(this.medicine.id);
      }
    }
  }

  increaseQuantity() {
    if (this.medicine.stock !== 0) {
      this.quantity++;
      this.add.emit(this.medicine);
    }
  }
}
