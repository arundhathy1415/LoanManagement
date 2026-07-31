import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AdminService } from '../../core/services/admin.service';
import { NavbarComponent } from '../../shared/navbar/navbar.component';
import { UserListItem } from '../../core/models/models';

@Component({
  selector: 'app-admin-customers',
  standalone: true,
  imports: [CommonModule, NavbarComponent],
  templateUrl: './customers.component.html'
})
export class AdminCustomersComponent implements OnInit {
  customers: UserListItem[] = [];
  loading = true;

  constructor(private adminService: AdminService) {}

  ngOnInit(): void { this.load(); }

  load(): void {
    this.loading = true;
    this.adminService.getCustomers().subscribe(list => {
      this.customers = list;
      this.loading = false;
    });
  }

  setStatus(userId: number, status: string): void {
    this.adminService.updateCustomerStatus(userId, status).subscribe(() => this.load());
  }

  badgeClass(status: string): string {
    return 'badge badge-' + status.toLowerCase();
  }
}
