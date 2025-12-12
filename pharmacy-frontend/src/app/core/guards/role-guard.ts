import { Injectable } from '@angular/core';
import { ActivatedRouteSnapshot, CanActivate, Router } from '@angular/router';
import { AuthService } from '../services/auth';

@Injectable({ providedIn: 'root' })
export class RoleGuard implements CanActivate {
  constructor(private auth: AuthService, private router: Router) {}

  canActivate(route: ActivatedRouteSnapshot): boolean {
    try {
      const user = this.auth.getUser();
      const allowedRoles = route.data['roles'] as string[];

      if (!user) {
        this.router.navigate(['/login']);
        return false;
      }

      if (!allowedRoles || allowedRoles.length === 0) {
        return true;
      }

      if (allowedRoles.includes(user.role)) {
        return true;
      }

      switch (user.role) {
        case 'Admin':
          this.router.navigate(['/admin']);
          break;
        case 'Pharmacist':
          this.router.navigate(['/pharmacist']);
          break;
        default:
          this.router.navigate(['/home']);
      }
      
      return false;
    } catch (error) {
      console.error('Role guard error:', error);
      this.router.navigate(['/login']);
      return false;
    }
  }
}
