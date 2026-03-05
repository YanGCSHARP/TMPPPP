"use client";

import React, { createContext, useContext, useState, useEffect, useCallback } from "react";
import type { AuthResult } from "./types";
import { getToken, setToken, removeToken } from "./api";

interface AuthState {
  user: AuthResult | null;
  isAuthenticated: boolean;
  loading: boolean;
  login: (result: AuthResult) => void;
  logout: () => void;
}

const AuthContext = createContext<AuthState>({
  user: null,
  isAuthenticated: false,
  loading: true,
  login: () => {},
  logout: () => {},
});

export function AuthProvider({ children }: { children: React.ReactNode }) {
  const [user, setUser] = useState<AuthResult | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    // Restore from localStorage on mount
    const token = getToken();
    const saved = localStorage.getItem("user");
    if (token && saved) {
      try {
        const parsed = JSON.parse(saved) as AuthResult;
        // Check expiry
        if (new Date(parsed.expiresAt) > new Date()) {
          setUser(parsed);
        } else {
          removeToken();
          localStorage.removeItem("user");
        }
      } catch {
        removeToken();
        localStorage.removeItem("user");
      }
    }
    setLoading(false);
  }, []);

  const login = useCallback((result: AuthResult) => {
    setToken(result.token);
    localStorage.setItem("user", JSON.stringify(result));
    setUser(result);
  }, []);

  const logout = useCallback(() => {
    removeToken();
    localStorage.removeItem("user");
    setUser(null);
  }, []);

  return (
    <AuthContext.Provider
      value={{
        user,
        isAuthenticated: !!user,
        loading,
        login,
        logout,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  return useContext(AuthContext);
}
