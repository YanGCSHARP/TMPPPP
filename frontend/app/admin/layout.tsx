"use client";
// PATTERN: Abstract Factory — Admin panel uses DarkThemeFactory

import { ThemeProvider } from "@/lib/ui-factory/ThemeContext";
import Link from "next/link";
import { usePathname } from "next/navigation";

const NAV = [
  { href: "/admin", label: "📊 Dashboard", exact: true },
  { href: "/admin/config", label: "⚙️ Config (Singleton)" },
  { href: "/admin/pricing", label: "💰 Pricing (Decorator)" },
  { href: "/admin/rooms", label: "🏠 Rooms (AbstractFactory)" },
  { href: "/admin/hotels", label: "🏨 Hotels (CRUD)" },
  { href: "/admin/bookings", label: "📋 Bookings (State+Command)" },
];

function AdminSidebar() {
  const pathname = usePathname();

  return (
    <aside className="w-56 shrink-0 bg-gray-800 border-r border-gray-700 min-h-screen p-4">
      <div className="mb-6">
        <Link href="/" className="text-indigo-400 font-bold text-lg">
          🏨 MyHotel
        </Link>
        <p className="text-gray-500 text-xs mt-0.5">Admin Panel</p>
      </div>
      <nav className="space-y-1">
        {NAV.map(({ href, label, exact }) => {
          const active = exact ? pathname === href : pathname.startsWith(href);
          return (
            <Link
              key={href}
              href={href}
              className={`block px-3 py-2 rounded-lg text-sm transition-colors ${
                active
                  ? "bg-indigo-600 text-white font-medium"
                  : "text-gray-400 hover:text-white hover:bg-gray-700"
              }`}
            >
              {label}
            </Link>
          );
        })}
      </nav>
    </aside>
  );
}

export default function AdminLayout({
  children,
}: {
  children: React.ReactNode;
}) {
  return (
    // PATTERN: Abstract Factory — dark theme wraps entire admin section
    <ThemeProvider mode="dark">
      <div className="flex min-h-screen bg-gray-900 text-gray-100 -mt-8 -mx-4 sm:-mx-6 lg:-mx-8">
        <AdminSidebar />
        <main className="flex-1 p-8 overflow-auto">{children}</main>
      </div>
    </ThemeProvider>
  );
}
