"use client";
// PATTERN: Abstract Factory — create rooms via Luxury/Budget factory
// PATTERN: Composite — build room packages with services

import { useState } from "react";
import { adminRooms } from "@/lib/api";
import { useTheme } from "@/lib/ui-factory/ThemeContext";
import { AppButton } from "@/components/AppButton";
import { useToast } from "@/components/Toast";
import type { RoomCreatedDto, PackagePreviewDto, ServiceItemRequest } from "@/lib/types";

export default function AdminRoomsPage() {
  const theme = useTheme();
  const { toast } = useToast();

  // Abstract Factory state
  const [hotelId, setHotelId] = useState("");
  const [roomNumber, setRoomNumber] = useState("");
  const [floor, setFloor] = useState(1);
  const [category, setCategory] = useState<"luxury" | "budget">("budget");
  const [creating, setCreating] = useState(false);
  const [created, setCreated] = useState<RoomCreatedDto | null>(null);

  // Composite state
  const [pkgRoomId, setPkgRoomId] = useState("");
  const [pkgName, setPkgName] = useState("Weekend Special");
  const [services, setServices] = useState<ServiceItemRequest[]>([
    { name: "Breakfast", pricePerNight: 20 },
    { name: "Spa", pricePerNight: 50 },
  ]);
  const [pkgLoading, setPkgLoading] = useState(false);
  const [pkgPreview, setPkgPreview] = useState<PackagePreviewDto | null>(null);

  async function handleCreateRoom() {
    if (!hotelId || !roomNumber) return;
    setCreating(true);
    try {
      const result = await adminRooms.create({ hotelId, roomNumber, floor, category });
      setCreated(result);
      toast(`Room ${result.roomNumber} created via ${category} factory ✓`, "success");
    } catch {
      toast("Failed to create room", "error");
    } finally {
      setCreating(false);
    }
  }

  async function handlePreviewPackage() {
    if (!pkgRoomId || !pkgName) return;
    setPkgLoading(true);
    try {
      const result = await adminRooms.previewPackage({ roomId: pkgRoomId, packageName: pkgName, services });
      setPkgPreview(result);
    } catch {
      toast("Failed to build package", "error");
    } finally {
      setPkgLoading(false);
    }
  }

  function addService() {
    setServices((s) => [...s, { name: "", pricePerNight: 0 }]);
  }

  function removeService(i: number) {
    setServices((s) => s.filter((_, idx) => idx !== i));
  }

  function updateService(i: number, field: keyof ServiceItemRequest, value: string | number) {
    setServices((s) => s.map((svc, idx) => idx === i ? { ...svc, [field]: value } : svc));
  }

  const inputCls = theme.createInput();

  return (
    <div className="max-w-2xl space-y-8">
      <div>
        <h1 className={theme.createHeading(1)}>Room Management</h1>
        <p className="text-gray-400 text-sm mt-1">
          Create rooms via Abstract Factory. Build Composite packages.
        </p>
      </div>

      {/* Abstract Factory */}
      <div className={theme.createCard()}>
        <div className="flex items-center gap-2 mb-3">
          <h2 className={theme.createHeading(2)}>Create Room</h2>
          <span className={theme.createBadge("purple")}>Abstract Factory</span>
        </div>
        <p className="text-gray-400 text-xs mb-4">
          Selecting <strong>luxury</strong> invokes <code className="text-indigo-300">LuxuryRoomFactory</code>,&nbsp;
          producing Room + LuxuryPricingPolicy + LuxuryCancellationPolicy as a family.
        </p>

        <div className="space-y-3">
          <div className="flex gap-2">
            {(["budget", "luxury"] as const).map((cat) => (
              <button
                key={cat}
                onClick={() => setCategory(cat)}
                className={`flex-1 py-2 rounded-lg text-sm font-medium transition-colors border ${
                  category === cat
                    ? "bg-indigo-600 border-indigo-500 text-white"
                    : "bg-gray-700 border-gray-600 text-gray-300 hover:bg-gray-600"
                }`}
              >
                {cat === "luxury" ? "✨ Luxury Factory" : "🏷️ Budget Factory"}
              </button>
            ))}
          </div>
          <input className={inputCls} placeholder="Hotel ID (GUID)" value={hotelId} onChange={(e) => setHotelId(e.target.value)} />
          <div className="flex gap-2">
            <input className={inputCls} placeholder="Room number (e.g. 501)" value={roomNumber} onChange={(e) => setRoomNumber(e.target.value)} />
            <input className={inputCls} type="number" min={1} placeholder="Floor" value={floor} onChange={(e) => setFloor(parseInt(e.target.value))} style={{ width: 90 }} />
          </div>
          <AppButton variant="primary" loading={creating} onClick={handleCreateRoom}>
            Create via {category} Factory
          </AppButton>
        </div>

        {created && (
          <div className="mt-4 bg-gray-700/50 rounded-lg p-3 text-sm space-y-1">
            <p className="font-semibold text-white">✓ Room {created.roomNumber} created</p>
            <p className="text-gray-400">Category: <span className="text-white">{created.category}</span></p>
            <p className="text-gray-400">Base price: <span className="text-white">{created.basePrice} {created.currency}/night</span></p>
            <p className="text-gray-400">Pricing policy: <span className="text-indigo-300">{created.pricingPolicy}</span></p>
            <p className="text-gray-400">Cancellation: <span className="text-indigo-300 text-xs">{created.cancellationPolicy}</span></p>
            <p className="text-gray-400">Amenities: <span className="text-white">{created.amenities.join(", ")}</span></p>
          </div>
        )}
      </div>

      {/* Composite */}
      <div className={theme.createCard()}>
        <div className="flex items-center gap-2 mb-3">
          <h2 className={theme.createHeading(2)}>Build Room Package</h2>
          <span className={theme.createBadge("blue")}>Composite</span>
        </div>
        <p className="text-gray-400 text-xs mb-4">
          <code className="text-indigo-300">RoomPackageComponent</code> (composite) 
          wraps <code className="text-indigo-300">SingleRoomComponent</code> + multiple 
          <code className="text-indigo-300"> ServiceComponent</code>s. Price is summed recursively.
        </p>

        <div className="space-y-3">
          <input className={inputCls} placeholder="Room ID (GUID)" value={pkgRoomId} onChange={(e) => setPkgRoomId(e.target.value)} />
          <input className={inputCls} placeholder="Package name" value={pkgName} onChange={(e) => setPkgName(e.target.value)} />

          <div className="space-y-2">
            {services.map((svc, i) => (
              <div key={i} className="flex gap-2 items-center">
                <input
                  className={theme.createInput() + " flex-1"}
                  placeholder="Service name"
                  value={svc.name}
                  onChange={(e) => updateService(i, "name", e.target.value)}
                />
                <input
                  className={theme.createInput()}
                  type="number"
                  placeholder="$/night"
                  value={svc.pricePerNight}
                  onChange={(e) => updateService(i, "pricePerNight", parseFloat(e.target.value))}
                  style={{ width: 90 }}
                />
                <button onClick={() => removeService(i)} className="text-red-400 hover:text-red-300 text-sm px-1">✕</button>
              </div>
            ))}
          </div>
          <div className="flex gap-2">
            <AppButton variant="ghost" size="sm" onClick={addService}>+ Add service</AppButton>
            <AppButton variant="primary" loading={pkgLoading} onClick={handlePreviewPackage}>Preview Package</AppButton>
          </div>
        </div>

        {pkgPreview && (
          <div className="mt-4 bg-gray-700/50 rounded-lg p-3 text-sm">
            <p className="font-semibold text-white mb-1">{pkgPreview.packageName}</p>
            <p className="text-gray-400 text-xs break-all mb-2">{pkgPreview.description}</p>
            <p className="text-white font-bold">{pkgPreview.totalPricePerNight.toFixed(2)} /night</p>
            <p className="text-gray-500 text-xs">{pkgPreview.componentCount} component(s)</p>
          </div>
        )}
      </div>
    </div>
  );
}
