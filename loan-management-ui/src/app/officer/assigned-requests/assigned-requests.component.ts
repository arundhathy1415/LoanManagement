import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { OfficerService } from '../../core/services/officer.service';
import { NavbarComponent } from '../../shared/navbar/navbar.component';
import { Verification } from '../../core/models/models';

@Component({
  selector: 'app-assigned-requests',
  standalone: true,
  imports: [CommonModule, FormsModule, NavbarComponent],
  templateUrl: './assigned-requests.component.html'
})
export class AssignedRequestsComponent implements OnInit {
  backgroundVerifications: Verification[] = [];
  loanVerifications: Verification[] = [];
  loading = true;

  bgRemarks: { [id: number]: string } = {};
  lvRemarks: { [id: number]: string } = {};
  msg = '';
  msgIsError = false;

  constructor(private officerService: OfficerService) {}

  ngOnInit(): void { this.load(); }

  load(): void {
    this.loading = true;
    this.officerService.getAssignedRequests().subscribe(res => {
      this.backgroundVerifications = res.backgroundVerifications;
      this.loanVerifications = res.loanVerifications;
      res.backgroundVerifications.forEach(v => this.bgRemarks[v.id] = v.remarks || '');
      res.loanVerifications.forEach(v => this.lvRemarks[v.id] = v.remarks || '');
      this.loading = false;
    });
  }

  updateBackground(id: number, status: string): void {
    this.msg = '';
    this.officerService.updateBackgroundVerification(id, status, this.bgRemarks[id]).subscribe({
      next: () => { this.msg = ''; this.load(); },
      error: (err) => { this.msgIsError = true; this.msg = err?.error?.message || 'Update failed.'; }
    });
  }

  updateLoanVerification(id: number, status: string): void {
    this.msg = '';
    this.officerService.updateLoanVerification(id, status, this.lvRemarks[id]).subscribe({
      next: () => { this.msg = ''; this.load(); },
      error: (err) => { this.msgIsError = true; this.msg = err?.error?.message || 'Update failed.'; }
    });
  }

  badgeClass(status: string): string {
    return 'badge badge-' + status.toLowerCase();
  }
}
