import {
  ChevronDown,
  Globe,
  Home,
  LayoutDashboard,
  LogOut,
  Menu as MenuIcon,
  ReceiptText,
  ShoppingBag,
  User as UserIcon,
  UtensilsCrossed,
  X,
} from 'lucide-react';
import { useState } from 'react';
import { Link, NavLink, Outlet, useNavigate } from 'react-router-dom';
import { BrandLogo } from '@/components/common/BrandLogo';
import { CartDrawer } from '@/components/customer/CartDrawer';
import type { Language } from '@/i18n/translations';
import { useAuthStore } from '@/stores/authStore';
import { useCartStore } from '@/stores/cartStore';
import { useTranslation } from '@/stores/languageStore';

export function CustomerLayout() {
  const { t, language, setLanguage } = useTranslation();
  const navigate = useNavigate();
  const user = useAuthStore((s) => s.user);
  const logout = useAuthStore((s) => s.logout);
  const cartItems = useCartStore((s) => s.items);
  const openDrawer = useCartStore((s) => s.openDrawer);

  const [mobileMenuOpen, setMobileMenuOpen] = useState(false);
  const [profileMenuOpen, setProfileMenuOpen] = useState(false);

  const totalCartCount = cartItems.reduce((sum, item) => sum + item.quantity, 0);

  const navLinkClass = ({ isActive }: { isActive: boolean }) =>
    `text-sm font-semibold transition ${
      isActive ? 'text-[#FF5C00]' : 'text-[#191919] hover:text-[#FF5C00]'
    }`;

  return (
    <div className="flex min-h-screen flex-col bg-[#FFF8ED] text-[#191919]">
      {/* Sticky Top Navbar */}
      <header className="sticky top-0 z-40 border-b border-[#191919]/10 bg-white/95 backdrop-blur-sm">
        <div className="mx-auto flex h-16 max-w-7xl items-center justify-between gap-4 px-4 sm:px-6 lg:px-8">
          <Link to="/" aria-label="QuickBite Home">
            <BrandLogo />
          </Link>

          <nav className="hidden items-center gap-7 md:flex" aria-label="Main navigation">
            <NavLink to="/" end className={navLinkClass}>
              {t.nav.home}
            </NavLink>
            <NavLink to="/menu" className={navLinkClass}>
              {t.nav.menu}
            </NavLink>
            {user?.role === 'Customer' && (
              <NavLink to="/orders" className={navLinkClass}>
                {t.nav.orders}
              </NavLink>
            )}
            <NavLink to="/about" className={navLinkClass}>
              {t.nav.about}
            </NavLink>
          </nav>

          <div className="flex items-center gap-2 sm:gap-3">
            {/* Language selector */}
            <div className="inline-flex items-center rounded-xl border border-[#191919]/12 bg-[#FFF8ED] px-2 py-1">
              <Globe className="mr-1 h-3.5 w-3.5 text-[#777777]" aria-hidden="true" />
              <select
                aria-label="Language"
                value={language}
                onChange={(e) => setLanguage(e.target.value as Language)}
                className="bg-transparent text-xs font-bold uppercase text-[#191919] focus:outline-none"
              >
                <option value="az">AZ</option>
                <option value="en">EN</option>
                <option value="tr">TR</option>
              </select>
            </div>

            {/* Cart button */}
            <button
              type="button"
              onClick={openDrawer}
              aria-label={t.nav.cart}
              className="relative inline-flex h-10 w-10 items-center justify-center rounded-xl border border-[#191919]/12 bg-white text-[#191919] transition hover:border-[#FF5C00] hover:text-[#FF5C00]"
            >
              <ShoppingBag className="h-5 w-5" />
              {totalCartCount > 0 && (
                <span className="absolute -right-1.5 -top-1.5 flex h-5 min-w-[1.25rem] items-center justify-center rounded-full bg-[#FF5C00] px-1 text-[11px] font-bold text-white">
                  {totalCartCount}
                </span>
              )}
            </button>

            {/* Auth / User dropdown */}
            {!user ? (
              <Link
                to="/login"
                className="hidden rounded-xl bg-[#FF5C00] px-4 py-2 text-sm font-bold text-white transition hover:bg-[#E04F00] sm:inline-flex"
              >
                {t.nav.login}
              </Link>
            ) : (
              <div className="relative">
                <button
                  type="button"
                  onClick={() => setProfileMenuOpen((v) => !v)}
                  className="inline-flex items-center gap-2 rounded-xl border border-[#191919]/12 bg-white px-3 py-2 text-sm font-semibold text-[#191919] transition hover:border-[#FF5C00]"
                >
                  <span className="flex h-6 w-6 items-center justify-center rounded-lg bg-[#FF5C00]/15 text-xs font-bold text-[#FF5C00]">
                    {user.fullName.charAt(0).toUpperCase()}
                  </span>
                  <span className="hidden max-w-[120px] truncate sm:inline">{user.fullName}</span>
                  <ChevronDown className="h-4 w-4 text-[#777777]" />
                </button>

                {profileMenuOpen && (
                  <div
                    className="absolute right-0 mt-2 w-56 rounded-2xl border border-[#191919]/10 bg-white p-1.5 shadow-xl"
                    onMouseLeave={() => setProfileMenuOpen(false)}
                  >
                    <div className="border-b border-[#191919]/10 px-3 py-2">
                      <p className="truncate text-sm font-bold text-[#191919]">{user.fullName}</p>
                      <p className="truncate text-xs text-[#777777]">{user.email}</p>
                    </div>
                    {user.role === 'Admin' ? (
                      <Link
                        to="/admin"
                        onClick={() => setProfileMenuOpen(false)}
                        className="mt-1 flex items-center gap-2 rounded-xl px-3 py-2 text-sm font-medium text-[#191919] hover:bg-[#FFF8ED]"
                      >
                        <LayoutDashboard className="h-4 w-4 text-[#FF5C00]" />
                        {t.nav.adminPanel}
                      </Link>
                    ) : (
                      <>
                        <Link
                          to="/profile"
                          onClick={() => setProfileMenuOpen(false)}
                          className="mt-1 flex items-center gap-2 rounded-xl px-3 py-2 text-sm font-medium text-[#191919] hover:bg-[#FFF8ED]"
                        >
                          <UserIcon className="h-4 w-4 text-[#FF5C00]" />
                          {t.nav.profile}
                        </Link>
                        <Link
                          to="/orders"
                          onClick={() => setProfileMenuOpen(false)}
                          className="flex items-center gap-2 rounded-xl px-3 py-2 text-sm font-medium text-[#191919] hover:bg-[#FFF8ED]"
                        >
                          <ReceiptText className="h-4 w-4 text-[#FF5C00]" />
                          {t.nav.orders}
                        </Link>
                      </>
                    )}
                    <button
                      type="button"
                      onClick={() => {
                        setProfileMenuOpen(false);
                        logout();
                        navigate('/');
                      }}
                      className="mt-1 flex w-full items-center gap-2 rounded-xl px-3 py-2 text-sm font-semibold text-[#DC2626] hover:bg-[#DC2626]/10"
                    >
                      <LogOut className="h-4 w-4" />
                      {t.nav.logout}
                    </button>
                  </div>
                )}
              </div>
            )}

            <button
              type="button"
              onClick={() => setMobileMenuOpen((v) => !v)}
              aria-label="Toggle menu"
              className="inline-flex h-10 w-10 items-center justify-center rounded-xl border border-[#191919]/12 md:hidden"
            >
              {mobileMenuOpen ? <X className="h-5 w-5" /> : <MenuIcon className="h-5 w-5" />}
            </button>
          </div>
        </div>

        {mobileMenuOpen && (
          <div className="border-t border-[#191919]/10 bg-white px-4 py-3 md:hidden">
            <div className="flex flex-col gap-2">
              <NavLink to="/" end onClick={() => setMobileMenuOpen(false)} className="rounded-xl px-3 py-2 text-sm font-semibold hover:bg-[#FFF8ED]">
                {t.nav.home}
              </NavLink>
              <NavLink to="/menu" onClick={() => setMobileMenuOpen(false)} className="rounded-xl px-3 py-2 text-sm font-semibold hover:bg-[#FFF8ED]">
                {t.nav.menu}
              </NavLink>
              {user?.role === 'Customer' && (
                <NavLink to="/orders" onClick={() => setMobileMenuOpen(false)} className="rounded-xl px-3 py-2 text-sm font-semibold hover:bg-[#FFF8ED]">
                  {t.nav.orders}
                </NavLink>
              )}
              <NavLink to="/about" onClick={() => setMobileMenuOpen(false)} className="rounded-xl px-3 py-2 text-sm font-semibold hover:bg-[#FFF8ED]">
                {t.nav.about}
              </NavLink>
              {!user && (
                <Link
                  to="/login"
                  onClick={() => setMobileMenuOpen(false)}
                  className="mt-1 rounded-xl bg-[#FF5C00] px-4 py-2.5 text-center text-sm font-bold text-white"
                >
                  {t.nav.login}
                </Link>
              )}
            </div>
          </div>
        )}
      </header>

      {/* Main Content */}
      <main className="flex-1 pb-20 md:pb-0">
        <Outlet />
      </main>

      {/* Editorial Footer */}
      <footer className="border-t border-[#191919]/10 bg-[#191919] text-white">
        <div className="mx-auto grid max-w-7xl grid-cols-1 gap-8 px-4 py-12 sm:px-6 md:grid-cols-3 lg:px-8">
          <div>
            <BrandLogo inverted />
            <p className="mt-3 max-w-xs text-sm text-neutral-400">{t.common.footerTagline}</p>
          </div>
          <div className="flex flex-col gap-2 text-sm">
            <span className="font-bold text-[#FFC83D]">QuickBite</span>
            <Link to="/" className="text-neutral-300 hover:text-white">{t.nav.home}</Link>
            <Link to="/menu" className="text-neutral-300 hover:text-white">{t.nav.menu}</Link>
            <Link to="/about" className="text-neutral-300 hover:text-white">{t.nav.about}</Link>
          </div>
          <div className="flex flex-col gap-2 text-sm text-neutral-300">
            <span className="font-bold text-[#FFC83D]">{t.home.offersTitle}</span>
            <span>• {t.hero.discountPill1}</span>
            <span>• {t.hero.discountPill2}</span>
            <span>• {t.hero.freeDeliveryPill}</span>
          </div>
        </div>
        <div className="border-t border-white/10 py-4 text-center text-xs text-neutral-400">
          © {new Date().getFullYear()} QuickBite. {t.common.rightsReserved}
        </div>
      </footer>

      {/* Mobile Bottom Navigation */}
      <nav
        aria-label="Mobile bottom navigation"
        className="fixed bottom-0 left-0 right-0 z-30 grid grid-cols-4 border-t border-[#191919]/10 bg-white py-2 md:hidden"
      >
        <NavLink
          to="/"
          end
          className={({ isActive }) =>
            `flex flex-col items-center gap-0.5 text-[11px] font-semibold ${isActive ? 'text-[#FF5C00]' : 'text-[#777777]'}`
          }
        >
          <Home className="h-5 w-5" />
          {t.nav.home}
        </NavLink>
        <NavLink
          to="/menu"
          className={({ isActive }) =>
            `flex flex-col items-center gap-0.5 text-[11px] font-semibold ${isActive ? 'text-[#FF5C00]' : 'text-[#777777]'}`
          }
        >
          <UtensilsCrossed className="h-5 w-5" />
          {t.nav.menu}
        </NavLink>
        <button
          type="button"
          onClick={openDrawer}
          className="relative flex flex-col items-center gap-0.5 text-[11px] font-semibold text-[#777777]"
        >
          <ShoppingBag className="h-5 w-5" />
          {t.nav.cart}
          {totalCartCount > 0 && (
            <span className="absolute right-5 top-0 flex h-4 min-w-[1rem] items-center justify-center rounded-full bg-[#FF5C00] px-1 text-[10px] font-bold text-white">
              {totalCartCount}
            </span>
          )}
        </button>
        <NavLink
          to={user ? (user.role === 'Admin' ? '/admin' : '/orders') : '/login'}
          className={({ isActive }) =>
            `flex flex-col items-center gap-0.5 text-[11px] font-semibold ${isActive ? 'text-[#FF5C00]' : 'text-[#777777]'}`
          }
        >
          <UserIcon className="h-5 w-5" />
          {user ? (user.role === 'Admin' ? 'Admin' : t.nav.orders) : t.nav.login}
        </NavLink>
      </nav>

      <CartDrawer />
    </div>
  );
}
