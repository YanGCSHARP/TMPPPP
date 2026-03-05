const API_BASE = process.env.NEXT_PUBLIC_API_BASE_URL || "http://localhost:5000";

/* ── Token helpers ─────────────────────────────────────────── */

export function getToken(): string | null {
  if (typeof window === "undefined") return null;
  return localStorage.getItem("token");
}

export function setToken(token: string) {
  localStorage.setItem("token", token);
}

export function removeToken() {
  localStorage.removeItem("token");
}

/* ── Generic fetcher ───────────────────────────────────────── */

export class ApiError extends Error {
  status: number;
  body: unknown;
  constructor(status: number, body: unknown) {
    const msg =
      typeof body === "object" && body && "error" in body
        ? (body as { error: string }).error
        : `Request failed with status ${status}`;
    super(msg);
    this.status = status;
    this.body = body;
  }
}

async function request<T>(
  path: string,
  options: RequestInit = {}
): Promise<T> {
  const token = getToken();
  const headers: Record<string, string> = {
    "Content-Type": "application/json",
    ...(options.headers as Record<string, string>),
  };
  if (token) {
    headers["Authorization"] = `Bearer ${token}`;
  }

  const res = await fetch(`${API_BASE}${path}`, {
    ...options,
    headers,
  });

  if (res.status === 204) return undefined as T;

  const contentType = res.headers.get("content-type") || "";
  const body = contentType.includes("application/json")
    ? await res.json()
    : await res.text();

  if (!res.ok) throw new ApiError(res.status, body);

  return body as T;
}

/* ── Auth ───────────────────────────────────────────────────── */

import type {
  RegisterRequest,
  LoginRequest,
  AuthResult,
  HotelSearchRequest,
  HotelSearchResult,
  HotelDetails,
  BookingRequest,
  BookingConfirmation,
  CancelBookingRequest,
  ModifyDatesRequest,
  ReviewDto,
  CreateReviewRequest,
  UserProfile,
  ChangePasswordRequest,
  UpdateProfileRequest,
  RepeatBookingRequest,
  HotelConfigDto,
  UpdateConfigRequest,
  PricingPreviewDto,
  RoomCreatedDto,
  PackagePreviewDto,
  CreateRoomRequest,
  CreatePackageRequest,
  AdminBookingAction,
} from "./types";

export const auth = {
  register: (data: RegisterRequest) =>
    request<AuthResult>("/api/auth/register", {
      method: "POST",
      body: JSON.stringify(data),
    }),
  login: (data: LoginRequest) =>
    request<AuthResult>("/api/auth/login", {
      method: "POST",
      body: JSON.stringify(data),
    }),
};

/* ── Hotels ─────────────────────────────────────────────────── */

export const hotels = {
  search: (params: HotelSearchRequest) => {
    const qs = new URLSearchParams();
    Object.entries(params).forEach(([k, v]) => {
      if (v !== undefined && v !== null && v !== "") qs.set(k, String(v));
    });
    return request<HotelSearchResult[]>(`/api/hotels/search?${qs.toString()}`);
  },
  getById: (id: string) => request<HotelDetails>(`/api/hotels/${id}`),
};

/* ── Bookings ───────────────────────────────────────────────── */

export const bookings = {
  getMy: () => request<BookingConfirmation[]>("/api/bookings/my"),
  getById: (id: string) => request<BookingConfirmation>(`/api/bookings/${id}`),
  create: (data: BookingRequest) =>
    request<BookingConfirmation>("/api/bookings", {
      method: "POST",
      body: JSON.stringify(data),
    }),
  createViaCommand: (data: BookingRequest) =>
    request<BookingConfirmation>("/api/bookings/command", {
      method: "POST",
      body: JSON.stringify(data),
    }),
  cancel: (id: string, data?: CancelBookingRequest) =>
    request<void>(`/api/bookings/${id}/cancel`, {
      method: "POST",
      body: JSON.stringify(data ?? { reason: "Cancelled by user" }),
    }),
  modifyDates: (id: string, data: ModifyDatesRequest) =>
    request<void>(`/api/bookings/${id}/modify-dates`, {
      method: "POST",
      body: JSON.stringify(data),
    }),
  undo: () =>
    request<void>("/api/bookings/undo", { method: "POST" }),
  // PATTERN: Prototype — repeat booking with new dates (clone via backend)
  repeat: (id: string, data: RepeatBookingRequest) =>
    request<BookingConfirmation>(`/api/bookings/${id}/repeat`, {
      method: "POST",
      body: JSON.stringify(data),
    }),
  // PATTERN: Factory Method — create via BookingFactory
  createViaFactory: (data: BookingRequest) =>
    request<BookingConfirmation>("/api/bookings/factory", {
      method: "POST",
      body: JSON.stringify(data),
    }),
};

