import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { OfficerService } from '../../core/services/officer.service';
import { NavbarComponent } from '../../shared/navbar/navbar.component';
import { HelpReport } from '../../core/models/models';

@Component({
  selector: 'app-officer-help',
  standalone: true,
  imports: [CommonModule, FormsModule, NavbarComponent],
  templateUrl: './help.component.html'
})
export class OfficerHelpComponent implements OnInit {
  reports: HelpReport[] = [];
  loading = true;

  subject = '';
  message = '';
  success = '';
  error = '';

  constructor(private officerService: OfficerService) {}

  ngOnInit(): void { this.load(); }

  load(): void {
    this.loading = true;
    this.officerService.getMyHelpReports().subscribe(list => {
      this.reports = list;
      this.loading = false;
    });
  }

  submit(): void {
    this.error = '';
    this.success = '';
    if (!this.subject.trim() || !this.message.trim()) {
      this.error = 'Please fill in both subject and message.';
      return;
    }

    this.officerService.raiseHelpReport(this.subject, this.message).subscribe({
      next: () => {
        this.success = 'Help request submitted.';
        this.subject = '';
        this.message = '';
        this.load();
      },
      error: (err) => { this.error = err?.error?.message || 'Failed to submit request.'; }
    });
  }

  badgeClass(status: string): string {
    return 'badge badge-' + status.toLowerCase();
  }
}
