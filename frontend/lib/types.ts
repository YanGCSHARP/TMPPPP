/* ── Enums ──────────────────────────────────────────────────── */

export enum UserRole {
  Guest = 0,
  Client = 1,
  Receptionist = 2,
  Manager = 3,
  Admin = 4,
}

export enum BookingType {
  Standard = 0,
  Group = 1,
  Corporate = 2,
}

export enum BookingStatus {
  New = 0,
  PendingPayment = 1,
  Confirmed = 2,
  CheckedIn = 3,
  CheckedOut = 4,
  Cancelled = 5,
}

export enum PaymentMethod {
  CreditCard = 0,
  DebitCard = 1,
  BankTransfer = 2,
  Cash = 3,
}

/* ── Auth ───────────────────────────────────────────────────── */

export interface RegisterRequest {
  email: string;
  username: string;
  password: string;
  fullName?: string;
  phone?: string;
}

export interface LoginRequest {
  emailOrUsername: string;
  password: string;
}

export interface AuthResult {
  userId: string;
  username: string;
  email: string;
  role: UserRole;
  customerId?: string;
  token: string;
  expiresAt: string;
}

/* ── Hotels ─────────────────────────────────────────────────── */

export interface HotelSearchRequest {
  city?: string;
  checkIn?: string;
  checkOut?: string;
  minStars?: number;
  maxStars?: number;
  minPrice?: number;
  maxPrice?: number;
  guests?: number;
}

export interface HotelSearchResult {
  hotelId: string;
  name: string;
  city: string;
  country: string;
  starRating: number;
  description: string;
  minPricePerNight: number;
  currency: string;
  availableRoomsCount: number;
  averageReviewRating: number;
  reviewCount: number;
}

export interface RoomDto {
  roomId: string;
  roomNumber: string;
  floor: number;
  category: string;
  description: string;
  pricePerNight: number;
  currency: string;
  maxOccupancy: number;
  isAvailable: boolean;
  amenities: string[];
}

export interface HotelDetails {
  hotelId: string;
  name: string;
  address: string;
  city: string;
  country: string;
  starRating: number;
  description: string;
  averageReviewRating: number;
  reviewCount: number;
  rooms: RoomDto[];
}

/* ── Bookings ───────────────────────────────────────────────── */

export interface BookingRequest {
  customerId: string;
  hotelId: string;
  roomId: string;
  checkIn: string;
  checkOut: string;
  numberOfGuests: number;
  type?: BookingType;
  paymentMethod?: PaymentMethod;
  extras?: string[];
  specialRequests?: string[];
  promoCode?: string;
}

export interface BookingConfirmation {
  bookingId: string;
  customerId: string;
  roomId: string;
  checkIn: string;
  checkOut: string;
  nights: number;
  numberOfGuests: number;
  totalPrice: number;
  currency: string;
  status: BookingStatus;
  type: BookingType;
  discountPercent: number;
  extras: string[];
  paymentTransactionId?: string;
  createdAt: string;
}

export interface CancelBookingRequest {
  reason?: string;
}

export interface ModifyDatesRequest {
  newCheckIn: string;
  newCheckOut: string;
}

/* ── Reviews ────────────────────────────────────────────────── */

export interface ReviewDto {
  reviewId: string;
  hotelId: string;
  customerId: string;
  customerName: string;
  rating: number;
  comment: string;
  createdAt: string;
}

export interface CreateReviewRequest {
  rating: number;
  comment: string;
}

/* ── Users / Profile ────────────────────────────────────────── */

export interface UserProfile {
  userId: string;
  username: string;
  email: string;
  role: string;
  customerId?: string;
  firstName?: string;
  lastName?: string;
  phone?: string;
  loyaltyPoints: number;
  createdAt: string;
}

export interface ChangePasswordRequest {
  currentPassword: string;
  newPassword: string;
}

export interface UpdateProfileRequest {
  firstName: string;
  lastName: string;
  phone?: string;
}

/* ── Prototype ──────────────────────────────────────────────── */

export interface RepeatBookingRequest {
  newCheckIn: string;
  newCheckOut: string;
}

/* ── Admin: Config (Singleton) ──────────────────────────────── */

export interface HotelConfigDto {
  hotelChainName: string;
  defaultCurrency: string;
  taxRate: number;
  timeZoneId: string;
  maxBookingDays: number;
  maxGuestsPerRoom: number;
}

export interface UpdateConfigRequest {
  hotelChainName?: string;
  defaultCurrency?: string;
  taxRate?: number;
  timeZoneId?: string;
  maxBookingDays?: number;
  maxGuestsPerRoom?: number;
}

/* ── Admin: Pricing (Decorator + Strategy) ──────────────────── */

export interface PricingStepDto {
  step: string;
  amount: number;
}

export interface PricingPreviewDto {
  bookingId: string;
  nights: number;
  currency: string;
  steps: PricingStepDto[];
  fullPipelineTotal: number;
  baseWithTaxTotal: number;
}

/* ── Admin: Rooms (Abstract Factory + Composite) ────────────── */

export interface CreateRoomRequest {
  hotelId: string;
  roomNumber: string;
  floor: number;
  category?: "luxury" | "budget";
}

export interface RoomCreatedDto {
  roomId: string;
  roomNumber: string;
  category: string;
  floor: number;
  basePrice: number;
  currency: string;
  pricingPolicy: string;
  cancellationPolicy: string;
  amenities: string[];
  description: string;
}

export interface ServiceItemRequest {
  name: string;
  pricePerNight: number;
}

export interface CreatePackageRequest {
  roomId: string;
  packageName: string;
  services: ServiceItemRequest[];
}

export interface PackagePreviewDto {
  packageName: string;
  totalPricePerNight: number;
  currency: string;
  description: string;
  componentCount: number;
}

/* ── Admin: Bookings (State + Command) ──────────────────────── */

export interface AdminBookingAction {
  bookingId: string;
  newStatus: string;
  message: string;
}
