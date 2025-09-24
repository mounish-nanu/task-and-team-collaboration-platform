import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ApiService } from '../core/api.service';
import { AuthService } from '../core/auth.service';

@Component({
  standalone: true,
  selector: 'app-login',
  imports: [FormsModule],
  template: `
  <div class="container">
    <h2>Login</h2>
    <form (ngSubmit)="submit()">
      <label>Email</label>
      <input [(ngModel)]="email" name="email" required />
      <label>Password</label>
      <input [(ngModel)]="password" name="password" type="password" required />
      <button type="submit">Login</button>
    </form>
    <p>Seed user: admin@example.com / Admin@123</p>
  </div>`
})
export class LoginComponent {
  email = 'admin@example.com';
  password = 'Admin@123';
  constructor(private api: ApiService, private auth: AuthService, private router: Router) {}
  submit() {
    this.api.login(this.email, this.password).subscribe(res => {
      this.auth.token = res.token;
      this.router.navigateByUrl('/');
    });
  }
}
