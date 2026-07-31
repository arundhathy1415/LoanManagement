import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CustomerService } from '../../core/services/customer.service';
import { NavbarComponent } from '../../shared/navbar/navbar.component';
import { LoanRequest } from '../../core/models/models';

@Component({
  selector: 'app-loan-status',
  standalone: true,
  imports: [CommonModule, NavbarComponent],
  templateUrl: './loan-status.component.html'
})
export class LoanStatusComponent implements OnInit {
  requests: LoanRequest[] = [];
  loading = true;

  constructor(private customerService: CustomerService) {}

  ngOnInit(): void {
    this.customerService.getMyLoanRequests().subscribe(list => {
      this.requests = list;
      this.loading = false;
    });
  }

  badgeClass(status: string): string {
    return 'badge badge-' + status.toLowerCase();
  }
}
