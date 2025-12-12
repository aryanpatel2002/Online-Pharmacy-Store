import { Component } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router, RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './register.html',
  styleUrls: ['./register.css']
})
export class RegisterComponent {
  user = {
    userName: '',
    email: '',
    password: '',
    role: 'Customer'
  };
  loading = false;

  constructor(private http: HttpClient, private router: Router) {}

  register() {
    if (this.loading) return;
    
    console.log('Sending data:', this.user);
    this.loading = true;

    this.http.post('http://localhost:5052/api/Auth/register', this.user).subscribe({
      next: (res: any) => {
        this.loading = false;
        
        const registeredUsers = JSON.parse(localStorage.getItem('registeredUsers') || '[]');
        const newUser = {
          ...this.user,
          id: Date.now(),
          registrationDate: new Date().toISOString()
        };
        registeredUsers.push(newUser);
        localStorage.setItem('registeredUsers', JSON.stringify(registeredUsers));
        
        Swal.fire({
          title: 'Account Created 🎉',
          text: 'You can now log in to your account.',
          icon: 'success',
          confirmButtonColor: '#2563eb'
        }).then(() => this.router.navigate(['/login']));
      },
      error: (err) => {
        this.loading = false;
        console.error('Registration error:', err);
        this.handleRegistrationError(err);
      }
    });
  }



  handleRegistrationError(err: any) {
    console.log('Full error object:', err);
    let title = 'Registration Failed';
    let message = 'An error occurred during registration.';

    const errorText = JSON.stringify(err.error || err.message || '').toLowerCase();
    const errorMessage = err.error?.message || err.error || err.message || '';
    
    if (err.status === 400 || err.status === 409) {
      if (errorText.includes('email') || errorText.includes('already exists') || errorText.includes('duplicate')) {
        title = 'Email Already Registered';
        message = `The email "${this.user.email}" is already registered. Please use a different email address or try logging in.`;
      } else if (errorText.includes('username') || errorText.includes('user name')) {
        title = 'Username Taken';
        message = 'This username is already taken. Please choose a different username.';
      } else {
        title = 'Registration Error';
        message = errorMessage || 'Please check your information and try again.';
      }
    } else if (err.status === 0) {
      title = 'Connection Error';
      message = 'Cannot connect to server. Please check your internet connection.';
    } else if (err.status >= 500) {
      title = 'Server Error';
      message = 'Server is temporarily unavailable. Please try again later.';
    }

    Swal.fire({
      title: title,
      text: message,
      icon: 'error',
      confirmButtonColor: '#ef4444'
    });
  }
}
