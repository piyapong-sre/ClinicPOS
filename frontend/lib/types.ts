// API Types
export interface Patient {
  id: string;
  tenantId: string;
  firstName: string;
  lastName: string;
  fullName: string;
  phoneNumber: string;
  email?: string;
  dateOfBirth?: string;
  address?: string;
  primaryBranchId?: string;
  createdAt: string;
  updatedAt?: string;
}

export interface CreatePatientRequest {
  firstName: string;
  lastName: string;
  phoneNumber: string;
  email?: string;
  dateOfBirth?: string;
  address?: string;
  primaryBranchId?: string;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface Branch {
  id: string;
  name: string;
}

export interface ProblemDetails {
  type?: string;
  title?: string;
  status?: number;
  detail?: string;
  errors?: Record<string, string[]>;
}

// Auth Types
export interface LoginRequest {
  username: string;
  password: string;
}

export interface UserBranch {
  branchId: string;
  branchName: string;
  isPrimary: boolean;
}

export interface AuthUser {
  id: string;
  tenantId: string;
  username: string;
  email: string;
  firstName?: string;
  lastName?: string;
  role: string;
  permissions: string[];
  branches: UserBranch[];
}

export interface LoginResponse {
  token: string;
  expiresAt: string;
  user: AuthUser;
}
