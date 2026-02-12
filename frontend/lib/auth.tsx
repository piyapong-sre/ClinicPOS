'use client';

import { createContext, useContext, useEffect, useState, ReactNode } from 'react';
import { AuthUser, LoginRequest, LoginResponse, ProblemDetails } from './types';

const API_BASE_URL = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5000';

interface AuthContextType {
  user: AuthUser | null;
  token: string | null;
  isLoading: boolean;
  isAuthenticated: boolean;
  login: (credentials: LoginRequest) => Promise<void>;
  logout: () => void;
  hasPermission: (permission: string) => boolean;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

const AUTH_STORAGE_KEY = 'clinic_auth';

interface StoredAuth {
  token: string;
  user: AuthUser;
  expiresAt: string;
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<AuthUser | null>(null);
  const [token, setToken] = useState<string | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  // Load auth from localStorage on mount
  useEffect(() => {
    const stored = localStorage.getItem(AUTH_STORAGE_KEY);
    if (stored) {
      try {
        const auth: StoredAuth = JSON.parse(stored);
        const expiresAt = new Date(auth.expiresAt);
        
        if (expiresAt > new Date()) {
          setToken(auth.token);
          setUser(auth.user);
        } else {
          localStorage.removeItem(AUTH_STORAGE_KEY);
        }
      } catch {
        localStorage.removeItem(AUTH_STORAGE_KEY);
      }
    }
    setIsLoading(false);
  }, []);

  const login = async (credentials: LoginRequest): Promise<void> => {
    const response = await fetch(`${API_BASE_URL}/api/auth/login`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify(credentials),
    });

    if (!response.ok) {
      let problemDetails: ProblemDetails;
      try {
        problemDetails = await response.json();
      } catch {
        problemDetails = {
          title: 'Login failed',
          detail: 'Invalid username or password',
          status: response.status,
        };
      }
      throw new Error(problemDetails.detail || problemDetails.title || 'Login failed');
    }

    const data: LoginResponse = await response.json();
    
    // Store in state
    setToken(data.token);
    setUser(data.user);

    // Persist to localStorage
    const storedAuth: StoredAuth = {
      token: data.token,
      user: data.user,
      expiresAt: data.expiresAt,
    };
    localStorage.setItem(AUTH_STORAGE_KEY, JSON.stringify(storedAuth));
  };

  const logout = () => {
    setToken(null);
    setUser(null);
    localStorage.removeItem(AUTH_STORAGE_KEY);
  };

  const hasPermission = (permission: string): boolean => {
    if (!user) return false;
    return user.permissions.includes(permission);
  };

  return (
    <AuthContext.Provider
      value={{
        user,
        token,
        isLoading,
        isAuthenticated: !!token && !!user,
        login,
        logout,
        hasPermission,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const context = useContext(AuthContext);
  if (context === undefined) {
    throw new Error('useAuth must be used within an AuthProvider');
  }
  return context;
}

// Helper to get auth header
export function getAuthHeader(): HeadersInit {
  const stored = localStorage.getItem(AUTH_STORAGE_KEY);
  if (stored) {
    try {
      const auth: StoredAuth = JSON.parse(stored);
      return { Authorization: `Bearer ${auth.token}` };
    } catch {
      return {};
    }
  }
  return {};
}
