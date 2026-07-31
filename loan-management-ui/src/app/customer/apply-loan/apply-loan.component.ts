import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { CustomerService } from '../../core/services/customer.service';
import { NavbarComponent } from '../../shared/navbar/navbar.component';
import { LoanType } from '../../core/models/models';

@Component({
  selector: 'app-apply-loan',
  standalone: true,
  imports: [CommonModule, FormsModule, NavbarComponent],
  templateUrl: './apply-loan.component.html'
})
export class ApplyLoanComponent implements OnInit {
  loanTypes: LoanType[] = [];
  loanTypeId: number | null = null;
  amount: number | null = null;
  tenureMonths: number | null = null;
  purpose = '';

  error = '';
  success = '';

  constructor(private customerService: CustomerService) {}

  ngOnInit(): void {
    this.customerService.getLoanTypes().subscribe(list => this.loanTypes = list);
  }

  get selectedLoanType(): LoanType | undefined {
    return this.loanTypes.find(lt => lt.id === this.loanTypeId);
  }

  submit(): void {
    this.error = '';
    this.success = '';

    if (!this.loanTypeId || !this.amount || !this.tenureMonths) {
      this.error = 'Please fill in all required fields.';
      return;
    }

    this.customerService.applyLoan({
      loanTypeId: this.loanTypeId,
      amount: this.amount,
      tenureMonths: this.tenureMonths,
      purpose: this.purpose || undefined
    }).subscribe({
      next: () => {
        this.success = 'Loan request submitted successfully! You can track its status in "My Loans".';
        this.loanTypeId = null;
        this.amount = null;
        this.tenureMonths = null;
        this.purpose = '';
      },
      error: (err) => { this.error = err?.error?.message || 'Failed to submit loan request.'; }
    });
  }
}
