"use client";
// PATTERN: Abstract Factory — React context for active theme factory

import React, { createContext, useContext, useMemo } from "react";
import type { IThemeFactory } from "./ThemeFactory";
import { LightThemeFactory } from "./LightThemeFactory";
import { DarkThemeFactory } from "./DarkThemeFactory";

const light = new LightThemeFactory();
const dark = new DarkThemeFactory();

interface ThemeContextValue {
  theme: IThemeFactory;
}

const ThemeContext = createContext<ThemeContextValue>({ theme: light });

export function ThemeProvider({
  children,
  mode = "light",
}: {
  children: React.ReactNode;
  mode?: "light" | "dark";
}) {
  const theme = useMemo(() => (mode === "dark" ? dark : light), [mode]);
  return (
    <ThemeContext.Provider value={{ theme }}>
      {children}
    </ThemeContext.Provider>
  );
}

/** Hook: returns the active IThemeFactory for the current subtree */
export function useTheme(): IThemeFactory {
  return useContext(ThemeContext).theme;
}
