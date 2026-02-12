import { Patient, CreatePatientRequest, PagedResult, ProblemDetails } from './types';
import { getAuthHeader } from './auth';

const API_BASE_URL = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5000';

// Default tenant ID for demo purposes - in production this would come from auth
const DEFAULT_TENANT_ID = process.env.NEXT_PUBLIC_TENANT_ID || '00000000-0000-0000-0000-000000000001';

class ApiError extends Error {
  constructor(
    public status: number,
    public problemDetails: ProblemDetails
  ) {
    super(problemDetails.detail || problemDetails.title || 'An error occurred');
    this.name = 'ApiError';
  }
}

async function fetchApi<T>(
  endpoint: string,
  options: RequestInit = {}
): Promise<T> {
  const url = `${API_BASE_URL}${endpoint}`;
  
  const headers: HeadersInit = {
    'Content-Type': 'application/json',
    'X-Tenant-Id': DEFAULT_TENANT_ID,
    ...getAuthHeader(),
    ...options.headers,
  };

  const response = await fetch(url, {
    ...options,
    headers,
  });

  if (!response.ok) {
    let problemDetails: ProblemDetails;
    try {
      problemDetails = await response.json();
    } catch {
      problemDetails = {
        title: 'Error',
        detail: `HTTP ${response.status}: ${response.statusText}`,
        status: response.status,
      };
    }
    throw new ApiError(response.status, problemDetails);
  }

  // Handle 204 No Content
  if (response.status === 204) {
    return undefined as T;
  }

  return response.json();
}

export const patientApi = {
  /**
   * Get all patients with pagination and optional branch filter
   */
  async getAll(
    page: number = 1,
    pageSize: number = 10,
    branchId?: string
  ): Promise<PagedResult<Patient>> {
    let endpoint = `/api/patients?page=${page}&pageSize=${pageSize}`;
    if (branchId) {
      endpoint += `&branchId=${branchId}`;
    }
    return fetchApi<PagedResult<Patient>>(endpoint);
  },

  /**
   * Get a patient by ID
   */
  async getById(id: string): Promise<Patient> {
    return fetchApi<Patient>(`/api/patients/${id}`);
  },

  /**
   * Create a new patient
   */
  async create(data: CreatePatientRequest): Promise<Patient> {
    return fetchApi<Patient>('/api/patients', {
      method: 'POST',
      body: JSON.stringify(data),
    });
  },

  /**
   * Update an existing patient
   */
  async update(id: string, data: CreatePatientRequest): Promise<Patient> {
    return fetchApi<Patient>(`/api/patients/${id}`, {
      method: 'PUT',
      body: JSON.stringify(data),
    });
  },

  /**
   * Delete a patient
   */
  async delete(id: string): Promise<void> {
    return fetchApi<void>(`/api/patients/${id}`, {
      method: 'DELETE',
    });
  },
};

export { ApiError };
