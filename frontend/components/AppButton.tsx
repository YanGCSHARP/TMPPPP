"use client";
// PATTERN: Factory Method — AppButton uses ButtonFactory + active theme

import React from "react";
import { useTheme } from "@/lib/ui-factory/ThemeContext";
import { buttonClass } from "@/lib/ui-factory/ButtonFactory";
import type { ButtonVariant, ButtonSize } from "@/lib/ui-factory/ThemeFactory";

interface AppButtonProps extends React.ButtonHTMLAttributes<HTMLButtonElement> {
  variant?: ButtonVariant;
  size?: ButtonSize;
  loading?: boolean;
  children: React.ReactNode;
}

export function AppButton({
  variant = "primary",
  size = "md",
  loading = false,
  disabled,
  children,
  className = "",
  ...rest
}: AppButtonProps) {
  // PATTERN: Factory Method — theme factory produces correct className
  const theme = useTheme();
  const cls = theme.createButton(variant, size);
  const isDisabled = disabled || loading;

  return (
    <button
      {...rest}
      disabled={isDisabled}
      className={`${cls.base} ${isDisabled ? cls.disabled : ""} ${className}`}
    >
      {loading ? (
        <span className="inline-block w-4 h-4 border-2 border-current border-t-transparent rounded-full animate-spin" />
      ) : null}
      {children}
    </button>
  );
}
