import { Component, OnInit } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { OrderService } from '../../core/services/order';
import { AuthService } from '../../core/services/auth';
import { PrescriptionService } from '../../core/services/prescription';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [CommonModule, DatePipe],
  templateUrl: './profile.html',
  styleUrls: ['./profile.css']
})
export class ProfileComponent implements OnInit {
  orders: any[] = [];
  prescriptions: any[] = [];
  user: any;
  loading = true;
  loadingPrescriptions = false;
  activeTab = 'orders';
  expandedOrders = new Set<number>();

  constructor(
    private orderService: OrderService, 
    private authService: AuthService,
    private prescriptionService: PrescriptionService
  ) {}

  ngOnInit() {
    this.user = this.authService.getUser() || JSON.parse(localStorage.getItem('currentUser') || '{}');
    console.log('Profile user:', this.user);
    
    if (this.user?.id) {
      this.loadOrders();
      this.loadPrescriptions();
    } else {
      this.loading = false;
    }
  }

  loadOrders() {
    this.orderService.getOrdersByUser(this.user.id).subscribe({
      next: (data) => {
        this.orders = data;
        this.loading = false;
        console.log('Orders loaded from API:', data);
      },
      error: (err) => {
        console.error('Error loading orders from API:', err);
        this.orders = [];
        this.loading = false;
      }
    });
  }

  loadPrescriptions() {
    this.loadingPrescriptions = true;
    
    this.prescriptionService.getByUserId(this.user.id).subscribe({
      next: (data) => {
        this.prescriptions = data;
        this.loadingPrescriptions = false;
        console.log('Prescriptions loaded from API:', this.prescriptions);
      },
      error: (err) => {
        console.error('Error loading prescriptions from API:', err);
        this.prescriptions = [];
        this.loadingPrescriptions = false;
      }
    });
  }

  viewPrescription(prescription: any) {
    const fileUrl = this.prescriptionService.getFileUrl(prescription);
    window.open(fileUrl, '_blank');
  }

  toggleOrderDetails(orderId: number) {
    if (this.expandedOrders.has(orderId)) {
      this.expandedOrders.delete(orderId);
    } else {
      this.expandedOrders.add(orderId);
    }
  }
}
