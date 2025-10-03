import { ApiResponse, User, Employment, Timesheet, EAD, Employer } from '@/types';

const API_BASE_URL = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5000/api';

class ApiService {
  private baseUrl: string;

  constructor(baseUrl: string = API_BASE_URL) {
    this.baseUrl = baseUrl;
  }

  private async request<T>(
    endpoint: string,
    options: RequestInit = {}
  ): Promise<ApiResponse<T>> {
    const url = `${this.baseUrl}${endpoint}`;
    
    const defaultHeaders: Record<string, string> = {
      'Content-Type': 'application/json',
    };

    const token = this.getAuthToken();
    if (token) {
      defaultHeaders['Authorization'] = `Bearer ${token}`;
    }

    const config: RequestInit = {
      ...options,
      headers: {
        ...defaultHeaders,
        ...options.headers,
      },
    };

    try {
      const response = await fetch(url, config);
      
      if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`);
      }

      const data = await response.json();
      return data;
    } catch (error) {
      console.error('API request failed:', error);
      throw error;
    }
  }

  private getAuthToken(): string | null {
    if (typeof window !== 'undefined') {
      return localStorage.getItem('authToken');
    }
    return null;
  }

  private setAuthToken(token: string): void {
    if (typeof window !== 'undefined') {
      localStorage.setItem('authToken', token);
    }
  }

  private removeAuthToken(): void {
    if (typeof window !== 'undefined') {
      localStorage.removeItem('authToken');
    }
  }

  // Auth endpoints
  async login(email: string, password: string): Promise<ApiResponse<{ user: User; token: string }>> {
    const response = await this.request<{ user: User; token: string }>('/auth/login', {
      method: 'POST',
      body: JSON.stringify({ email, password }),
    });

    if (response.success && response.data.token) {
      this.setAuthToken(response.data.token);
    }

    return response;
  }

  async register(userData: {
    email: string;
    password: string;
    firstName: string;
    lastName: string;
  }): Promise<ApiResponse<{ user: User; token: string }>> {
    const response = await this.request<{ user: User; token: string }>('/auth/register', {
      method: 'POST',
      body: JSON.stringify(userData),
    });

    if (response.success && response.data.token) {
      this.setAuthToken(response.data.token);
    }

    return response;
  }

  async logout(): Promise<void> {
    this.removeAuthToken();
  }

  async getCurrentUser(): Promise<ApiResponse<User>> {
    return this.request<User>('/auth/me');
  }

  // Employment endpoints
  async getEmployments(): Promise<ApiResponse<Employment[]>> {
    return this.request<Employment[]>('/employments');
  }

  async getEmployment(id: string): Promise<ApiResponse<Employment>> {
    return this.request<Employment>(`/employments/${id}`);
  }

  async createEmployment(employmentData: Record<string, unknown>): Promise<ApiResponse<Employment>> {
    return this.request<Employment>('/employments', {
      method: 'POST',
      body: JSON.stringify(employmentData),
    });
  }

  async updateEmployment(id: string, employmentData: Record<string, unknown>): Promise<ApiResponse<Employment>> {
    return this.request<Employment>(`/employments/${id}`, {
      method: 'PUT',
      body: JSON.stringify(employmentData),
    });
  }

  async deleteEmployment(id: string): Promise<ApiResponse<void>> {
    return this.request<void>(`/employments/${id}`, {
      method: 'DELETE',
    });
  }

  // Employer endpoints
  async getEmployers(): Promise<ApiResponse<Employer[]>> {
    return this.request<Employer[]>('/employers');
  }

  async createEmployer(employerData: Record<string, unknown>): Promise<ApiResponse<Employer>> {
    return this.request<Employer>('/employers', {
      method: 'POST',
      body: JSON.stringify(employerData),
    });
  }

  // Timesheet endpoints
  async getTimesheets(): Promise<ApiResponse<Timesheet[]>> {
    return this.request<Timesheet[]>('/timesheets');
  }

  async getTimesheet(id: string): Promise<ApiResponse<Timesheet>> {
    return this.request<Timesheet>(`/timesheets/${id}`);
  }

  async createTimesheet(timesheetData: Record<string, unknown>): Promise<ApiResponse<Timesheet>> {
    return this.request<Timesheet>('/timesheets', {
      method: 'POST',
      body: JSON.stringify(timesheetData),
    });
  }

  async updateTimesheet(id: string, timesheetData: Record<string, unknown>): Promise<ApiResponse<Timesheet>> {
    return this.request<Timesheet>(`/timesheets/${id}`, {
      method: 'PUT',
      body: JSON.stringify(timesheetData),
    });
  }

  async submitTimesheet(id: string): Promise<ApiResponse<Timesheet>> {
    return this.request<Timesheet>(`/timesheets/${id}/submit`, {
      method: 'POST',
    });
  }

  // EAD endpoints
  async getEADs(): Promise<ApiResponse<EAD[]>> {
    return this.request<EAD[]>('/eads');
  }

  async createEAD(eadData: Record<string, unknown>): Promise<ApiResponse<EAD>> {
    return this.request<EAD>('/eads', {
      method: 'POST',
      body: JSON.stringify(eadData),
    });
  }

  async updateEAD(id: string, eadData: Record<string, unknown>): Promise<ApiResponse<EAD>> {
    return this.request<EAD>(`/eads/${id}`, {
      method: 'PUT',
      body: JSON.stringify(eadData),
    });
  }

  // Document endpoints
  async uploadDocument(file: File, employmentId: string, type: string): Promise<ApiResponse<Record<string, unknown>>> {
    const formData = new FormData();
    formData.append('file', file);
    formData.append('employmentId', employmentId);
    formData.append('type', type);

    return this.request<Record<string, unknown>>('/documents/upload', {
      method: 'POST',
      body: formData,
      headers: {
        // Don't set Content-Type, let the browser set it with boundary
      },
    });
  }

  async getDocuments(employmentId: string): Promise<ApiResponse<Record<string, unknown>[]>> {
    return this.request<Record<string, unknown>[]>(`/documents?employmentId=${employmentId}`);
  }

  async deleteDocument(id: string): Promise<ApiResponse<void>> {
    return this.request<void>(`/documents/${id}`, {
      method: 'DELETE',
    });
  }
}

export const apiService = new ApiService();
export default apiService;
