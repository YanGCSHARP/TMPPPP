"use client";
// PATTERN: State — check-in / check-out / force-cancel transitions
// PATTERN: Command — operations via Invoker with Undo
// PATTERN: Observer — events published on each transition
// PATTERN: Prototype — view registered booking prototypes

import { useState, useEffect } from "react";
import { adminBookings } from "@/lib/api";
import { useTheme } from "@/lib/ui-factory/ThemeContext";
import { AppButton } from "@/components/AppButton";
import { useToast } from "@/components/Toast";
import { BookingStatus } from "@/lib/types";
import type { BookingConfirmation } from "@/lib/types";

const STATUS_COLOR: Record<number, "green" | "yellow" | "red" | "blue" | "gray" | "purple"> = {
  [BookingStatus.New]: "gray",
  [BookingStatus.PendingPayment]: "yellow",
  [BookingStatus.Confirmed]: "blue",
  [BookingStatus.CheckedIn]: "green",
  [BookingStatus.CheckedOut]: "purple",
  [BookingStatus.Cancelled]: "red",
};

const STATUS_LABEL: Record<number, string> = {
  [BookingStatus.New]: "New",
  [BookingStatus.PendingPayment]: "Pending",
  [BookingStatus.Confirmed]: "Confirmed",
  [BookingStatus.CheckedIn]: "Checked In",
  [BookingStatus.CheckedOut]: "Checked Out",
  [BookingStatus.Cancelled]: "Cancelled",
};

export default function AdminBookingsPage() {
  const theme = useTheme();
  const { toast } = useToast();
  const [bookings, setBookings] = useState<BookingConfirmation[]>([]);
  const [loading, setLoading] = useState(true);
  const [prototypes, setPrototypes] = useState<string[]>([]);
  const [busy, setBusy] = useState<string | null>(null);

  async function reload() {
    try {
      const [bks, protos] = await Promise.all([
        adminBookings.getAll(),
        adminBookings.getPrototypes(),
      ]);
      setBookings(bks);
      setPrototypes(protos);
    } catch {
      toast("Failed to load bookings", "error");
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => { reload(); }, []);

  async function doAction(action: "checkIn" | "checkOut" | "cancel", id: string) {
    setBusy(id + action);
    try {
      if (action === "checkIn") await adminBookings.checkIn(id);
      else if (action === "checkOut") await adminBookings.checkOut(id);
      else await adminBookings.forceCancel(id);
      toast(`${action} successful — State transition complete`, "success");
      await reload();
    } catch (err: any) {
      toast(err?.message ?? "Action failed — invalid state transition", "error");
    } finally {
      setBusy(null);
    }
  }

  async function handleUndo() {
    try {
      await adminBookings.undo();
      toast("Undo successful (Command Invoker)", "success");
      await reload();
    } catch {
      toast("Nothing to undo", "error");
    }
  }

  if (loading) return <p className="text-gray-400">Loading…</p>;

  return (
    <div className="space-y-6">
      <div className="flex items-start justify-between">
        <div>
          <div className="flex items-center gap-2 mb-1">
            <h1 className={theme.createHeading(1)}>Booking Management</h1>
            <span className={theme.createBadge("blue")}>State</span>
            <span className={theme.createBadge("yellow")}>Command</span>
          </div>
          <p className="text-gray-400 text-sm">
            Each status transition is guarded by State pattern. Actions go through Command Invoker.
          </p>
        </div>
        <AppButton variant="secondary" size="sm" onClick={handleUndo}>
          ↩ Undo Last
        </AppButton>
      </div>

      {/* Prototypes */}
      {prototypes.length > 0 && (
        <div className={theme.createCard()}>
          <div className="flex items-center gap-2 mb-2">
            <h2 className={theme.createHeading(3)}>Registered Prototypes</h2>
            <span className={theme.createBadge("purple")}>Prototype</span>
          </div>
          <div className="flex flex-wrap gap-2">
            {prototypes.map((p) => (
              <span key={p} className="bg-gray-700 text-gray-300 text-xs px-2 py-1 rounded font-mono">{p}</span>
            ))}
          </div>
        </div>
      )}

      {/* Bookings table */}
      <div className={theme.createCard()}>
        {bookings.length === 0 ? (
          <p className="text-gray-500 text-sm">No bookings found.</p>
        ) : (
          <div className="space-y-3">
            {bookings.map((b) => (
              <div key={b.bookingId} className="flex flex-col sm:flex-row sm:items-center justify-between bg-gray-700/40 rounded-lg p-3 gap-3">
                <div className="flex-1 min-w-0">
                  <div className="flex items-center gap-2 mb-0.5">
                    <span className={theme.createBadge(STATUS_COLOR[b.status] ?? "gray")}>
                      {STATUS_LABEL[b.status] ?? String(b.status)}
                    </span>
                    <span className="text-xs text-gray-400 font-mono truncate">{b.bookingId}</span>
                  </div>
                  <p className="text-sm text-white">{b.checkIn.slice(0, 10)} → {b.checkOut.slice(0, 10)} · {b.nights}n · {b.totalPrice.toFixed(2)} {b.currency}</p>
                </div>

                <div className="flex gap-1.5 shrink-0 flex-wrap">
                  {/* State transitions — only show valid ones */}
                  {b.status === BookingStatus.Confirmed && (
                    <AppButton size="sm" variant="success" loading={busy === b.bookingId + "checkIn"} onClick={() => doAction("checkIn", b.bookingId)}>
                      Check-in →
                    </AppButton>
                  )}
                  {b.status === BookingStatus.CheckedIn && (
                    <AppButton size="sm" variant="outline" loading={busy === b.bookingId + "checkOut"} onClick={() => doAction("checkOut", b.bookingId)}>
                      Check-out →
                    </AppButton>
                  )}
                  {(b.status === BookingStatus.Confirmed || b.status === BookingStatus.PendingPayment || b.status === BookingStatus.New) && (
                    <AppButton size="sm" variant="danger" loading={busy === b.bookingId + "cancel"} onClick={() => doAction("cancel", b.bookingId)}>
                      Force Cancel
                    </AppButton>
                  )}
                </div>
              </div>
            ))}
          </div>
        )}
      </div>
    </div>
  );
}
