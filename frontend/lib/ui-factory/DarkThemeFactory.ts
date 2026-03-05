// PATTERN: Abstract Factory (Concrete) — Dark Theme for admin panel
import type {
  IThemeFactory,
  ButtonVariant,
  ButtonSize,
  ButtonClasses,
} from "./ThemeFactory";

export class DarkThemeFactory implements IThemeFactory {
  readonly name = "dark";

  createButton(variant: ButtonVariant, size: ButtonSize = "md"): ButtonClasses {
    const sizeClass = {
      sm: "px-3 py-1.5 text-sm",
      md: "px-4 py-2 text-sm",
      lg: "px-6 py-3 text-base",
    }[size];

    const variantClass = {
      primary:
        "bg-indigo-500 text-white hover:bg-indigo-400 border border-transparent",
      secondary:
        "bg-gray-700 text-gray-200 hover:bg-gray-600 border border-transparent",
      danger:
        "bg-red-600 text-white hover:bg-red-500 border border-transparent",
      ghost:
        "bg-transparent text-gray-300 hover:bg-gray-700 border border-transparent",
      outline:
        "bg-transparent text-indigo-400 hover:bg-indigo-900/30 border border-indigo-500",
      success:
        "bg-emerald-600 text-white hover:bg-emerald-500 border border-transparent",
    }[variant];

    return {
      base: `inline-flex items-center justify-center gap-2 font-medium rounded-lg transition-colors focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-indigo-500 focus:ring-offset-gray-900 ${sizeClass} ${variantClass}`,
      disabled: "opacity-40 cursor-not-allowed pointer-events-none",
    };
  }

  createCard(elevated = false): string {
    return `bg-gray-800 rounded-xl border border-gray-700 ${
      elevated ? "shadow-xl shadow-black/30" : "shadow-lg shadow-black/20"
    } p-5`;
  }

  createInput(): string {
    return "w-full px-3 py-2 border border-gray-600 rounded-lg bg-gray-700 text-gray-100 placeholder-gray-400 focus:outline-none focus:ring-2 focus:ring-indigo-500 focus:border-transparent transition";
  }

  createBadge(
    color: "green" | "yellow" | "red" | "blue" | "gray" | "purple"
  ): string {
    const map = {
      green: "bg-emerald-900/60 text-emerald-300",
      yellow: "bg-yellow-900/60 text-yellow-300",
      red: "bg-red-900/60 text-red-300",
      blue: "bg-blue-900/60 text-blue-300",
      gray: "bg-gray-700 text-gray-300",
      purple: "bg-purple-900/60 text-purple-300",
    };
    return `inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium ${map[color]}`;
  }

  createPageWrapper(): string {
    return "min-h-screen bg-gray-900 text-gray-100";
  }

  createHeading(level: 1 | 2 | 3): string {
    return {
      1: "text-3xl font-bold text-white",
      2: "text-xl font-semibold text-gray-100",
      3: "text-base font-semibold text-gray-300",
    }[level];
  }
}
