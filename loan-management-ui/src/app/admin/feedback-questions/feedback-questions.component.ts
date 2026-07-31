import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AdminService } from '../../core/services/admin.service';
import { NavbarComponent } from '../../shared/navbar/navbar.component';
import { FeedbackQuestion } from '../../core/models/models';

@Component({
  selector: 'app-admin-feedback-questions',
  standalone: true,
  imports: [CommonModule, FormsModule, NavbarComponent],
  templateUrl: './feedback-questions.component.html'
})
export class AdminFeedbackQuestionsComponent implements OnInit {
  questions: FeedbackQuestion[] = [];
  loading = true;
  newQuestion = '';
  editingId: number | null = null;
  editingText = '';

  constructor(private adminService: AdminService) {}

  ngOnInit(): void { this.load(); }

  load(): void {
    this.loading = true;
    this.adminService.getFeedbackQuestions().subscribe(list => {
      this.questions = list;
      this.loading = false;
    });
  }

  add(): void {
    if (!this.newQuestion.trim()) return;
    this.adminService.createFeedbackQuestion(this.newQuestion.trim()).subscribe(() => {
      this.newQuestion = '';
      this.load();
    });
  }

  startEdit(q: FeedbackQuestion): void {
    this.editingId = q.id;
    this.editingText = q.question;
  }

  cancelEdit(): void {
    this.editingId = null;
    this.editingText = '';
  }

  saveEdit(q: FeedbackQuestion): void {
    this.adminService.updateFeedbackQuestion(q.id, this.editingText, q.active).subscribe(() => {
      this.cancelEdit();
      this.load();
    });
  }

  toggleActive(q: FeedbackQuestion): void {
    this.adminService.updateFeedbackQuestion(q.id, q.question, !q.active).subscribe(() => this.load());
  }
}
