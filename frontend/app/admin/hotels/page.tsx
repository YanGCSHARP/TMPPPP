"use client";
// Admin page — Hotel CRUD — uses typed adminHotels helper from lib/api.ts

import { useEffect, useState, FormEvent } from "react";
import { useRouter } from "next/navigation";
import { useAuth } from "@/lib/auth-context";
import { useToast } from "@/components/Toast";
import { adminHotels, ApiError } from "@/lib/api";
import type { AdminHotel, CreateAdminHotelRequest } from "@/lib/api";
import { UserRole } from "@/lib/types";
import { useTheme } from "@/lib/ui-factory/ThemeContext";
import { AppButton } from "@/components/AppButton";

const STAR_OPTIONS = [1, 2, 3, 4, 5];

export default function AdminHotelsPage() {
  const router = useRouter();
  const { user, isAuthenticated } = useAuth();
  const { toast } = useToast();
  const theme = useTheme();

  const [hotelList, setHotelList] = useState<AdminHotel[]>([]);
  const [loading, setLoading] = useState(true);
  const [form, setForm] = useState<CreateAdminHotelRequest>({
    name: "", city: "", country: "", address: "", description: "", starRating: 3,
  });
  const [saving, setSaving] = useState(false);
  const [deleting, setDeleting] = useState<string | null>(null);

  useEffect(() => {
    if (!isAuthenticated || user?.role !== UserRole.Admin) {
      router.push("/auth/login");
      return;
    }
    load();
  }, [isAuthenticated, user, router]);

  async function load() {
    setLoading(true);
    try {
      setHotelList(await adminHotels.getAll());
    } catch {
      toast("Failed to load hotels", "error");
    } finally {
      setLoading(false);
    }
  }

  async function handleCreate(e: FormEvent) {
    e.preventDefault();
    if (!form.name.trim() || !form.city.trim() || !form.country.trim()) {
      toast("Name, City and Country are required", "error");
      return;
    }
    setSaving(true);
    try {
      const created = await adminHotels.create({
        ...form,
        address: form.address || form.city,
      });
      setHotelList((prev) => [created, ...prev]);
      setForm({ name: "", city: "", country: "", address: "", description: "", starRating: 3 });
      toast("Hotel created!", "success");
    } catch (err) {
      const msg = err instanceof ApiError ? err.message : "Failed to create hotel";
      toast(msg, "error");
    } finally {
      setSaving(false);
    }
  }

  async function handleDelete(id: string) {
    if (!confirm("Delete this hotel?")) return;
    setDeleting(id);
    try {
      await adminHotels.delete(id);
      setHotelList((prev) => prev.filter((h) => h.hotelId !== id));
      toast("Hotel deleted", "success");
    } catch {
      toast("Failed to delete hotel", "error");
    } finally {
      setDeleting(null);
    }
  }

  if (loading) {
    return (
      <div className="text-center py-20">
        <div className="inline-block h-8 w-8 animate-spin rounded-full border-4 border-indigo-500 border-t-transparent" />
      </div>
    );
  }

  const inputCls = theme.createInput();
  const labelCls = "block text-sm font-medium text-gray-400 mb-1";

  return (
    <div className="space-y-6">
      <div>
        <div className="flex items-center gap-2 mb-1">
          <h1 className={theme.createHeading(1)}>Hotels</h1>
          <span className={theme.createBadge("blue")}>Admin · CRUD</span>
        </div>
        <p className="text-gray-400 text-sm">Create and manage hotel records in the system.</p>
      </div>

      {/* Create form */}
      <div className={theme.createCard(true)}>
        <h2 className={`${theme.createHeading(3)} mb-4`}>Create New Hotel</h2>
        <form onSubmit={handleCreate} className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4">
            <div>
              <label className={labelCls}>Name *</label>
              <input required placeholder="Grand Palace" value={form.name}
                onChange={(e) => setForm((p) => ({ ...p, name: e.target.value }))}
                className={inputCls} />
            </div>
            <div>
              <label className={labelCls}>City *</label>
              <input required placeholder="Paris" value={form.city}
                onChange={(e) => setForm((p) => ({ ...p, city: e.target.value }))}
                className={inputCls} />
            </div>
            <div>
              <label className={labelCls}>Country *</label>
              <input required placeholder="France" value={form.country}
                onChange={(e) => setForm((p) => ({ ...p, country: e.target.value }))}
                className={inputCls} />
            </div>
            <div>
              <label className={labelCls}>Address</label>
              <input placeholder="123 Main St (optional)" value={form.address ?? ""}
                onChange={(e) => setForm((p) => ({ ...p, address: e.target.value }))}
                className={inputCls} />
            </div>
            <div>
              <label className={labelCls}>Star Rating</label>
              <select value={form.starRating}
                onChange={(e) => setForm((p) => ({ ...p, starRating: Number(e.target.value) }))}
                className={inputCls}>
                {STAR_OPTIONS.map((s) => <option key={s} value={s}>{s} ★</option>)}
              </select>
            </div>
            <div>
              <label className={labelCls}>Description</label>
              <input placeholder="Brief description" value={form.description ?? ""}
                onChange={(e) => setForm((p) => ({ ...p, description: e.target.value }))}
                className={inputCls} />
            </div>
          </div>
          <AppButton type="submit" variant="success" loading={saving}>
            + Create Hotel
          </AppButton>
        </form>
      </div>

      {/* Hotels list */}
      <div className={theme.createCard()}>
        <h2 className={`${theme.createHeading(3)} mb-4`}>
          All Hotels{" "}
          <span className="text-gray-500 font-normal text-sm">({hotelList.length})</span>
        </h2>
        {hotelList.length === 0 ? (
          <p className="text-gray-500 text-sm">No hotels yet. Create one above.</p>
        ) : (
          <div className="space-y-2">
            {hotelList.map((h) => (
              <div key={h.hotelId}
                className="flex items-center justify-between bg-gray-700/40 rounded-lg px-4 py-3 gap-3">
                <div className="flex-1 min-w-0">
                  <span className="text-white font-medium">{h.name}</span>
                  <span className="text-gray-400 text-sm ml-2">{h.city}, {h.country}</span>
                  {h.description && (
                    <p className="text-gray-500 text-xs mt-0.5 truncate">{h.description}</p>
                  )}
                </div>
                <div className="flex items-center gap-2 shrink-0">
                  <span className={theme.createBadge("yellow")}>{h.starRating} ★</span>
                  <span className="text-gray-600 text-xs font-mono">{h.hotelId.slice(0, 8)}…</span>
                  <AppButton size="sm" variant="danger" loading={deleting === h.hotelId}
                    onClick={() => handleDelete(h.hotelId)}>
                    Delete
                  </AppButton>
                </div>
              </div>
            ))}
          </div>
        )}
      </div>
    </div>
  );
}
