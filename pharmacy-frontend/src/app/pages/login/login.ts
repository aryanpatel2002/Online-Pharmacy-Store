import { Component } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { AuthService } from '../../core/services/auth';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms'; 

@Component({
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  selector: 'app-login',
  templateUrl: './login.html',
  styleUrls: ['./login.css']
})
export class LoginComponent {
  email = '';
  password = '';
  loading = false;
  testing = false;

  constructor(private auth: AuthService, private router: Router) {
    this.auth.testConnection().subscribe({
      next: (response) => console.log('Backend connected:', response),
      error: (error) => console.error('Backend connection failed:', error)
    });
  }

  login() {
    if (!this.email || !this.password) {
      return;
    }
    
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    if (!emailRegex.test(this.email)) {
      return;
    }
    
    this.loading = true;
    console.log('Attempting login for:', this.email);

    this.auth.login({ email: this.email, password: this.password }).subscribe({
      next: (res) => {
        try {
          this.loading = false;
          console.log('Login response:', res);
          
          const validRoles = ['Admin', 'Pharmacist', 'Customer', 'User'];
          if (!validRoles.includes(res.role)) {
            console.warn('Invalid role:', res.role);
            this.router.navigate(['/login']);
            return;
          }
          
          switch (res.role) {
            case 'Admin':
              this.router.navigate(['/admin']);
              break;
            case 'Pharmacist':
              this.router.navigate(['/pharmacist']);
              break;
            case 'Customer':
            case 'User':
              this.router.navigate(['/home']);
              break;
            default:
              this.router.navigate(['/login']);
          }
        } catch (error) {
          this.loading = false;
          console.error('Login processing error:', error);
        }
      },
      error: (error) => {
        this.loading = false;
        console.error('Login error details:', error);
        
        console.error('Login failed:', error);
      }
    });
  }

  testConnection() {
    this.testing = true;
    console.log('Testing backend connection...');
    
    this.auth.testConnection().subscribe({
      next: (response) => {
        this.testing = false;
        console.log('Backend connection successful:', response);
      },
      error: (error) => {
        this.testing = false;
        console.error('Backend connection failed:', error);
      }
    });
  }
}
