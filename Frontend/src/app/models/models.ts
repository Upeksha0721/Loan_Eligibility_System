// loan-request.model.ts
export interface LoanRequest {
  loanAmount: number;
  interestRate: number;
  tenureMonths: number;
  monthlyIncome: number;
  customerId?: number;
}

// loan-response.model.ts
export interface LoanResponse {
  emi: number;
  emiToIncomeRatio: number;
  eligibilityStatus: string;
  riskLevel: string;
  message: string;
  requestDetails?: LoanRequest;
}

// customer.model.ts
export interface Customer {
  customerId?: number;
  firstName: string;
  lastName: string;
  email: string;
  phone: string;
  monthlyIncome: number;
  createdDate?: Date;
  updatedDate?: Date;
}
