import { Component } from '@angular/core';
import { Router, RouterModule, RouterOutlet } from '@angular/router';
import { CommonModule } from '@angular/common';
import { AuthService } from './core/services/auth';
import { NavbarComponent } from './shared/components/navbar/navbar';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, RouterOutlet, RouterModule, NavbarComponent],
  templateUrl:'./app.html',
  styleUrls: ['./app.css']
})
export class AppComponent {
  constructor(private router: Router, private auth: AuthService) {}

  isLoggedIn(): boolean {
    return !!localStorage.getItem('token');
  }

  navigate(path: string) {
    this.router.navigate([path]);
  }

  logout() {
    localStorage.removeItem('token');
    this.router.navigate(['/login']);
  }
  showNavbar(): boolean {
    const path = window.location.pathname;
    return !(path.includes('login') || path.includes('register'));
  }
}

