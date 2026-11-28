import axios from 'axios';
import { useAuthStore } from '@/stores/authStore';

const apiBaseUrl = (import.meta.env.VITE_API_BASE_URL as string | undefined)?.trim().replace(/\/+$/, '') || '';

export const apiClient = axios.create({
  baseURL: apiBaseUrl,
  headers: {
    'Content-Type': 'application/json',
  },
  timeout: 15000,
});

apiClient.interceptors.request.use((config) => {
  const token = useAuthStore.getState().accessToken;
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

apiClient.interceptors.response.use(
  (response) => response,
  (error) => {
    if (axios.isAxiosError(error) && error.response?.status === 401) {
      const requestUrl = error.config?.url ?? '';
      const isLoginOrRegister =
        requestUrl.includes('/api/auth/login') || requestUrl.includes('/api/auth/register');

      // Only mark session expired if an authenticated user received 401 on a protected request.
      if (!isLoginOrRegister && useAuthStore.getState().accessToken) {
        useAuthStore.getState().markSessionExpired();
      }
    }
    return Promise.reject(error);
  },
);
