import axios from 'axios';
import type { ProblemDetails } from '@/types/api';

export function formatMoney(amount: number, currency = 'AZN'): string {
  const safe = Number.isFinite(amount) ? amount : 0;
  return `${safe.toFixed(2)} ${currency}`;
}

export function formatDateTime(isoUtc: string, locale = 'az-AZ'): string {
  const date = new Date(isoUtc);
  if (Number.isNaN(date.getTime())) {
    return isoUtc;
  }
  return new Intl.DateTimeFormat(locale, {
    year: 'numeric',
    month: 'short',
    day: '2-digit',
    hour: '2-digit',
    minute: '2-digit',
  }).format(date);
}

export function extractApiErrorMessage(error: unknown, fallback = 'Gözlənilməz xəta baş verdi.'): string {
  if (axios.isAxiosError(error)) {
    const data = error.response?.data as ProblemDetails | undefined;
    if (data?.errors && typeof data.errors === 'object') {
      const firstMessages = Object.values(data.errors).flat().filter(Boolean);
      if (firstMessages.length > 0) {
        return firstMessages.join(' ');
      }
    }
    if (data?.detail && typeof data.detail === 'string') {
      return data.detail;
    }
    if (data?.title && typeof data.title === 'string') {
      return data.title;
    }
    if (error.code === 'ERR_NETWORK' || !error.response) {
      return 'Serverlə əlaqə yaradıla bilmədi. Zəhmət olmasa backend API-nin işlədiyini yoxlayın.';
    }
    if (error.response.status === 429) {
      return 'Çox sayda sorğu göndərildi. Zəhmət olmasa bir qədər sonra yenidən cəhd edin.';
    }
    if (error.response.status === 401) {
      return 'Sessiya etibarsızdır və ya vaxtı bitib. Zəhmət olmasa yenidən daxil olun.';
    }
    if (error.response.status === 403) {
      return 'Bu əməliyyat üçün icazəniz yoxdur.';
    }
  }

  if (error instanceof Error && error.message) {
    return error.message;
  }

  return fallback;
}

/**
 * Local-only food photograph resolver matching actual backend product/category names
 * without modifying the backend database schema. Always falls back to a bundled local asset.
 */
export function resolveProductImage(productName: string, categoryName?: string): string {
  const combined = `${productName} ${categoryName ?? ''}`.toLowerCase();

  if (combined.includes('chicken') && combined.includes('burger')) {
    return '/images/chicken-burger.jpg';
  }
  if (combined.includes('double')) {
    return '/images/hero-burger.jpg';
  }
  if (combined.includes('burger') || combined.includes('cheeseburger')) {
    return '/images/cheeseburger.jpg';
  }
  if (combined.includes('fries') || combined.includes('nugget') || combined.includes('snack') || combined.includes('kartof')) {
    return '/images/fries-snacks.jpg';
  }
  if (combined.includes('cola') || combined.includes('fanta') || combined.includes('drink') || combined.includes('içki') || combined.includes('soda')) {
    return '/images/drinks.jpg';
  }
  if (combined.includes('ice cream') || combined.includes('cake') || combined.includes('dessert') || combined.includes('donut') || combined.includes('şirniyyat')) {
    return '/images/desserts.jpg';
  }

  return '/images/cheeseburger.jpg';
}

export function utf8ByteLength(value: string): number {
  return new TextEncoder().encode(value).length;
}
