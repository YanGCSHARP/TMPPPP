"use client";
// PATTERN: Decorator + Strategy — visualise the pricing chain step by step

import { useState } from "react";
import { adminPricing } from "@/lib/api";
import { useTheme } from "@/lib/ui-factory/ThemeContext";
import { AppButton } from "@/components/AppButton";
import { useToast } from "@/components/Toast";
import type { PricingPreviewDto } from "@/lib/types";

export default function AdminPricingPage() {
  const theme = useTheme();
  const { toast } = useToast();
  const [bookingId, setBookingId] = useState("");
  const [preview, setPreview] = useState<PricingPreviewDto | null>(null);
  const [loading, setLoading] = useState(false);
  const [clearing, setClearing] = useState(false);
  const [cacheMsg, setCacheMsg] = useState<string | null>(null);

  async function handlePreview() {
    if (!bookingId.trim()) return;
    setLoading(true);
    try {
      const result = await adminPricing.preview(bookingId.trim());
      setPreview(result);
    } catch {
      toast("Not found or server error", "error");
    } finally {
      setLoading(false);
    }
  }

  async function handleClearCache() {
    setClearing(true);
    try {
      const r = await adminPricing.clearCache();
      setCacheMsg(`✓ ${r.message} (${r.entriesCleared} entries cleared)`);
      toast("Cache cleared", "success");
    } catch {
      toast("Failed to clear cache", "error");
    } finally {
      setClearing(false);
    }
  }

  const inputCls = theme.createInput();

  return (
    <div className="max-w-2xl space-y-8">
      <div>
        <div className="flex items-center gap-2 mb-1">
          <h1 className={theme.createHeading(1)}>Pricing Preview</h1>
          <span className={theme.createBadge("blue")}>Decorator</span>
          <span className={theme.createBadge("purple")}>Strategy</span>
        </div>
        <p className="text-gray-400 text-sm">
          Shows how each decorator in the chain ({" "}
          <code className="text-indigo-300 text-xs">Base → Seasonal → Loyalty → Tax</code>) 
          adds or subtracts from the price.
        </p>
      </div>

      {/* Pricing preview */}
      <div className={theme.createCard()}>
        <h2 className={theme.createHeading(2) + " mb-3"}>Step-by-step Decorator Chain</h2>
        <div className="flex gap-2 mb-4">
          <input
            className={inputCls + " flex-1"}
            placeholder="Paste Booking ID (GUID)…"
            value={bookingId}
            onChange={(e) => setBookingId(e.target.value)}
          />
          <AppButton variant="primary" loading={loading} onClick={handlePreview}>
            Preview
          </AppButton>
        </div>

        {preview && (
          <div className="space-y-3 mt-2">
            <p className="text-gray-400 text-xs">Booking {preview.bookingId} · {preview.nights} night(s) · {preview.currency}</p>
            <div className="space-y-2">
              {preview.steps.map((s, i) => (
                <div key={i} className="flex items-center justify-between bg-gray-700/50 rounded-lg px-3 py-2">
                  <span className="text-sm text-gray-300">{s.step}</span>
                  <span className="font-mono font-semibold text-white">
                    {s.amount.toFixed(2)} {preview.currency}
                  </span>
                </div>
              ))}
            </div>
            <div className="border-t border-gray-600 pt-3 flex justify-between">
              <div>
                <p className="text-xs text-gray-500">Full pipeline (with all decorators)</p>
                <p className="font-bold text-white">{preview.fullPipelineTotal.toFixed(2)} {preview.currency}</p>
              </div>
              <div className="text-right">
                <p className="text-xs text-gray-500">Base + Tax only</p>
                <p className="font-semibold text-gray-300">{preview.baseWithTaxTotal.toFixed(2)} {preview.currency}</p>
              </div>
            </div>
          </div>
        )}
      </div>

      {/* Proxy: cache management */}
      <div className={theme.createCard()}>
        <div className="flex items-center gap-2 mb-1">
          <h2 className={theme.createHeading(2)}>Availability Cache</h2>
          <span className={theme.createBadge("green")}>Proxy</span>
        </div>
        <p className="text-gray-400 text-sm mb-3">
          <code className="text-indigo-300 text-xs">CachedRoomAvailabilityProxy</code> stores
          availability checks in-memory for 30 s. Clear the cache to force a fresh DB lookup.
        </p>
        {cacheMsg && (
          <p className="text-emerald-400 text-sm mb-2">{cacheMsg}</p>
        )}
        <AppButton variant="secondary" loading={clearing} onClick={handleClearCache}>
          Clear Availability Cache
        </AppButton>
      </div>
    </div>
  );
}
