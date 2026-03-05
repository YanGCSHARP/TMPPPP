"use client";

import Link from "next/link";
import { useAuth } from "@/lib/auth-context";
import { useCart } from "@/lib/cart-context";
import { useRouter } from "next/navigation";
import { UserRole } from "@/lib/types";
import { useTheme } from "@/lib/theme-context";

export default function Header() {
  const { user, isAuthenticated, logout } = useAuth();
  const { totalItems } = useCart();
  const router = useRouter();
  const { theme, toggleTheme } = useTheme();
  const isAdmin = user?.role === UserRole.Admin;

  function handleLogout() {
    logout();
    router.push("/auth/login");
  }

  return (
    <header className="bg-white dark:bg-gray-900 shadow-sm dark:border-b dark:border-gray-700 sticky top-0 z-50">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <div className="flex items-center justify-between h-16">
          {/* Logo */}
          <Link href="/" className="flex items-center gap-2">
            <span className="text-2xl">🏨</span>
            <span className="text-xl font-bold text-primary-700 dark:text-indigo-400">MyHotel</span>
          </Link>

          {/* Nav */}
          <nav className="flex items-center gap-5 text-sm font-medium">
            <Link href="/hotels" className="text-gray-600 hover:text-primary-600 transition-colors">
              Hotels
            </Link>

            {isAuthenticated && (
              <>
                <Link href="/bookings" className="text-gray-600 hover:text-primary-600 transition-colors">
                  My Bookings
                </Link>
                <Link href="/cart" className="relative text-gray-600 hover:text-primary-600 transition-colors">
                  Cart
                  {totalItems > 0 && (
                    <span className="absolute -top-2 -right-3 bg-primary-600 text-white text-[10px] font-bold rounded-full w-4 h-4 flex items-center justify-center">
                      {totalItems}
                    </span>
                  )}
                </Link>
                <Link href="/profile" className="text-gray-600 hover:text-primary-600 transition-colors">
                  Profile
                </Link>
                {isAdmin && (
                  <Link href="/admin" className="text-indigo-600 hover:text-indigo-700 font-semibold transition-colors">
                    Admin ⚙️
                  </Link>
                )}
              </>
            )}

            {isAuthenticated ? (
              <div className="flex items-center gap-4">
                <span className="text-gray-500 text-xs">{user?.username}</span>
                <button
                  onClick={handleLogout}
                  className="px-3 py-1.5 text-sm bg-gray-100 hover:bg-gray-200 rounded-md transition-colors"
                >
                  Logout
                </button>
                <button
                  onClick={toggleTheme}
                  className="px-3 py-1.5 text-sm bg-gray-100 hover:bg-gray-200 rounded-md transition-colors"
                  title="Toggle light/dark theme"
                >
                  {theme === "light" ? "🌙 Dark" : "☀️ Light"}
                </button>
              </div>
            ) : (
              <Link
                href="/auth/login"
                className="px-4 py-1.5 bg-primary-600 text-white rounded-md hover:bg-primary-700 transition-colors"
              >
                Login
              </Link>
            )}
          </nav>
        </div>
      </div>
    </header>
  );
}
