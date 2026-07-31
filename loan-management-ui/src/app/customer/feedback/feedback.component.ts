import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { CustomerService } from '../../core/services/customer.service';
import { NavbarComponent } from '../../shared/navbar/navbar.component';
import { FeedbackQuestion } from '../../core/models/models';

@Component({
  selector: 'app-customer-feedback',
  standalone: true,
  imports: [CommonModule, FormsModule, NavbarComponent],
  templateUrl: './feedback.component.html'
})
export class CustomerFeedbackComponent implements OnInit {
  questions: FeedbackQuestion[] = [];
  answers: { [id: number]: string } = {};
  submittedIds: Set<number> = new Set();
  loading = true;
  msg = '';

  constructor(private customerService: CustomerService) {}

  ngOnInit(): void {
    this.customerService.getActiveFeedbackQuestions().subscribe(list => {
      this.questions = list;
      this.loading = false;
    });
  }

  submit(q: FeedbackQuestion): void {
    const answer = this.answers[q.id];
    if (!answer || !answer.trim()) return;

    this.customerService.submitFeedback(q.id, answer).subscribe(() => {
      this.submittedIds.add(q.id);
      this.msg = 'Thank you for your feedback!';
    });
  }
}
