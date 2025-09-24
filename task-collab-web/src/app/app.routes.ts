import { Routes } from '@angular/router';
import { LoginComponent } from './auth/login.component';
import { BoardComponent } from './board/board.component';
import { authGuard } from './core/auth.guard';

export const routes: Routes = [
  { path: '', component: BoardComponent, canActivate: [authGuard] },
  { path: 'login', component: LoginComponent }
];
