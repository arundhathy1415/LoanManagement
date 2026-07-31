import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Verification, HelpReport } from '../models/models';

const API = 'https://localhost:55572/api/officer';

@Injectable({ providedIn: 'root' })
export class OfficerService {
  constructor(private http: HttpClient) {}

  getAssignedRequests(): Observable<{ backgroundVerifications: Verification[]; loanVerifications: Verification[] }> {
    return this.http.get<{ backgroundVerifications: Verification[]; loanVerifications: Verification[] }>(`${API}/assigned-requests`);
  }

  updateBackgroundVerification(id: number, status: string, remarks?: string): Observable<any> {
    return this.http.put(`${API}/background-verifications/${id}`, { status, remarks });
  }

  updateLoanVerification(id: number, status: string, remarks?: string): Observable<any> {
    return this.http.put(`${API}/loan-verifications/${id}`, { status, remarks });
  }

  getMyHelpReports(): Observable<HelpReport[]> {
    return this.http.get<HelpReport[]>(`${API}/help`);
  }

  raiseHelpReport(subject: string, message: string): Observable<any> {
    return this.http.post(`${API}/help`, { subject, message });
  }
}
