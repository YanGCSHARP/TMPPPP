/**
 * ══════════════════════════════════════════════════════════════
 *  PATTERN: FACTORY METHOD — Button Creation by Variant
 * ══════════════════════════════════════════════════════════════
 *
 *  ButtonFactory.create() is the factory method.
 *  Subclasses (SubmitButtonFactory, CancelButtonFactory, etc.)
 *  override createButtonConfig() to configure variant/label/icon.
 *
 *  Usage:
 *    const btn = new SubmitButtonFactory().create(theme);
 *    <button className={btn.className}>{btn.label}</button>
 * ══════════════════════════════════════════════════════════════
 */

import type { IThemeFactory, ButtonVariant, ButtonSize } from "./ThemeFactory";

export interface ButtonConfig {
  className: string;
  disabledClassName: string;
  label: string;
  type: "button" | "submit" | "reset";
}

// Abstract creator — declares the factory method
export abstract class ButtonFactory {
  /** Factory method — subclasses override to supply variant/label/size */
  protected abstract createButtonConfig(): {
    variant: ButtonVariant;
    size: ButtonSize;
    label: string;
    type: "button" | "submit" | "reset";
  };

  /** Template: calls factory method then applies theme */
  create(theme: IThemeFactory): ButtonConfig {
    const { variant, size, label, type } = this.createButtonConfig();
    const classes = theme.createButton(variant, size);
    return {
      className: classes.base,
      disabledClassName: `${classes.base} ${classes.disabled}`,
      label,
      type,
    };
  }
}

// ── Concrete Creators ─────────────────────────────────────────

export class SubmitButtonFactory extends ButtonFactory {
  protected createButtonConfig() {
    return { variant: "primary" as ButtonVariant, size: "md" as ButtonSize, label: "Submit", type: "submit" as const };
  }
}

export class CancelButtonFactory extends ButtonFactory {
  protected createButtonConfig() {
    return { variant: "secondary" as ButtonVariant, size: "md" as ButtonSize, label: "Cancel", type: "button" as const };
  }
}

export class DangerButtonFactory extends ButtonFactory {
  protected createButtonConfig() {
    return { variant: "danger" as ButtonVariant, size: "md" as ButtonSize, label: "Delete", type: "button" as const };
  }
}

export class GhostButtonFactory extends ButtonFactory {
  protected createButtonConfig() {
    return { variant: "ghost" as ButtonVariant, size: "sm" as ButtonSize, label: "Action", type: "button" as const };
  }
}

export class OutlineButtonFactory extends ButtonFactory {
  protected createButtonConfig() {
    return { variant: "outline" as ButtonVariant, size: "md" as ButtonSize, label: "View", type: "button" as const };
  }
}

export class SuccessButtonFactory extends ButtonFactory {
  protected createButtonConfig() {
    return { variant: "success" as ButtonVariant, size: "md" as ButtonSize, label: "Confirm", type: "button" as const };
  }
}

// ── Static convenience helper ─────────────────────────────────

/**
 * Quick factory: get button className by variant without subclassing.
 * Useful inside JSX where you just need the class string.
 */
export function buttonClass(
  theme: IThemeFactory,
  variant: ButtonVariant,
  size: ButtonSize = "md",
  extra = ""
): string {
  const cls = theme.createButton(variant, size);
  return `${cls.base} ${extra}`.trim();
}

export function buttonDisabledClass(
  theme: IThemeFactory,
  variant: ButtonVariant,
  size: ButtonSize = "md"
): string {
  const cls = theme.createButton(variant, size);
  return `${cls.base} ${cls.disabled}`;
}
