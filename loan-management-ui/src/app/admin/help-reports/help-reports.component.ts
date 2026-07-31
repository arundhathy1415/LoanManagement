import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AdminService } from '../../core/services/admin.service';
import { NavbarComponent } from '../../shared/navbar/navbar.component';
import { HelpReport } from '../../core/models/models';

@Component({
  selector: 'app-admin-help-reports',
  standalone: true,
  imports: [CommonModule, FormsModule, NavbarComponent],
  templateUrl: './help-reports.component.html'
})
export class AdminHelpReportsComponent implements OnInit {
  reports: HelpReport[] = [];
  loading = true;
  responses: { [id: number]: string } = {};

  constructor(private adminService: AdminService) {}

  ngOnInit(): void { this.load(); }

  load(): void {
    this.loading = true;
    this.adminService.getHelpReports().subscribe(list => {
      this.reports = list;
      list.forEach(r => this.responses[r.id] = r.adminResponse || '');
      this.loading = false;
    });
  }

  update(id: number, status: string): void {
    this.adminService.updateHelpReport(id, status, this.responses[id]).subscribe(() => this.load());
  }

  badgeClass(status: string): string {
    return 'badge badge-' + status.toLowerCase();
  }
}
