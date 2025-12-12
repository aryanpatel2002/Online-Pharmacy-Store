import { Component, OnInit } from '@angular/core';
import { MedicineService } from '../../core/services/medicine';
import { CartService } from '../../core/services/cart';
import { Medicine } from '../../models/medicine.model';
import { CommonModule } from '@angular/common';
import { MedicineCardComponent } from '../../shared/components/medicine-card/medicine-card';
import { Router } from '@angular/router';
@Component({
  standalone: true,
  imports: [CommonModule, MedicineCardComponent],
  selector: 'app-home',
  templateUrl: './home.html',
  styleUrls: ['./home.css']
})
export class HomeComponent implements OnInit {
  medicines: Medicine[] = [];
  loading = true;

  constructor(
    private medSvc: MedicineService,
    private cart: CartService,
    private router: Router
  ) {}

  uploadPrescription() {
    this.router.navigate(['/upload-prescription']);
  }

  ngOnInit() {
    this.loadMedicines();
  }

  loadMedicines() {
    console.log('Loading medicines...');
    this.loading = true;
    this.medSvc.getAll().subscribe({
      next: (data) => {
        console.log('Medicines loaded:', data);
        this.medicines = data;
        this.loading = false;
      },
      error: (error) => {
        this.loading = false;
        console.error('Failed to fetch medicines:', error);
        alert('Failed to load medicines. Please try again.');
      }
    });
  }

  addToCart(med: Medicine) {
    try {
      this.cart.addToCart({
        id: med.id,
        name: med.name,
        price: med.price,
        quantity: 1
      });
    } catch (error) {
      console.error('Failed to add to cart:', error);
    }
  }

  trackByMedicineId(index: number, medicine: Medicine): number {
    return medicine.id;
  }
}
