/**
 * ══════════════════════════════════════════════════════════════
 *  PATTERN: ABSTRACT FACTORY — UI Theme Components
 * ══════════════════════════════════════════════════════════════
 *
 *  IThemeFactory produces a family of consistent CSS class-sets
 *  for UI components.  Concrete implementations:
 *    • LightThemeFactory  — public site (white / primary-blue)
 *    • DarkThemeFactory   — admin panel (dark-gray / indigo)
 *
 *  Pages import useTheme() and call factory.createButton() etc.
 *  instead of hard-coding Tailwind classes.
 * ══════════════════════════════════════════════════════════════
 */

export type ButtonVariant =
  | "primary"
  | "secondary"
  | "danger"
  | "ghost"
  | "outline"
  | "success";

export type ButtonSize = "sm" | "md" | "lg";

export interface ButtonClasses {
  base: string;
  disabled: string;
}

export interface IThemeFactory {
  /** Identifier for debugging / switching */
  readonly name: string;

  // PATTERN: Abstract Factory — each method creates one product family member

  /** Returns Tailwind classes for a button variant + size */
  createButton(variant: ButtonVariant, size?: ButtonSize): ButtonClasses;

  /** Returns Tailwind classes for a card container */
  createCard(elevated?: boolean): string;

  /** Returns Tailwind classes for a text input */
  createInput(): string;

  /** Returns Tailwind classes for a badge/status chip */
  createBadge(
    color: "green" | "yellow" | "red" | "blue" | "gray" | "purple"
  ): string;

  /** Returns Tailwind classes for the page layout wrapper */
  createPageWrapper(): string;

  /** Returns Tailwind classes for section headings */
  createHeading(level: 1 | 2 | 3): string;
}
