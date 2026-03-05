// PATTERN: Abstract Factory (Concrete) — Light Theme for public site
import type {
  IThemeFactory,
  ButtonVariant,
  ButtonSize,
  ButtonClasses,
} from "./ThemeFactory";

export class LightThemeFactory implements IThemeFactory {
  readonly name = "light";

  createButton(variant: ButtonVariant, size: ButtonSize = "md"): ButtonClasses {
    const sizeClass = {
      sm: "px-3 py-1.5 text-sm",
      md: "px-4 py-2 text-sm",
      lg: "px-6 py-3 text-base",
    }[size];

    const variantClass = {
      primary:
        "bg-primary-600 text-white hover:bg-primary-700 border border-transparent",
      secondary:
        "bg-gray-100 text-gray-800 hover:bg-gray-200 border border-transparent",
      danger:
        "bg-red-600 text-white hover:bg-red-700 border border-transparent",
      ghost:
        "bg-transparent text-gray-700 hover:bg-gray-100 border border-transparent",
      outline:
        "bg-transparent text-primary-600 hover:bg-primary-50 border border-primary-600",
      success:
        "bg-green-600 text-white hover:bg-green-700 border border-transparent",
    }[variant];

    return {
      base: `inline-flex items-center justify-center gap-2 font-medium rounded-lg transition-colors focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-primary-500 ${sizeClass} ${variantClass}`,
      disabled: "opacity-50 cursor-not-allowed pointer-events-none",
    };
  }

  createCard(elevated = false): string {
    return `bg-white rounded-xl border border-gray-100 ${
      elevated
        ? "shadow-md hover:shadow-lg transition-shadow"
        : "shadow-sm"
    } p-5`;
  }

  createInput(): string {
    return "w-full px-3 py-2 border border-gray-300 rounded-lg bg-white text-gray-900 placeholder-gray-400 focus:outline-none focus:ring-2 focus:ring-primary-500 focus:border-transparent transition";
  }

  createBadge(
    color: "green" | "yellow" | "red" | "blue" | "gray" | "purple"
  ): string {
    const map = {
      green: "bg-green-100 text-green-800",
      yellow: "bg-yellow-100 text-yellow-800",
      red: "bg-red-100 text-red-800",
      blue: "bg-blue-100 text-blue-800",
      gray: "bg-gray-100 text-gray-700",
      purple: "bg-purple-100 text-purple-800",
    };
    return `inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium ${map[color]}`;
  }

  createPageWrapper(): string {
    return "min-h-screen bg-gray-50";
  }

  createHeading(level: 1 | 2 | 3): string {
    return {
      1: "text-3xl font-bold text-gray-900",
      2: "text-xl font-semibold text-gray-800",
      3: "text-base font-semibold text-gray-700",
    }[level];
  }
}
