"use client";

import { useEffect, useState, FormEvent } from "react";
import { useRouter } from "next/navigation";
import Link from "next/link";
import { bookings as bookingsApi, ApiError } from "@/lib/api";
import type { BookingConfirmation, ModifyDatesRequest } from "@/lib/types";
import { BookingStatus } from "@/lib/types";
import { useAuth } from "@/lib/auth-context";
import { useToast } from "@/components/Toast";
import { useTheme } from "@/lib/ui-factory/ThemeContext";

const statusLabels: Record<number, string> = {
  [BookingStatus.New]: "New",
  [BookingStatus.PendingPayment]: "Pending Payment",
  [BookingStatus.Confirmed]: "Confirmed",
  [BookingStatus.CheckedIn]: "Checked In",
  [BookingStatus.CheckedOut]: "Checked Out",
  [BookingStatus.Cancelled]: "Cancelled",
};

const statusColors: Record<number, string> = {
  [BookingStatus.New]: "bg-blue-100 text-blue-700",
  [BookingStatus.PendingPayment]: "bg-yellow-100 text-yellow-700",
  [BookingStatus.Confirmed]: "bg-green-100 text-green-700",
  [BookingStatus.CheckedIn]: "bg-purple-100 text-purple-700",
  [BookingStatus.CheckedOut]: "bg-gray-100 text-gray-700",
  [BookingStatus.Cancelled]: "bg-red-100 text-red-700",
};

