import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { LoanRequest, LoanResponse } from '../models/models';

@Injectable({
  providedIn: 'root'
})
export class LoanService {
  private apiUrl = 'http://localhost:7200/api/loan'; // Update port as needed

  constructor(private http: HttpClient) { }

  calculateLoan(request: LoanRequest): Observable<LoanResponse> {
    return this.http.post<LoanResponse>(`${this.apiUrl}/calculate`, request);
  }

  calculateEMI(loanAmount: number, interestRate: number, tenureMonths: number): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/calculate-emi`, {
      params: {
        loanAmount: loanAmount.toString(),
        interestRate: interestRate.toString(),
        tenureMonths: tenureMonths.toString()
      }
    });
  }
}
