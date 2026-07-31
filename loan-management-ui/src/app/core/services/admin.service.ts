import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  UserListItem, LoanRequest, Verification, FeedbackQuestion,
  CustomerFeedback, HelpReport, LoanType, DashboardStats
} from '../models/models';

const API = 'https://localhost:55572/api/admin';

@Injectable({ providedIn: 'root' })
export class AdminService {
  constructor(private http: HttpClient) {}

  getDashboard(): Observable<DashboardStats> {
    return this.http.get<DashboardStats>(`${API}/dashboard`);
  }

  getCustomers(): Observable<UserListItem[]> {
    return this.http.get<UserListItem[]>(`${API}/customers`);
  }

  updateCustomerStatus(userId: number, status: string): Observable<any> {
    return this.http.put(`${API}/customers/${userId}/status`, { status });
  }

  getOfficers(): Observable<UserListItem[]> {
    return this.http.get<UserListItem[]>(`${API}/officers`);
  }

  updateOfficerStatus(userId: number, status: string): Observable<any> {
    return this.http.put(`${API}/officers/${userId}/status`, { status });
  }

  getLoanRequests(): Observable<LoanRequest[]> {
    return this.http.get<LoanRequest[]>(`${API}/loan-requests`);
  }

  assignBackgroundVerification(loanRequestId: number, officerId: number): Observable<any> {
    return this.http.post(`${API}/loan-requests/${loanRequestId}/assign-background-verification`, { officerId });
  }

  assignLoanVerification(loanRequestId: number, officerId: number): Observable<any> {
    return this.http.post(`${API}/loan-requests/${loanRequestId}/assign-loan-verification`, { officerId });
  }

  getBackgroundVerifications(): Observable<Verification[]> {
    return this.http.get<Verification[]>(`${API}/background-verifications`);
  }

  updateBackgroundVerification(id: number, status: string, remarks?: string): Observable<any> {
    return this.http.put(`${API}/background-verifications/${id}`, { status, remarks });
  }

  deleteBackgroundVerification(id: number): Observable<any> {
    return this.http.delete(`${API}/background-verifications/${id}`);
  }

  getLoanVerifications(): Observable<Verification[]> {
    return this.http.get<Verification[]>(`${API}/loan-verifications`);
  }

  updateLoanVerification(id: number, status: string, remarks?: string): Observable<any> {
    return this.http.put(`${API}/loan-verifications/${id}`, { status, remarks });
  }

  deleteLoanVerification(id: number): Observable<any> {
    return this.http.delete(`${API}/loan-verifications/${id}`);
  }

  getHelpReports(): Observable<HelpReport[]> {
    return this.http.get<HelpReport[]>(`${API}/help-reports`);
  }

  updateHelpReport(id: number, status: string, adminResponse?: string): Observable<any> {
    return this.http.put(`${API}/help-reports/${id}`, { status, adminResponse });
  }

  getFeedbackQuestions(): Observable<FeedbackQuestion[]> {
    return this.http.get<FeedbackQuestion[]>(`${API}/feedback-questions`);
  }

  createFeedbackQuestion(question: string): Observable<any> {
    return this.http.post(`${API}/feedback-questions`, { question });
  }

  updateFeedbackQuestion(id: number, question: string, active: boolean): Observable<any> {
    return this.http.put(`${API}/feedback-questions/${id}`, { id, question, active });
  }

  getCustomerFeedback(): Observable<CustomerFeedback[]> {
    return this.http.get<CustomerFeedback[]>(`${API}/customer-feedback`);
  }

  getLoanTypes(): Observable<LoanType[]> {
    return this.http.get<LoanType[]>(`${API}/loan-types`);
  }
}
