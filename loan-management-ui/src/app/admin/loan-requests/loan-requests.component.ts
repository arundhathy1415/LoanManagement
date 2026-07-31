import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AdminService } from '../../core/services/admin.service';
import { NavbarComponent } from '../../shared/navbar/navbar.component';
import { LoanRequest, UserListItem } from '../../core/models/models';

@Component({
  selector: 'app-admin-loan-requests',
  standalone: true,
  imports: [CommonModule, FormsModule, NavbarComponent],
  templateUrl: './loan-requests.component.html'
})
export class AdminLoanRequestsComponent implements OnInit {
  requests: LoanRequest[] = [];
  officers: UserListItem[] = [];
  loading = true;
  msg = '';

  // request id -> selected officer id, for the inline assign dropdowns
  selectedOfficer: { [requestId: number]: number } = {};

  constructor(private adminService: AdminService) {}

  ngOnInit(): void {
    this.load();
    this.adminService.getOfficers().subscribe(list => {
      this.officers = list.filter(o => o.status === 'Approved');
    });
  }

  load(): void {
    this.loading = true;
    this.adminService.getLoanRequests().subscribe(list => {
      this.requests = list;
      this.loading = false;
    });
  }

  assignBackground(requestId: number): void {
    const officerId = this.selectedOfficer[requestId];
    if (!officerId) { this.msg = 'Please select an officer first.'; return; }
    this.msg = '';
    this.adminService.assignBackgroundVerification(requestId, officerId).subscribe({
      next: () => { this.msg = 'Officer assigned for background verification.'; this.load(); },
      error: (err) => { this.msg = err?.error?.message || 'Assignment failed.'; }
    });
  }

  assignLoanVerification(requestId: number): void {
    const officerId = this.selectedOfficer[requestId];
    if (!officerId) { this.msg = 'Please select an officer first.'; return; }
    this.msg = '';
    this.adminService.assignLoanVerification(requestId, officerId).subscribe({
      next: () => { this.msg = 'Officer assigned for loan verification.'; this.load(); },
      error: (err) => { this.msg = err?.error?.message || 'Assignment failed.'; }
    });
  }

  badgeClass(status: string): string {
    return 'badge badge-' + status.toLowerCase();
  }

  // Background verification can only be assigned while the request is still Pending.
  canAssignBackground(r: LoanRequest): boolean {
    return r.status === 'Pending';
  }

  // Loan verification can only be assigned once background verification has come back Verified
  // (i.e. the request has advanced to "BackgroundVerified"). This mirrors the backend guard.
  canAssignLoanVerification(r: LoanRequest): boolean {
    return r.status === 'BackgroundVerified';
  }
}
