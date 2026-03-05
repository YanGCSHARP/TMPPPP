"use client";

import { AuthProvider } from "@/lib/auth-context";
import { ToastProvider } from "@/components/Toast";
import { CartProvider } from "@/lib/cart-context";
import { ThemeProvider } from "@/lib/ui-factory/ThemeContext";
import Header from "@/components/Header";

export function Providers({ children }: { children: React.ReactNode }) {
  return (
    <AuthProvider>
      <CartProvider>
        {/* PATTERN: Abstract Factory — light theme for public site */}
        <ThemeProvider mode="light">
          <ToastProvider>
            <Header />
            <main className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8 dark:bg-gray-950 min-h-screen">
              {children}
            </main>
          </ToastProvider>
        </ThemeProvider>
      </CartProvider>
    </AuthProvider>
  );
}