export default function BookingsPage() {
  const router = useRouter();
  const { isAuthenticated, loading: authLoading } = useAuth();
  const { toast } = useToast();
  const theme = useTheme();

  const [myBookings, setMyBookings] = useState<BookingConfirmation[]>([]);
  const [loading, setLoading] = useState(true);

  // Modify dates modal
  const [modifyBooking, setModifyBooking] = useState<BookingConfirmation | null>(null);
  const [modifyDates, setModifyDates] = useState<ModifyDatesRequest>({
    newCheckIn: "",
    newCheckOut: "",
  });
  const [modifyLoading, setModifyLoading] = useState(false);

  // Repeat booking modal (Prototype pattern)
  const [repeatBooking, setRepeatBooking] = useState<BookingConfirmation | null>(null);
  const [repeatDates, setRepeatDates] = useState({ newCheckIn: "", newCheckOut: "" });
  const [repeatLoading, setRepeatLoading] = useState(false);

  useEffect(() => {
    if (authLoading) return;
    if (!isAuthenticated) {
      router.push("/auth/login");
      return;
    }
    loadBookings();
  }, [isAuthenticated, authLoading, router]);

  async function loadBookings() {
    setLoading(true);
    try {
      const data = await bookingsApi.getMy();
      setMyBookings(data);
    } catch (err) {
      const msg = err instanceof ApiError ? err.message : "Failed to load bookings";
      toast(msg, "error");
    } finally {
      setLoading(false);
    }
  }

  async function handleCancel(id: string) {
    if (!confirm("Are you sure you want to cancel this booking?")) return;
    try {
      await bookingsApi.cancel(id);
      toast("Booking cancelled", "success");
      loadBookings();
    } catch (err) {
      const msg = err instanceof ApiError ? err.message : "Failed to cancel";
      toast(msg, "error");
    }
  }

  async function handleUndo() {
    try {
      await bookingsApi.undo();
      toast("Last action undone", "success");
      loadBookings();
    } catch (err) {
      const msg = err instanceof ApiError ? err.message : "Undo failed";
      toast(msg, "error");
    }
  }

  async function handleRepeat(e: FormEvent) {
    e.preventDefault();
    if (!repeatBooking) return;
    setRepeatLoading(true);
    try {
      await bookingsApi.repeat(repeatBooking.bookingId, repeatDates);
      toast("Booking cloned via Prototype — new booking confirmed!", "success");
      setRepeatBooking(null);
      loadBookings();
    } catch (err) {
      const msg = err instanceof ApiError ? err.message : "Repeat failed";
      toast(msg, "error");
    } finally {
      setRepeatLoading(false);
    }
  }

  async function handleModifyDates(e: FormEvent) {
    e.preventDefault();
    if (!modifyBooking) return;
    setModifyLoading(true);
    try {
      await bookingsApi.modifyDates(modifyBooking.bookingId, modifyDates);
      toast("Dates modified successfully", "success");
      setModifyBooking(null);
      loadBookings();
    } catch (err) {
      const msg = err instanceof ApiError ? err.message : "Failed to modify dates";
      toast(msg, "error");
    } finally {
      setModifyLoading(false);
    }
  }

  if (authLoading || loading) {
    return (
      <div className="text-center py-20">
        <div className="inline-block h-8 w-8 animate-spin rounded-full border-4 border-primary-600 border-t-transparent" />
      </div>
    );
  }

  return (
    <div>
      <div className="flex items-center justify-between mb-6">
        <h1 className="text-3xl font-bold">My Bookings</h1>
        <button
          onClick={handleUndo}
          className="px-4 py-2 bg-amber-500 text-white rounded-lg text-sm font-medium hover:bg-amber-600 transition-colors"
        >
          ↩ Undo Last Action
        </button>
      </div>

      {myBookings.length === 0 ? (
        <div className="text-center py-16">
          <p className="text-gray-500 mb-4">You don&apos;t have any bookings yet.</p>
          <Link
            href="/hotels"
            className="px-6 py-2.5 bg-primary-600 text-white rounded-lg font-medium hover:bg-primary-700 transition-colors"
          >
            Search Hotels
          </Link>
        </div>
      ) : (
        <div className="space-y-4">
          {myBookings.map((b) => {
            const canCancel =
              b.status !== BookingStatus.Cancelled &&
              b.status !== BookingStatus.CheckedOut;
            const canModify =
              b.status === BookingStatus.New ||
              b.status === BookingStatus.Confirmed ||
              b.status === BookingStatus.PendingPayment;
            const canRepeat =
              b.status === BookingStatus.CheckedOut ||
              b.status === BookingStatus.Cancelled;

            return (
              <div
                key={b.bookingId}
                className="bg-white rounded-xl shadow-sm p-5"
              >
                <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-3 mb-3">
                  <div>
                    <span
                      className={`px-3 py-1 rounded-full text-xs font-medium ${
                        statusColors[b.status] || "bg-gray-100 text-gray-700"
                      }`}
                    >
                      {statusLabels[b.status] || "Unknown"}
                    </span>
                    <span className="text-xs text-gray-400 ml-2">
                      ID: {b.bookingId.slice(0, 8)}...
                    </span>
                  </div>
                  <p className="text-xl font-bold text-primary-700">
                    ${b.totalPrice}
                    <span className="text-sm font-normal text-gray-500 ml-1">
                      {b.currency}
                    </span>
                  </p>
                </div>

                <div className="grid grid-cols-2 sm:grid-cols-4 gap-3 text-sm mb-4">
                  <div>
                    <p className="text-gray-500">Check-in</p>
                    <p className="font-medium">
                      {new Date(b.checkIn).toLocaleDateString()}
                    </p>
                  </div>
                  <div>
                    <p className="text-gray-500">Check-out</p>
                    <p className="font-medium">
                      {new Date(b.checkOut).toLocaleDateString()}
                    </p>
                  </div>
                  <div>
                    <p className="text-gray-500">Nights</p>
                    <p className="font-medium">{b.nights}</p>
                  </div>
                  <div>
                    <p className="text-gray-500">Guests</p>
                    <p className="font-medium">{b.numberOfGuests}</p>
                  </div>
                </div>

                {b.extras.length > 0 && (
                  <div className="flex flex-wrap gap-1 mb-3">
                    {b.extras.map((ex) => (
                      <span
                        key={ex}
                        className="bg-blue-50 text-blue-700 px-2 py-0.5 rounded text-xs"
                      >
                        {ex}
                      </span>
                    ))}
                  </div>
                )}

                <div className="flex gap-2 flex-wrap">
                  {canModify && (
                    <button
                      onClick={() => {
                        setModifyBooking(b);
                        setModifyDates({
                          newCheckIn: b.checkIn.slice(0, 10),
                          newCheckOut: b.checkOut.slice(0, 10),
                        });
                      }}
                      className="px-4 py-1.5 bg-blue-50 text-blue-700 rounded-lg text-sm font-medium hover:bg-blue-100 transition-colors"
                    >
                      Modify Dates
                    </button>
                  )}
                  {canRepeat && (
                    <button
                      onClick={() => {
                        setRepeatBooking(b);
                        setRepeatDates({ newCheckIn: "", newCheckOut: "" });
                      }}
                      className="px-4 py-1.5 bg-purple-50 text-purple-700 rounded-lg text-sm font-medium hover:bg-purple-100 transition-colors"
                      title="Prototype pattern — clone this booking with new dates"
                    >
                      🔁 Repeat
                    </button>
                  )}
                  {canCancel && (
                    <button
                      onClick={() => handleCancel(b.bookingId)}
                      className="px-4 py-1.5 bg-red-50 text-red-700 rounded-lg text-sm font-medium hover:bg-red-100 transition-colors"
                    >
                      Cancel
                    </button>
                  )}
                </div>
              </div>
            );
          })}
        </div>
      )}

      {/* ── Repeat Booking Modal (Prototype) ──────────────── */}
      {repeatBooking && (
        <div className="fixed inset-0 bg-black/50 z-50 flex items-center justify-center p-4">
          <div className="bg-white rounded-2xl shadow-xl max-w-md w-full p-6">
            <div className="flex items-center justify-between mb-1">
              <h3 className="text-xl font-bold">Repeat Booking</h3>
              <button onClick={() => setRepeatBooking(null)} className="text-gray-400 hover:text-gray-600 text-xl">✕</button>
            </div>
            <p className="text-xs text-gray-400 mb-4">🔵 Prototype pattern — this booking is cloned with your new dates.</p>
            <form onSubmit={handleRepeat} className="space-y-4">
              <div className="grid grid-cols-2 gap-4">
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">New Check-in</label>
                  <input type="date" required value={repeatDates.newCheckIn}
                    onChange={(e) => setRepeatDates((p) => ({ ...p, newCheckIn: e.target.value }))}
                    className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-primary-500 outline-none text-sm" />
                </div>
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">New Check-out</label>
                  <input type="date" required value={repeatDates.newCheckOut}
                    onChange={(e) => setRepeatDates((p) => ({ ...p, newCheckOut: e.target.value }))}
                    className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-primary-500 outline-none text-sm" />
                </div>
              </div>
              <div className="flex gap-3">
                <button type="button" onClick={() => setRepeatBooking(null)}
                  className="flex-1 py-2.5 bg-gray-100 text-gray-700 rounded-lg font-medium hover:bg-gray-200 transition-colors">Cancel</button>
                <button type="submit" disabled={repeatLoading}
                  className="flex-1 py-2.5 bg-purple-600 text-white rounded-lg font-medium hover:bg-purple-700 disabled:opacity-50 transition-colors">
                  {repeatLoading ? "Cloning..." : "Clone & Book"}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}

      {/* ── Modify Dates Modal ─────────────────────────────── */}
      {modifyBooking && (
        <div className="fixed inset-0 bg-black/50 z-50 flex items-center justify-center p-4">
          <div className="bg-white rounded-2xl shadow-xl max-w-md w-full p-6">
            <div className="flex items-center justify-between mb-4">
              <h3 className="text-xl font-bold">Modify Dates</h3>
              <button
                onClick={() => setModifyBooking(null)}
                className="text-gray-400 hover:text-gray-600 text-xl"
              >
                ✕
              </button>
            </div>

            <form onSubmit={handleModifyDates} className="space-y-4">
              <div className="grid grid-cols-2 gap-4">
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">
                    New Check-in
                  </label>
                  <input
                    type="date"
                    required
                    value={modifyDates.newCheckIn}
                    onChange={(e) =>
                      setModifyDates((p) => ({
                        ...p,
                        newCheckIn: e.target.value,
                      }))
                    }
                    className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-primary-500 focus:border-transparent outline-none text-sm"
                  />
                </div>
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">
                    New Check-out
                  </label>
                  <input
                    type="date"
                    required
                    value={modifyDates.newCheckOut}
                    onChange={(e) =>
                      setModifyDates((p) => ({
                        ...p,
                        newCheckOut: e.target.value,
                      }))
                    }
                    className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-primary-500 focus:border-transparent outline-none text-sm"
                  />
                </div>
              </div>

              <div className="flex gap-3">
                <button
                  type="button"
                  onClick={() => setModifyBooking(null)}
                  className="flex-1 py-2.5 bg-gray-100 text-gray-700 rounded-lg font-medium hover:bg-gray-200 transition-colors"
                >
                  Cancel
                </button>
                <button
                  type="submit"
                  disabled={modifyLoading}
                  className="flex-1 py-2.5 bg-primary-600 text-white rounded-lg font-medium hover:bg-primary-700 disabled:opacity-50 transition-colors"
                >
                  {modifyLoading ? "Saving..." : "Save Changes"}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}
