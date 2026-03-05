"use client";
// Admin Dashboard

import { useTheme } from "@/lib/ui-factory/ThemeContext";
import Link from "next/link";

const CARDS = [
  {
    href: "/admin/config",
    icon: "⚙️",
    title: "Config (Singleton)",
    desc: "View and mutate the single HotelConfigurationManager instance at runtime.",
    pattern: "Singleton",
  },
  {
    href: "/admin/pricing",
    icon: "💰",
    title: "Pricing Preview (Decorator)",
    desc: "Inspect the step-by-step decorator chain: Base → Seasonal → Loyalty → Tax.",
    pattern: "Decorator + Strategy",
  },
  {
    href: "/admin/rooms",
    icon: "🏠",
    title: "Rooms (Abstract Factory)",
    desc: "Create rooms via LuxuryRoomFactory or BudgetRoomFactory. Build Composite packages.",
    pattern: "Abstract Factory + Composite",
  },
  {
    href: "/admin/bookings",
    icon: "📋",
    title: "Bookings (State + Command)",
    desc: "Force check-in, check-out, cancel via State transitions. Undo via Command Invoker.",
    pattern: "State + Command + Observer",
  },
];

export default function AdminDashboard() {
  // PATTERN: Abstract Factory — theme produces dark card/heading styles
  const theme = useTheme();

  return (
    <div>
      <h1 className={theme.createHeading(1) + " mb-2"}>Admin Dashboard</h1>
      <p className="text-gray-400 mb-8 text-sm">
        All 15 GoF patterns are wired into real business flows.
        Use the sections below to interact with each one.
      </p>

      <div className="grid grid-cols-1 md:grid-cols-2 gap-5">
        {CARDS.map((card) => (
          <Link
            key={card.href}
            href={card.href}
            className={theme.createCard(true) + " block hover:border-indigo-500 transition-colors cursor-pointer"}
          >
            <div className="text-3xl mb-2">{card.icon}</div>
            <h2 className={theme.createHeading(2)}>{card.title}</h2>
            <p className="text-gray-400 text-sm mt-1 mb-3">{card.desc}</p>
            <span className={theme.createBadge("purple")}>{card.pattern}</span>
          </Link>
        ))}
      </div>
    </div>
  );
}
