import { Injectable } from '@angular/core';
import { CanActivate, Router } from '@angular/router';
import { AuthService } from '../services/auth'; 

@Injectable({ providedIn: 'root' })
export class AuthGuard implements CanActivate {
  constructor(private router: Router, private auth: AuthService) {}

  canActivate(): boolean {
    try {
      const token = this.auth.getToken();
      const user = this.auth.getUser();
      
      if (!token || !user) {
        this.router.navigate(['/login']);
        return false;
      }
      
      if (token.trim().length === 0) {
        this.auth.logout();
        this.router.navigate(['/login']);
        return false;
      }
      
      return true;
    } catch (error) {
      console.error('Auth guard error:', error);
      this.router.navigate(['/login']);
      return false;
    }
  }
}