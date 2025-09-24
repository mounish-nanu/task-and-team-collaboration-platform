import { Component } from '@angular/core';

@Component({
  selector: 'app-root',
  standalone: true,
  template: `
  <div class="nav">
    <a routerLink="/">Board</a>
    <a routerLink="/login">Login</a>
  </div>
  <router-outlet></router-outlet>
  `
})
export class AppComponent {}