/* ── Admin: Config (Singleton) ──────────────────────────────── */

export const adminConfig = {
  get: () => request<HotelConfigDto>("/api/admin/config"),
  update: (data: UpdateConfigRequest) =>
    request<HotelConfigDto>("/api/admin/config", {
      method: "PUT",
      body: JSON.stringify(data),
    }),
};

/* ── Admin: Pricing (Decorator + Strategy + Proxy) ─────────── */

export const adminPricing = {
  preview: (bookingId: string) =>
    request<PricingPreviewDto>("/api/admin/pricing/preview", {
      method: "POST",
      body: JSON.stringify({ bookingId }),
    }),
  clearCache: () =>
    request<{ message: string; entriesCleared: number }>(
      "/api/admin/pricing/clear-cache",
      { method: "POST" }
    ),
};

/* ── Admin: Rooms (Abstract Factory + Composite) ────────────── */

export const adminRooms = {
  create: (data: CreateRoomRequest) =>
    request<RoomCreatedDto>("/api/admin/rooms/create", {
      method: "POST",
      body: JSON.stringify(data),
    }),
  previewPackage: (data: CreatePackageRequest) =>
    request<PackagePreviewDto>("/api/admin/rooms/package", {
      method: "POST",
      body: JSON.stringify(data),
    }),
};

/* ── Admin: Bookings (State + Command) ──────────────────────── */

export const adminBookings = {
  getAll: () => request<BookingConfirmation[]>("/api/admin/bookings"),
  checkIn: (id: string) =>
    request<AdminBookingAction>(`/api/admin/bookings/${id}/check-in`, {
      method: "POST",
    }),
  checkOut: (id: string) =>
    request<AdminBookingAction>(`/api/admin/bookings/${id}/check-out`, {
      method: "POST",
    }),
  forceCancel: (id: string, reason?: string) =>
    request<AdminBookingAction>(`/api/admin/bookings/${id}/force-cancel`, {
      method: "POST",
      body: JSON.stringify({ reason: reason ?? "Admin cancellation" }),
    }),
  undo: () =>
    request<void>("/api/admin/bookings/undo", { method: "POST" }),
  getPrototypes: () =>
    request<string[]>("/api/admin/bookings/prototypes"),
};

/* ── Admin: Hotels (CRUD) ───────────────────────────────────── */

export interface AdminHotel {
  hotelId: string;
  name: string;
  city: string;
  country: string;
  starRating: number;
  description: string;
  address: string;
}

export interface CreateAdminHotelRequest {
  name: string;
  city: string;
  country: string;
  address?: string;
  description?: string;
  starRating?: number;
}

export const adminHotels = {
  getAll: () => request<AdminHotel[]>("/api/admin/hotels"),
  getById: (id: string) => request<AdminHotel>(`/api/admin/hotels/${id}`),
  create: (data: CreateAdminHotelRequest) =>
    request<AdminHotel>("/api/admin/hotels", {
      method: "POST",
      body: JSON.stringify(data),
    }),
  delete: (id: string) =>
    request<void>(`/api/admin/hotels/${id}`, { method: "DELETE" }),
};

/* ── Reviews ────────────────────────────────────────────────── */

export const reviews = {
  getByHotel: (hotelId: string) =>
    request<ReviewDto[]>(`/api/hotels/${hotelId}/reviews`),
  create: (hotelId: string, data: CreateReviewRequest) =>
    request<ReviewDto>(`/api/hotels/${hotelId}/reviews`, {
      method: "POST",
      body: JSON.stringify(data),
    }),
};

/* ── Users ──────────────────────────────────────────────────── */

export const users = {
  getMe: () => request<UserProfile>("/api/users/me"),
  changePassword: (data: ChangePasswordRequest) =>
    request<void>("/api/users/me/password", {
      method: "PUT",
      body: JSON.stringify(data),
    }),
  updateProfile: (data: UpdateProfileRequest) =>
    request<void>("/api/users/me/profile", {
      method: "PUT",
      body: JSON.stringify(data),
    }),
};
