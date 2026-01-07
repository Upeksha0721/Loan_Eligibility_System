import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { LoanService } from '../../services/loan.service';
import { LoanRequest, LoanResponse } from '../../models/models';

@Component({
  selector: 'app-loan-calculator',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './loan-calculator.component.html',
  styleUrls: ['./loan-calculator.component.css']
})
export class LoanCalculatorComponent {
  loanRequest: LoanRequest = {
    loanAmount: 500000,
    interestRate: 8.5,
    tenureMonths: 60,
    monthlyIncome: 50000
  };

  loanResponse: LoanResponse | null = null;
  isLoading = false;
  errorMessage = '';

  constructor(private loanService: LoanService) {}

  onSubmit() {
    if (this.validateForm()) {
      this.isLoading = true;
      this.errorMessage = '';
      
      this.loanService.calculateLoan(this.loanRequest).subscribe({
        next: (response) => {
          this.loanResponse = response;
          this.isLoading = false;
        },
        error: (error) => {
          this.errorMessage = 'Failed to calculate loan. Please try again.';
          this.isLoading = false;
          console.error('Error:', error);
        }
      });
    }
  }

  validateForm(): boolean {
    if (this.loanRequest.loanAmount < 1000 || this.loanRequest.loanAmount > 100000000) {
      this.errorMessage = 'Loan amount must be between 1,000 and 100,000,000';
      return false;
    }
    if (this.loanRequest.interestRate < 0.01 || this.loanRequest.interestRate > 100) {
      this.errorMessage = 'Interest rate must be between 0.01% and 100%';
      return false;
    }
    if (this.loanRequest.tenureMonths < 1 || this.loanRequest.tenureMonths > 360) {
      this.errorMessage = 'Tenure must be between 1 and 360 months';
      return false;
    }
    if (this.loanRequest.monthlyIncome <= 0) {
      this.errorMessage = 'Monthly income must be greater than 0';
      return false;
    }
    return true;
  }

  reset() {
    this.loanRequest = {
      loanAmount: 500000,
      interestRate: 8.5,
      tenureMonths: 60,
      monthlyIncome: 50000
    };
    this.loanResponse = null;
    this.errorMessage = '';
  }

  getTenureInYears(): number {
    return Math.floor(this.loanRequest.tenureMonths / 12);
  }

  getRemainingMonths(): number {
    return this.loanRequest.tenureMonths % 12;
  }
}
