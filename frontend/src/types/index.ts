// User related types
export interface User {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  createdAt: Date;
  updatedAt: Date;
}

export interface AuthUser extends User {
  isEmailVerified: boolean;
}

// Employment related types
export interface Employer {
  id: string;
  name: string;
  address: string;
  phone?: string;
  email?: string;
  website?: string;
  createdAt: Date;
  updatedAt: Date;
}

export interface Employment {
  id: string;
  userId: string;
  employerId: string;
  employer: Employer;
  position: string;
  startDate: Date;
  endDate?: Date;
  isCurrent: boolean;
  offerLetterUrl?: string;
  createdAt: Date;
  updatedAt: Date;
}

// Document related types
export interface Document {
  id: string;
  employmentId: string;
  type: DocumentType;
  fileName: string;
  fileUrl: string;
  fileSize: number;
  mimeType: string;
  uploadedAt: Date;
}

export enum DocumentType {
  TIMESHEET = 'timesheet',
  PAYSTUB = 'paystub',
  OFFER_LETTER = 'offer_letter',
  EAD = 'ead',
  OTHER = 'other'
}

// Timesheet related types
export interface Timesheet {
  id: string;
  employmentId: string;
  employment: Employment;
  weekStarting: Date;
  weekEnding: Date;
  totalHours: number;
  status: TimesheetStatus;
  submittedAt?: Date;
  approvedAt?: Date;
  approvedBy?: string;
  notes?: string;
  createdAt: Date;
  updatedAt: Date;
}

export enum TimesheetStatus {
  DRAFT = 'draft',
  SUBMITTED = 'submitted',
  APPROVED = 'approved',
  REJECTED = 'rejected'
}

export interface TimesheetEntry {
  id: string;
  timesheetId: string;
  date: Date;
  hoursWorked: number;
  description?: string;
}

// EAD related types
export interface EAD {
  id: string;
  userId: string;
  documentNumber: string;
  issueDate: Date;
  expirationDate: Date;
  status: EADStatus;
  documentUrl?: string;
  createdAt: Date;
  updatedAt: Date;
}

export enum EADStatus {
  ACTIVE = 'active',
  EXPIRED = 'expired',
  RENEWED = 'renewed',
  REVOKED = 'revoked'
}

// API Response types
export interface ApiResponse<T> {
  data: T;
  message?: string;
  success: boolean;
}

export interface PaginatedResponse<T> {
  data: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
}

// Form types
export interface LoginForm {
  email: string;
  password: string;
}

export interface RegisterForm {
  email: string;
  password: string;
  confirmPassword: string;
  firstName: string;
  lastName: string;
}

export interface EmploymentForm {
  employerName: string;
  employerAddress: string;
  employerPhone?: string;
  employerEmail?: string;
  position: string;
  startDate: Date;
  endDate?: Date;
  isCurrent: boolean;
}

export interface TimesheetForm {
  employmentId: string;
  weekStarting: Date;
  weekEnding: Date;
  entries: TimesheetEntryForm[];
  notes?: string;
}

export interface TimesheetEntryForm {
  date: Date;
  hoursWorked: number;
  description?: string;
}
