import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { CustomerService } from '../../services/customer.service';
import { Customer } from '../../models/models';

@Component({
  selector: 'app-customer-form',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './customer-form.component.html',
  styleUrls: ['./customer-form.component.css']
})
export class CustomerFormComponent {
  customer: Customer = {
    firstName: '',
    lastName: '',
    email: '',
    phone: '',
    monthlyIncome: 0
  };

  isLoading = false;
  errorMessage = '';
  successMessage = '';

  constructor(
    private customerService: CustomerService,
    private router: Router
  ) {}

  onSubmit() {
    if (this.validateForm()) {
      this.isLoading = true;
      this.errorMessage = '';
      this.successMessage = '';
      
      this.customerService.createCustomer(this.customer).subscribe({
        next: (response) => {
          this.successMessage = 'Customer created successfully!';
          this.isLoading = false;
          
          // Reset form after 2 seconds
          setTimeout(() => {
            this.resetForm();
            this.successMessage = '';
          }, 2000);
        },
        error: (error) => {
          this.errorMessage = 'Failed to create customer. Please check your input and try again.';
          this.isLoading = false;
          console.error('Error:', error);
        }
      });
    }
  }

  validateForm(): boolean {
    if (!this.customer.firstName.trim()) {
      this.errorMessage = 'First name is required';
      return false;
    }
    if (!this.customer.lastName.trim()) {
      this.errorMessage = 'Last name is required';
      return false;
    }
    if (!this.customer.email.trim() || !this.isValidEmail(this.customer.email)) {
      this.errorMessage = 'Valid email is required';
      return false;
    }
    if (!this.customer.phone.trim()) {
      this.errorMessage = 'Phone number is required';
      return false;
    }
    if (this.customer.monthlyIncome <= 0) {
      this.errorMessage = 'Monthly income must be greater than 0';
      return false;
    }
    return true;
  }

  isValidEmail(email: string): boolean {
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    return emailRegex.test(email);
  }

  resetForm() {
    this.customer = {
      firstName: '',
      lastName: '',
      email: '',
      phone: '',
      monthlyIncome: 0
    };
    this.errorMessage = '';
  }
}
