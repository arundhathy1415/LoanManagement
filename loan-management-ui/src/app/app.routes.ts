import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { roleGuard } from './core/guards/role.guard';

import { LoginComponent } from './auth/login/login.component';
import { RegisterComponent } from './auth/register/register.component';
import { ProfileComponent } from './auth/profile/profile.component';

import { AdminCustomersComponent } from './admin/customers/customers.component';
import { AdminOfficersComponent } from './admin/officers/officers.component';
import { AdminLoanRequestsComponent } from './admin/loan-requests/loan-requests.component';
import { AdminBackgroundVerificationComponent } from './admin/background-verification/background-verification.component';
import { AdminLoanVerificationComponent } from './admin/loan-verification/loan-verification.component';
import { AdminFeedbackQuestionsComponent } from './admin/feedback-questions/feedback-questions.component';
import { AdminCustomerFeedbackComponent } from './admin/customer-feedback/customer-feedback.component';
import { AdminHelpReportsComponent } from './admin/help-reports/help-reports.component';

import { ApplyLoanComponent } from './customer/apply-loan/apply-loan.component';
import { LoanStatusComponent } from './customer/loan-status/loan-status.component';
import { CustomerHelpComponent } from './customer/help/help.component';
import { CustomerFeedbackComponent } from './customer/feedback/feedback.component';

import { AssignedRequestsComponent } from './officer/assigned-requests/assigned-requests.component';
import { OfficerHelpComponent } from './officer/help/help.component';

export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterComponent },
  { path: 'profile', component: ProfileComponent, canActivate: [authGuard] },

  // Admin
  { path: 'admin/customers', component: AdminCustomersComponent, canActivate: [roleGuard(['Admin'])] },
  { path: 'admin/officers', component: AdminOfficersComponent, canActivate: [roleGuard(['Admin'])] },
  { path: 'admin/loan-requests', component: AdminLoanRequestsComponent, canActivate: [roleGuard(['Admin'])] },
  { path: 'admin/background-verification', component: AdminBackgroundVerificationComponent, canActivate: [roleGuard(['Admin'])] },
  { path: 'admin/loan-verification', component: AdminLoanVerificationComponent, canActivate: [roleGuard(['Admin'])] },
  { path: 'admin/feedback-questions', component: AdminFeedbackQuestionsComponent, canActivate: [roleGuard(['Admin'])] },
  { path: 'admin/customer-feedback', component: AdminCustomerFeedbackComponent, canActivate: [roleGuard(['Admin'])] },
  { path: 'admin/help-reports', component: AdminHelpReportsComponent, canActivate: [roleGuard(['Admin'])] },

  // Customer
  { path: 'customer/apply-loan', component: ApplyLoanComponent, canActivate: [roleGuard(['Customer'])] },
  { path: 'customer/loan-status', component: LoanStatusComponent, canActivate: [roleGuard(['Customer'])] },
  { path: 'customer/help', component: CustomerHelpComponent, canActivate: [roleGuard(['Customer'])] },
  { path: 'customer/feedback', component: CustomerFeedbackComponent, canActivate: [roleGuard(['Customer'])] },

  // Officer
  { path: 'officer/assigned-requests', component: AssignedRequestsComponent, canActivate: [roleGuard(['Officer'])] },
  { path: 'officer/help', component: OfficerHelpComponent, canActivate: [roleGuard(['Officer'])] },

  { path: '**', redirectTo: 'login' }
];
