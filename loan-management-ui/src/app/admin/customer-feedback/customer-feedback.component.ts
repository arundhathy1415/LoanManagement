import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AdminService } from '../../core/services/admin.service';
import { NavbarComponent } from '../../shared/navbar/navbar.component';
import { CustomerFeedback } from '../../core/models/models';

@Component({
  selector: 'app-admin-customer-feedback',
  standalone: true,
  imports: [CommonModule, NavbarComponent],
  templateUrl: './customer-feedback.component.html'
})
export class AdminCustomerFeedbackComponent implements OnInit {
  feedback: CustomerFeedback[] = [];
  loading = true;

  constructor(private adminService: AdminService) {}

  ngOnInit(): void {
    this.adminService.getCustomerFeedback().subscribe(list => {
      this.feedback = list;
      this.loading = false;
    });
  }
}
