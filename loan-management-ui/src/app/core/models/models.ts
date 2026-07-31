export interface AuthResponse {
  token: string;
  userId: number;
  fullName: string;
  email: string;
  role: 'Admin' | 'Customer' | 'Officer';
  status: string;
}

export interface Profile {
  userId: number;
  fullName: string;
  email: string;
  phone?: string;
  address?: string;
  role: string;
  status: string;
  createdAt: string;
}

export interface UserListItem {
  id: number;
  userId: number;
  fullName: string;
  email: string;
  phone?: string;
  status: string;
  createdAt: string;
}

export interface LoanType {
  id: number;
  name: string;
  description?: string;
  interestRate: number;
  maxTenureMonths: number;
}

export interface LoanRequest {
  id: number;
  customerName: string;
  customerEmail: string;
  loanTypeName: string;
  amount: number;
  tenureMonths: number;
  purpose?: string;
  status: string;
  assignedOfficerId?: number;
  assignedOfficerName?: string;
  createdAt: string;
}

export interface Verification {
  id: number;
  loanRequestId: number;
  customerName: string;
  loanTypeName: string;
  amount: number;
  officerName: string;
  status: string;
  remarks?: string;
  assignedAt: string;
  updatedAt?: string;
}

export interface FeedbackQuestion {
  id: number;
  question: string;
  active: boolean;
}

export interface CustomerFeedback {
  id: number;
  customerName: string;
  question: string;
  answer: string;
  createdAt: string;
}

export interface HelpReport {
  id: number;
  raisedBy: string;
  raisedByRole: string;
  subject: string;
  message: string;
  status: string;
  adminResponse?: string;
  createdAt: string;
  updatedAt?: string;
}

export interface DashboardStats {
  totalCustomers: number;
  pendingCustomers: number;
  totalOfficers: number;
  pendingOfficers: number;
  totalLoanRequests: number;
  pendingLoanRequests: number;
  openHelpReports: number;
}
