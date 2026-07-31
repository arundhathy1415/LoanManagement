import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AdminService } from '../../core/services/admin.service';
import { NavbarComponent } from '../../shared/navbar/navbar.component';
import { Verification } from '../../core/models/models';

@Component({
  selector: 'app-admin-loan-verification',
  standalone: true,
  imports: [CommonModule, FormsModule, NavbarComponent],
  templateUrl: './loan-verification.component.html'
})
export class AdminLoanVerificationComponent implements OnInit {
  items: Verification[] = [];
  loading = true;
  remarks: { [id: number]: string } = {};
  msg = '';
  msgIsError = false;

  constructor(private adminService: AdminService) {}

  ngOnInit(): void { this.load(); }

  load(): void {
    this.loading = true;
    this.adminService.getLoanVerifications().subscribe(list => {
      this.items = list;
      list.forEach(v => this.remarks[v.id] = v.remarks || '');
      this.loading = false;
    });
  }

  update(id: number, status: string): void {
    this.msg = '';
    this.adminService.updateLoanVerification(id, status, this.remarks[id]).subscribe({
      next: () => { this.msg = ''; this.load(); },
      error: (err) => { this.msgIsError = true; this.msg = err?.error?.message || 'Update failed.'; }
    });
  }

  remove(id: number): void {
    if (!confirm('Delete this loan verification record?')) return;
    this.msg = '';
    this.adminService.deleteLoanVerification(id).subscribe({
      next: () => { this.msg = ''; this.load(); },
      error: (err) => { this.msgIsError = true; this.msg = err?.error?.message || 'Delete failed.'; }
    });
  }

  badgeClass(status: string): string {
    return 'badge badge-' + status.toLowerCase();
  }
}
