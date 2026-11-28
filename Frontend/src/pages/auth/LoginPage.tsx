import { zodResolver } from '@hookform/resolvers/zod';
import { AlertCircle, Eye, EyeOff, Lock, Mail } from 'lucide-react';
import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { Link, useLocation, useNavigate } from 'react-router-dom';
import { toast } from 'sonner';
import { authApi } from '@/api/endpoints';
import { BrandLogo } from '@/components/common/BrandLogo';
import { loginSchema, type LoginFormValues } from '@/schemas/validation';
import { useAuthStore } from '@/stores/authStore';
import { useTranslation } from '@/stores/languageStore';
import { extractApiErrorMessage } from '@/utils/format';

export function LoginPage() {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const location = useLocation();
  const setSession = useAuthStore((s) => s.setSession);
  const setUser = useAuthStore((s) => s.setUser);
  const sessionExpired = useAuthStore((s) => s.sessionExpired);
  const clearSessionExpired = useAuthStore((s) => s.clearSessionExpired);

  const [showPassword, setShowPassword] = useState(false);
  const [serverError, setServerError] = useState<string | null>(null);

  const from = (location.state as { from?: string } | null)?.from;

  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<LoginFormValues>({
    resolver: zodResolver(loginSchema),
  });

  const onSubmit = async (values: LoginFormValues) => {
    setServerError(null);
    clearSessionExpired();
    try {
      const auth = await authApi.login(values);
      setSession({
        accessToken: auth.accessToken,
        expiresAt: auth.expiresAt,
        userId: auth.userId,
        fullName: auth.fullName,
        email: auth.email,
        role: auth.role,
      });

      // Fetch authoritative current user profile (includes exact CreatedAt & IsActive)
      try {
        const me = await authApi.me();
        setUser(me);
      } catch {
        // Fallback to login payload if profile fetch fails transiently
      }

      toast.success(`${auth.fullName} — xoş gəlmisiniz!`);
      if (auth.role === 'Admin') {
        navigate('/admin', { replace: true });
      } else {
        navigate(from && !from.startsWith('/admin') ? from : '/menu', { replace: true });
      }
    } catch (error) {
      setServerError(extractApiErrorMessage(error));
    }
  };

  return (
    <div className="grid min-h-screen grid-cols-1 bg-[#FFF8ED] lg:grid-cols-2">
      {/* Editorial photography side */}
      <div className="relative hidden overflow-hidden bg-[#191919] lg:block">
        <img
          src="/images/auth-kitchen.jpg"
          alt="QuickBite Kitchen"
          className="h-full w-full object-cover opacity-85"
        />
        <div className="absolute inset-0 bg-gradient-to-t from-[#191919]/90 via-[#191919]/30 to-transparent" />
        <div className="absolute bottom-12 left-10 right-10 text-white">
          <BrandLogo inverted size="lg" />
          <h2 className="mt-4 text-3xl font-extrabold leading-tight">{t.hero.title}</h2>
          <p className="mt-2 max-w-md text-sm text-neutral-300">{t.hero.subtitle}</p>
        </div>
      </div>

      {/* Auth Form Side */}
      <div className="flex flex-col justify-center px-6 py-12 sm:px-12 lg:px-16">
        <div className="mx-auto w-full max-w-md">
          <div className="mb-8 lg:hidden">
            <Link to="/">
              <BrandLogo />
            </Link>
          </div>

          <h1 className="text-3xl font-extrabold text-[#191919]">{t.auth.loginTitle}</h1>
          <p className="mt-2 text-sm text-[#777777]">{t.auth.loginSubtitle}</p>

          {sessionExpired && (
            <div
              role="alert"
              className="mt-5 flex items-start gap-2.5 rounded-xl border border-[#FFC83D] bg-[#FFC83D]/20 p-3.5 text-sm text-[#191919]"
            >
              <AlertCircle className="mt-0.5 h-4 w-4 shrink-0 text-[#FF5C00]" />
              <span>{t.auth.sessionExpiredBanner}</span>
            </div>
          )}

          {serverError && (
            <div
              role="alert"
              className="mt-5 flex items-start gap-2.5 rounded-xl border border-[#DC2626]/30 bg-[#DC2626]/10 p-3.5 text-sm font-medium text-[#DC2626]"
            >
              <AlertCircle className="mt-0.5 h-4 w-4 shrink-0" />
              <span>{serverError}</span>
            </div>
          )}

          <form onSubmit={handleSubmit(onSubmit)} className="mt-6 space-y-4" noValidate>
            <div>
              <label htmlFor="login-email" className="mb-1.5 block text-sm font-semibold text-[#191919]">
                {t.auth.email}
              </label>
              <div className="relative">
                <Mail className="pointer-events-none absolute left-3.5 top-3.5 h-4 w-4 text-[#777777]" />
                <input
                  id="login-email"
                  type="email"
                  autoComplete="email"
                  {...register('email')}
                  className="w-full rounded-xl border border-[#191919]/15 bg-white py-3 pl-10 pr-4 text-sm text-[#191919] focus:border-[#FF5C00] focus:outline-none"
                  placeholder="name@example.com"
                />
              </div>
              {errors.email && <p className="mt-1 text-xs font-medium text-[#DC2626]">{errors.email.message}</p>}
            </div>

            <div>
              <label htmlFor="login-password" className="mb-1.5 block text-sm font-semibold text-[#191919]">
                {t.auth.password}
              </label>
              <div className="relative">
                <Lock className="pointer-events-none absolute left-3.5 top-3.5 h-4 w-4 text-[#777777]" />
                <input
                  id="login-password"
                  type={showPassword ? 'text' : 'password'}
                  autoComplete="current-password"
                  {...register('password')}
                  className="w-full rounded-xl border border-[#191919]/15 bg-white py-3 pl-10 pr-11 text-sm text-[#191919] focus:border-[#FF5C00] focus:outline-none"
                />
                <button
                  type="button"
                  onClick={() => setShowPassword((v) => !v)}
                  aria-label="Toggle password visibility"
                  className="absolute right-3 top-3 text-[#777777] hover:text-[#191919]"
                >
                  {showPassword ? <EyeOff className="h-4 w-4" /> : <Eye className="h-4 w-4" />}
                </button>
              </div>
              {errors.password && (
                <p className="mt-1 text-xs font-medium text-[#DC2626]">{errors.password.message}</p>
              )}
            </div>

            <button
              type="submit"
              disabled={isSubmitting}
              className="mt-2 w-full rounded-xl bg-[#FF5C00] py-3 text-sm font-bold text-white transition hover:bg-[#E04F00] disabled:opacity-60"
            >
              {isSubmitting ? t.auth.signingIn : t.auth.signIn}
            </button>
          </form>

          <p className="mt-5 rounded-xl border border-[#191919]/10 bg-white p-3 text-xs text-[#777777]">
            {t.auth.sessionNotice}
          </p>

          <p className="mt-6 text-center text-sm text-[#777777]">
            {t.auth.noAccount}{' '}
            <Link to="/register" className="font-bold text-[#FF5C00] hover:underline">
              {t.nav.register}
            </Link>
          </p>
        </div>
      </div>
    </div>
  );
}
