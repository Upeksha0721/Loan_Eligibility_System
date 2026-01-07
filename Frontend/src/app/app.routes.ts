import { Routes } from '@angular/router';
import { LoanCalculatorComponent } from './components/loan-calculator/loan-calculator.component';
import { CustomerListComponent } from './components/customer-list/customer-list.component';
import { CustomerFormComponent } from './components/customer-form/customer-form.component';

export const routes: Routes = [
  { path: '', redirectTo: '/calculator', pathMatch: 'full' },
  { path: 'calculator', component: LoanCalculatorComponent },
  { path: 'customers', component: CustomerListComponent },
  { path: 'add-customer', component: CustomerFormComponent },
  { path: '**', redirectTo: '/calculator' }
];
