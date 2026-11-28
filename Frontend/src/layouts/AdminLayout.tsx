import {
  BarChart3,
  FolderKanban,
  LayoutDashboard,
  LogOut,
  Menu as MenuIcon,
  Package,
  ReceiptText,
  Salad,
  Settings,
  Store,
  X,
} from 'lucide-react';
import { useState } from 'react';
import { Link, NavLink, Outlet, useNavigate } from 'react-router-dom';
import { BrandLogo } from '@/components/common/BrandLogo';
import type { Language } from '@/i18n/translations';
import { useAuthStore } from '@/stores/authStore';
import { useTranslation } from '@/stores/languageStore';

export function AdminLayout() {
  const { t, language, setLanguage } = useTranslation();
  const user = useAuthStore((s) => s.user);
  const logout = useAuthStore((s) => s.logout);
  const navigate = useNavigate();
  const [sidebarOpen, setSidebarOpen] = useState(false);

  const navItems = [
    { to: '/admin', end: true, label: t.admin.dashboard, icon: LayoutDashboard },
    { to: '/admin/orders', end: false, label: t.admin.orders, icon: ReceiptText },
    { to: '/admin/categories', end: false, label: t.admin.categories, icon: FolderKanban },
    { to: '/admin/products', end: false, label: t.admin.products, icon: Package },
    { to: '/admin/ingredients', end: false, label: t.admin.ingredients, icon: Salad },
    { to: '/admin/reports', end: false, label: t.admin.reports, icon: BarChart3 },
    { to: '/admin/account', end: false, label: t.admin.account, icon: Settings },
  ];

  const renderNav = (onSelect?: () => void) => (
    <div className="flex h-full flex-col bg-[#191919] text-white">
      <div className="flex h-16 items-center justify-between border-b border-white/10 px-5">
        <Link to="/admin" onClick={onSelect}>
          <BrandLogo inverted size="sm" />
        </Link>
        {onSelect && (
          <button
            type="button"
            onClick={onSelect}
            aria-label={t.common.close}
            className="rounded-lg p-1.5 text-neutral-400 hover:bg-white/10 hover:text-white lg:hidden"
          >
            <X className="h-5 w-5" />
          </button>
        )}
      </div>

      <nav className="flex-1 space-y-1 overflow-y-auto px-3 py-4" aria-label="Admin sidebar">
        {navItems.map((item) => {
          const Icon = item.icon;
          return (
            <NavLink
              key={item.to}
              to={item.to}
              end={item.end}
              onClick={onSelect}
              className={({ isActive }) =>
                `flex items-center gap-3 rounded-xl px-3.5 py-2.5 text-sm font-semibold transition ${
                  isActive
                    ? 'bg-[#FF5C00] text-white'
                    : 'text-neutral-300 hover:bg-white/10 hover:text-white'
                }`
              }
            >
              <Icon className="h-4 w-4 shrink-0" />
              {item.label}
            </NavLink>
          );
        })}
      </nav>

      <div className="border-t border-white/10 p-3 space-y-1.5">
        <Link
          to="/"
          onClick={onSelect}
          className="flex items-center gap-2.5 rounded-xl px-3.5 py-2 text-xs font-semibold text-neutral-300 transition hover:bg-white/10 hover:text-white"
        >
          <Store className="h-4 w-4 text-[#FFC83D]" />
          {t.admin.backToStore}
        </Link>
        <button
          type="button"
          onClick={() => {
            logout();
            navigate('/login');
          }}
          className="flex w-full items-center gap-2.5 rounded-xl px-3.5 py-2 text-xs font-semibold text-red-400 transition hover:bg-red-500/15"
        >
          <LogOut className="h-4 w-4" />
          {t.nav.logout}
        </button>
      </div>
    </div>
  );

  return (
    <div className="flex min-h-screen bg-[#FFF8ED] text-[#191919]">
      {/* Desktop Sidebar */}
      <aside className="hidden w-64 shrink-0 lg:block">{renderNav()}</aside>

      {/* Mobile Sidebar Overlay */}
      {sidebarOpen && (
        <div className="fixed inset-0 z-50 flex lg:hidden">
          <div className="fixed inset-0 bg-black/50" onClick={() => setSidebarOpen(false)} />
          <aside className="relative z-10 w-64">{renderNav(() => setSidebarOpen(false))}</aside>
        </div>
      )}

      {/* Main Content */}
      <div className="flex min-w-0 flex-1 flex-col">
        <header className="sticky top-0 z-30 flex h-16 items-center justify-between border-b border-[#191919]/10 bg-white px-4 sm:px-6">
          <div className="flex items-center gap-3">
            <button
              type="button"
              onClick={() => setSidebarOpen(true)}
              aria-label="Open admin menu"
              className="inline-flex h-10 w-10 items-center justify-center rounded-xl border border-[#191919]/12 lg:hidden"
            >
              <MenuIcon className="h-5 w-5" />
            </button>
            <span className="text-sm font-bold text-[#777777]">QuickBite Admin</span>
          </div>

          <div className="flex items-center gap-3">
            <select
              aria-label="Language"
              value={language}
              onChange={(e) => setLanguage(e.target.value as Language)}
              className="rounded-xl border border-[#191919]/12 bg-[#FFF8ED] px-2.5 py-1.5 text-xs font-bold uppercase text-[#191919]"
            >
              <option value="az">AZ</option>
              <option value="en">EN</option>
              <option value="tr">TR</option>
            </select>
            <div className="hidden text-right sm:block">
              <p className="text-xs font-bold text-[#191919]">{user?.fullName}</p>
              <p className="text-[11px] text-[#777777]">{user?.email}</p>
            </div>
          </div>
        </header>

        <main className="flex-1 p-4 sm:p-6 lg:p-8">
          <Outlet />
        </main>
      </div>
    </div>
  );
}
