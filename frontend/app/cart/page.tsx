"use client";
// PATTERN: Abstract Factory — uses LightThemeFactory for consistent UI
// Cart page — collect items, then bulk-checkout via bookings API

import { useCart } from "@/lib/cart-context";
import { useTheme } from "@/lib/ui-factory/ThemeContext";
import { AppButton } from "@/components/AppButton";
import { useAuth } from "@/lib/auth-context";
import { useToast } from "@/components/Toast";
import { bookings } from "@/lib/api";
import { useState } from "react";
import Link from "next/link";
import { useRouter } from "next/navigation";

export default function CartPage() {
  const theme = useTheme();
  const { items, totalItems, totalPrice, removeItem, clear, toBookingRequest } = useCart();
  const { user } = useAuth();
  const { toast } = useToast();
  const router = useRouter();
  const [loading, setLoading] = useState(false);

  async function handleCheckout() {
    if (!user) { toast("Please sign in first", "error"); return; }
    if (items.length === 0) return;
    setLoading(true);
    try {
      for (const item of items) {
      const req = toBookingRequest(item, user.customerId ?? user.userId);
        await bookings.createViaFactory(req);
      }
      clear();
      toast(`${items.length} booking(s) confirmed!`, "success");
      router.push("/bookings");
    } catch (err: any) {
      toast(err?.message ?? "Checkout failed", "error");
    } finally {
      setLoading(false);
    }
  }

  return (
    <div className={theme.createPageWrapper()}>
      <div className="max-w-2xl mx-auto space-y-6">
        <div className="flex items-center justify-between">
          <h1 className={theme.createHeading(1)}>
            Shopping Cart {totalItems > 0 && <span className="text-sm font-normal text-gray-500">({totalItems} item{totalItems !== 1 ? "s" : ""})</span>}
          </h1>
          {items.length > 0 && (
            <button onClick={clear} className="text-sm text-red-500 hover:text-red-700 transition-colors">
              Clear all
            </button>
          )}
        </div>

        {items.length === 0 ? (
          <div className={`${theme.createCard()} text-center py-12`}>
            <div className="text-4xl mb-3">🛒</div>
            <p className="text-gray-500 mb-4">Your cart is empty</p>
            <Link href="/hotels">
              <AppButton variant="primary">Browse Hotels</AppButton>
            </Link>
          </div>
        ) : (
          <>
            <div className="space-y-4">
              {items.map((item) => (
                <div key={item.id} className={theme.createCard()}>
                  <div className="flex items-start justify-between gap-4">
                    <div className="flex-1 min-w-0">
                      <div className="flex items-center gap-2 mb-1">
                        <h3 className="font-semibold text-gray-900 truncate">{item.hotelName}</h3>
                        <span className={theme.createBadge("blue")}>{item.category}</span>
                      </div>
                      <p className="text-sm text-gray-600">Room {item.roomNumber}</p>
                      <p className="text-sm text-gray-600">
                        {item.checkIn} → {item.checkOut} · {item.nights} night{item.nights !== 1 ? "s" : ""} · {item.numberOfGuests} guest{item.numberOfGuests !== 1 ? "s" : ""}
                      </p>
                      {item.extras && item.extras.length > 0 && (
                        <p className="text-xs text-gray-400 mt-1">
                          Extras: {item.extras.join(", ")}
                        </p>
                      )}
                    </div>
                    <div className="text-right shrink-0">
                      <p className="font-bold text-gray-900">
                        {item.estimatedTotal.toFixed(2)} {item.currency}
                      </p>
                      <p className="text-xs text-gray-400">{item.pricePerNight}/night</p>
                      <button
                        className="text-xs text-red-500 hover:text-red-700 mt-2 transition-colors"
                        onClick={() => removeItem(item.id)}
                      >
                        Remove
                      </button>
                    </div>
                  </div>
                </div>
              ))}
            </div>

            {/* Summary */}
            <div className={theme.createCard(true)}>
              <div className="flex items-center justify-between mb-4">
                <span className="font-semibold text-gray-700">Estimated Total</span>
                <span className="text-xl font-bold text-gray-900">{totalPrice.toFixed(2)}</span>
              </div>
              <p className="text-xs text-gray-400 mb-4">
                Final price may differ after taxes / seasonal pricing (Decorator chain applied on backend).
              </p>
              <AppButton variant="primary" size="lg" loading={loading} onClick={handleCheckout} className="w-full">
                Confirm Bookings ({items.length})
              </AppButton>
            </div>
          </>
        )}
      </div>
    </div>
  );
}
