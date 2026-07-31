import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { LoanType, LoanRequest, HelpReport, FeedbackQuestion } from '../models/models';

const API = 'https://localhost:55572/api/customer';

@Injectable({ providedIn: 'root' })
export class CustomerService {
  constructor(private http: HttpClient) {}

  getLoanTypes(): Observable<LoanType[]> {
    return this.http.get<LoanType[]>(`${API}/loan-types`);
  }

  applyLoan(payload: { loanTypeId: number; amount: number; tenureMonths: number; purpose?: string }): Observable<any> {
    return this.http.post(`${API}/loan-requests`, payload);
  }

  getMyLoanRequests(): Observable<LoanRequest[]> {
    return this.http.get<LoanRequest[]>(`${API}/loan-requests`);
  }

  getMyHelpReports(): Observable<HelpReport[]> {
    return this.http.get<HelpReport[]>(`${API}/help`);
  }

  raiseHelpReport(subject: string, message: string): Observable<any> {
    return this.http.post(`${API}/help`, { subject, message });
  }

  getActiveFeedbackQuestions(): Observable<FeedbackQuestion[]> {
    return this.http.get<FeedbackQuestion[]>(`${API}/feedback-questions`);
  }

  submitFeedback(feedbackQuestionId: number, answer: string): Observable<any> {
    return this.http.post(`${API}/feedback`, { feedbackQuestionId, answer });
  }
}
