import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../core/services/auth.service';
import { NavbarComponent } from '../../shared/navbar/navbar.component';
import { Profile } from '../../core/models/models';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [CommonModule, FormsModule, NavbarComponent],
  templateUrl: './profile.component.html'
})
export class ProfileComponent implements OnInit {
  profile: Profile | null = null;

  fullName = '';
  phone = '';
  address = '';

  currentPassword = '';
  newPassword = '';

  profileMsg = '';
  profileErr = '';
  passwordMsg = '';
  passwordErr = '';

  constructor(private auth: AuthService) {}

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.auth.getProfile().subscribe(p => {
      this.profile = p;
      this.fullName = p.fullName;
      this.phone = p.phone || '';
      this.address = p.address || '';
    });
  }

  updateProfile(): void {
    this.profileMsg = '';
    this.profileErr = '';
    this.auth.updateProfile({ fullName: this.fullName, phone: this.phone, address: this.address }).subscribe({
      next: () => { this.profileMsg = 'Profile updated successfully.'; this.load(); },
      error: (err) => { this.profileErr = err?.error?.message || 'Update failed.'; }
    });
  }

  changePassword(): void {
    this.passwordMsg = '';
    this.passwordErr = '';
    this.auth.changePassword({ currentPassword: this.currentPassword, newPassword: this.newPassword }).subscribe({
      next: () => { this.passwordMsg = 'Password changed successfully.'; this.currentPassword = ''; this.newPassword = ''; },
      error: (err) => { this.passwordErr = err?.error?.message || 'Change failed.'; }
    });
  }
}
