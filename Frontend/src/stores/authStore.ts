import { create } from 'zustand';
import type { UserResponse, UserRole } from '@/types/api';

interface AuthState {
  /**
   * Stored strictly in memory (never persisted to localStorage/sessionStorage)
   * per QuickBite security requirements. Reloading the page requires signing in again.
   */
  accessToken: string | null;
  expiresAt: string | null;
  user: UserResponse | null;
  sessionExpired: boolean;
  setSession: (payload: {
    accessToken: string;
    expiresAt: string;
    userId: string;
    fullName: string;
    email: string;
    role: UserRole;
  }) => void;
  setUser: (user: UserResponse) => void;
  logout: () => void;
  markSessionExpired: () => void;
  clearSessionExpired: () => void;
}

export const useAuthStore = create<AuthState>((set) => ({
  accessToken: null,
  expiresAt: null,
  user: null,
  sessionExpired: false,

  setSession: ({ accessToken, expiresAt, userId, fullName, email, role }) =>
    set({
      accessToken,
      expiresAt,
      sessionExpired: false,
      user: {
        id: userId,
        fullName,
        email,
        role,
        isActive: true,
        createdAt: new Date().toISOString(),
      },
    }),

  setUser: (user) => set({ user }),

  logout: () =>
    set({
      accessToken: null,
      expiresAt: null,
      user: null,
      sessionExpired: false,
    }),

  markSessionExpired: () =>
    set({
      accessToken: null,
      expiresAt: null,
      user: null,
      sessionExpired: true,
    }),

  clearSessionExpired: () => set({ sessionExpired: false }),
}));
