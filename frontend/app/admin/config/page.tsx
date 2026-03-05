"use client";
// PATTERN: Singleton — view/update HotelConfigurationManager via admin API

import { useState, useEffect } from "react";
import { adminConfig } from "@/lib/api";
import { useTheme } from "@/lib/ui-factory/ThemeContext";
import { AppButton } from "@/components/AppButton";
import { useToast } from "@/components/Toast";
import type { HotelConfigDto, UpdateConfigRequest } from "@/lib/types";

export default function AdminConfigPage() {
  const theme = useTheme();
  const { toast } = useToast();
  const [config, setConfig] = useState<HotelConfigDto | null>(null);
  const [form, setForm] = useState<UpdateConfigRequest>({});
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);

  useEffect(() => {
    adminConfig
      .get()
      .then((c) => {
        setConfig(c);
        setForm({
          hotelChainName: c.hotelChainName,
          defaultCurrency: c.defaultCurrency,
          taxRate: c.taxRate,
          timeZoneId: c.timeZoneId,
          maxBookingDays: c.maxBookingDays,
          maxGuestsPerRoom: c.maxGuestsPerRoom,
        });
      })
      .catch(() => toast("Failed to load config", "error"))
      .finally(() => setLoading(false));
  }, []);

  async function handleSave() {
    setSaving(true);
    try {
      const updated = await adminConfig.update(form);
      setConfig(updated);
      toast("Config saved ✓", "success");
    } catch {
      toast("Save failed", "error");
    } finally {
      setSaving(false);
    }
  }

  function set<K extends keyof UpdateConfigRequest>(k: K, v: UpdateConfigRequest[K]) {
    setForm((prev) => ({ ...prev, [k]: v }));
  }

  const inputCls = theme.createInput();

  if (loading) return <p className="text-gray-400">Loading…</p>;

  return (
    <div className="max-w-xl">
      <div className="mb-1 flex items-center gap-2">
        <h1 className={theme.createHeading(1)}>Global Config</h1>
        <span className={theme.createBadge("purple")}>Singleton</span>
      </div>
      <p className="text-gray-400 text-sm mb-6">
        <code className="bg-gray-700 px-1 rounded text-xs">HotelConfigurationManager.Instance</code> — one object for the entire application lifetime.
        Changes here mutate that single instance in-memory.
      </p>

      <div className={theme.createCard() + " space-y-4"}>
        <Field label="Hotel Chain Name">
          <input className={inputCls} value={form.hotelChainName ?? ""} onChange={(e) => set("hotelChainName", e.target.value)} />
        </Field>
        <Field label="Default Currency">
          <input className={inputCls} value={form.defaultCurrency ?? ""} onChange={(e) => set("defaultCurrency", e.target.value)} placeholder="USD" />
        </Field>
        <Field label="Tax Rate (0–1, e.g. 0.18 = 18%)">
          <input className={inputCls} type="number" step="0.01" min="0" max="1" value={form.taxRate ?? ""} onChange={(e) => set("taxRate", parseFloat(e.target.value))} />
        </Field>
        <Field label="Time Zone ID">
          <input className={inputCls} value={form.timeZoneId ?? ""} onChange={(e) => set("timeZoneId", e.target.value)} placeholder="UTC" />
        </Field>
        <Field label="Max Booking Days">
          <input className={inputCls} type="number" value={form.maxBookingDays ?? ""} onChange={(e) => set("maxBookingDays", parseInt(e.target.value))} />
        </Field>
        <Field label="Max Guests Per Room">
          <input className={inputCls} type="number" value={form.maxGuestsPerRoom ?? ""} onChange={(e) => set("maxGuestsPerRoom", parseInt(e.target.value))} />
        </Field>

        <div className="pt-2">
          <AppButton variant="primary" loading={saving} onClick={handleSave}>
            Save Config
          </AppButton>
        </div>
      </div>

      {config && (
        <div className={theme.createCard() + " mt-4"}>
          <h2 className={theme.createHeading(3) + " mb-3"}>Current values (stored in Singleton)</h2>
          <dl className="space-y-1 text-sm text-gray-300">
            {Object.entries(config).map(([k, v]) => (
              <div key={k} className="flex justify-between">
                <dt className="text-gray-500">{k}</dt>
                <dd className="font-mono">{String(v)}</dd>
              </div>
            ))}
          </dl>
        </div>
      )}
    </div>
  );
}

function Field({ label, children }: { label: string; children: React.ReactNode }) {
  return (
    <div>
      <label className="block text-sm font-medium text-gray-300 mb-1">{label}</label>
      {children}
    </div>
  );
}
