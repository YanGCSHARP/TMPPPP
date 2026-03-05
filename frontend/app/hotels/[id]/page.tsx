"use client";

import { useEffect, useState, FormEvent } from "react";
import { useRouter } from "next/navigation";
import { hotels as hotelsApi, bookings as bookingsApi, reviews as reviewsApi, ApiError } from "@/lib/api";
import type { HotelDetails, RoomDto, ReviewDto, CreateReviewRequest } from "@/lib/types";
import { BookingType, PaymentMethod } from "@/lib/types";
import { useAuth } from "@/lib/auth-context";
import { useToast } from "@/components/Toast";
import StarRating from "@/components/StarRating";

export default function HotelDetailsPage({
  params,
}: {
  params: { id: string };
}) {
  const { id } = params;
  const router = useRouter();
  const { user, isAuthenticated } = useAuth();
  const { toast } = useToast();

  const [hotel, setHotel] = useState<HotelDetails | null>(null);
  const [hotelReviews, setHotelReviews] = useState<ReviewDto[]>([]);
  const [loading, setLoading] = useState(true);

  // Booking modal state
  const [bookingRoom, setBookingRoom] = useState<RoomDto | null>(null);
  const [bookingForm, setBookingForm] = useState({
    checkIn: "",
    checkOut: "",
    numberOfGuests: 1,
    paymentMethod: PaymentMethod.CreditCard,
    useCommand: false,
  });
  const [bookingLoading, setBookingLoading] = useState(false);

  // Review form state
  const [reviewForm, setReviewForm] = useState<CreateReviewRequest>({
    rating: 5,
    comment: "",
  });
  const [reviewLoading, setReviewLoading] = useState(false);

  useEffect(() => {
    async function load() {
      try {
        const [h, r] = await Promise.all([
          hotelsApi.getById(id),
          reviewsApi.getByHotel(id),
        ]);
        setHotel(h);
        setHotelReviews(r);
      } catch (err) {
        const msg = err instanceof ApiError ? err.message : "Failed to load hotel";
        toast(msg, "error");
      } finally {
        setLoading(false);
      }
    }
    load();
  }, [id, toast]);

  /* ── Booking ─────────────────────────────────────────────── */

  async function handleBooking(e: FormEvent) {
    e.preventDefault();
    if (!user?.customerId || !hotel || !bookingRoom) {
      toast("Please log in to book a room", "error");
      return;
    }
    setBookingLoading(true);
    try {
      const payload = {
        customerId: user.customerId,
        hotelId: hotel.hotelId,
        roomId: bookingRoom.roomId,
        checkIn: bookingForm.checkIn,
        checkOut: bookingForm.checkOut,
        numberOfGuests: bookingForm.numberOfGuests,
        type: BookingType.Standard,
        paymentMethod: bookingForm.paymentMethod,
        extras: [] as string[],
        specialRequests: [] as string[],
      };

      const result = bookingForm.useCommand
        ? await bookingsApi.createViaCommand(payload)
        : await bookingsApi.create(payload);

      toast(
        `Booking created! Total: $${result.totalPrice} for ${result.nights} night(s)`,
        "success"
      );
      setBookingRoom(null);
      router.push("/bookings");
    } catch (err) {
      const msg = err instanceof ApiError ? err.message : "Booking failed";
      toast(msg, "error");
    } finally {
      setBookingLoading(false);
    }
  }

  /* ── Review ──────────────────────────────────────────────── */

  async function handleReview(e: FormEvent) {
    e.preventDefault();
    if (!reviewForm.comment.trim()) {
      toast("Please write a comment", "error");
      return;
    }
    setReviewLoading(true);
    try {
      const newReview = await reviewsApi.create(id, reviewForm);
      setHotelReviews((prev) => [newReview, ...prev]);
      setReviewForm({ rating: 5, comment: "" });
      toast("Review posted!", "success");
    } catch (err) {
      const msg = err instanceof ApiError ? err.message : "Failed to post review";
      toast(msg, "error");
    } finally {
      setReviewLoading(false);
    }
  }

  /* ── Render ──────────────────────────────────────────────── */

  if (loading) {
    return (
      <div className="text-center py-20">
        <div className="inline-block h-8 w-8 animate-spin rounded-full border-4 border-primary-600 border-t-transparent" />
      </div>
    );
  }

  if (!hotel) {
    return <p className="text-center text-gray-500 py-20">Hotel not found.</p>;
  }

  const paymentOptions = [
    { value: PaymentMethod.CreditCard, label: "Credit Card" },
    { value: PaymentMethod.DebitCard, label: "Debit Card" },
    { value: PaymentMethod.BankTransfer, label: "Bank Transfer" },
    { value: PaymentMethod.Cash, label: "Cash" },
  ];

  return (
    <div>
      {/* Hotel header */}
      <div className="bg-white rounded-xl shadow-sm p-6 mb-6">
        <div className="flex flex-col md:flex-row md:items-start md:justify-between gap-4">
          <div>
            <h1 className="text-3xl font-bold mb-1">{hotel.name}</h1>
            <p className="text-gray-500 mb-2">
              {hotel.address}, {hotel.city}, {hotel.country}
            </p>
            <StarRating rating={hotel.starRating} size="text-xl" />
          </div>

          <div className="text-right">
            {hotel.reviewCount > 0 && (
              <div className="text-lg font-semibold text-yellow-600">
                ★ {hotel.averageReviewRating.toFixed(1)}
                <span className="text-sm font-normal text-gray-500 ml-1">
                  ({hotel.reviewCount} reviews)
                </span>
              </div>
            )}
          </div>
        </div>

        <p className="mt-4 text-gray-700 leading-relaxed">{hotel.description}</p>
      </div>

      {/* Rooms */}
      <h2 className="text-2xl font-bold mb-4">
        Rooms ({hotel.rooms.length})
      </h2>

      <div className="grid grid-cols-1 lg:grid-cols-2 gap-4 mb-10">
        {hotel.rooms.map((room) => (
          <div
            key={room.roomId}
            className={`bg-white rounded-xl shadow-sm p-5 border-2 ${
              room.isAvailable
                ? "border-transparent hover:border-primary-200"
                : "border-transparent opacity-60"
            } transition-colors`}
          >
            <div className="flex items-start justify-between mb-2">
              <div>
                <h3 className="font-semibold text-lg">
                  Room {room.roomNumber}
                </h3>
                <span className="text-sm text-primary-600 font-medium">
                  {room.category}
                </span>
              </div>
              <p className="text-xl font-bold text-primary-700">
                ${room.pricePerNight}
                <span className="text-sm font-normal text-gray-500">/night</span>
              </p>
            </div>

            <p className="text-sm text-gray-600 mb-2">{room.description}</p>

            <div className="flex flex-wrap gap-2 text-xs mb-3">
              <span className="bg-gray-100 px-2 py-1 rounded">
                Floor {room.floor}
              </span>
              <span className="bg-gray-100 px-2 py-1 rounded">
                Up to {room.maxOccupancy} guests
              </span>
              {room.amenities.map((a) => (
                <span key={a} className="bg-blue-50 text-blue-700 px-2 py-1 rounded">
                  {a}
                </span>
              ))}
            </div>

            {room.isAvailable ? (
              <button
                onClick={() => {
                  if (!isAuthenticated) {
                    toast("Please log in to book a room", "error");
                    router.push("/auth/login");
                    return;
                  }
                  setBookingRoom(room);
                }}
                className="w-full py-2 bg-primary-600 text-white rounded-lg text-sm font-medium hover:bg-primary-700 transition-colors"
              >
                Book This Room
              </button>
            ) : (
              <p className="text-center text-sm text-red-500 font-medium py-2">
                Not Available
              </p>
            )}
          </div>
        ))}
      </div>

      {/* ── Booking Modal ──────────────────────────────────── */}
      {bookingRoom && (
        <div className="fixed inset-0 bg-black/50 z-50 flex items-center justify-center p-4">
          <div className="bg-white rounded-2xl shadow-xl max-w-md w-full p-6">
            <div className="flex items-center justify-between mb-4">
              <h3 className="text-xl font-bold">
                Book Room {bookingRoom.roomNumber}
              </h3>
              <button
                onClick={() => setBookingRoom(null)}
                className="text-gray-400 hover:text-gray-600 text-xl"
              >
                ✕
              </button>
            </div>

            <p className="text-sm text-gray-500 mb-4">
              {bookingRoom.category} · ${bookingRoom.pricePerNight}/night ·
              Up to {bookingRoom.maxOccupancy} guests
            </p>

            <form onSubmit={handleBooking} className="space-y-4">
              <div className="grid grid-cols-2 gap-4">
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">
                    Check-in *
                  </label>
                  <input
                    type="date"
                    required
                    value={bookingForm.checkIn}
                    onChange={(e) =>
                      setBookingForm((p) => ({ ...p, checkIn: e.target.value }))
                    }
                    className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-primary-500 focus:border-transparent outline-none text-sm"
                  />
                </div>
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">
                    Check-out *
                  </label>
                  <input
                    type="date"
                    required
                    value={bookingForm.checkOut}
                    onChange={(e) =>
                      setBookingForm((p) => ({ ...p, checkOut: e.target.value }))
                    }
                    className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-primary-500 focus:border-transparent outline-none text-sm"
                  />
                </div>
              </div>

              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">
                  Guests *
                </label>
                <input
                  type="number"
                  required
                  min={1}
                  max={bookingRoom.maxOccupancy}
                  value={bookingForm.numberOfGuests}
                  onChange={(e) =>
                    setBookingForm((p) => ({
                      ...p,
                      numberOfGuests: Number(e.target.value),
                    }))
                  }
                  className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-primary-500 focus:border-transparent outline-none text-sm"
                />
              </div>

              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">
                  Payment Method
                </label>
                <select
                  value={bookingForm.paymentMethod}
                  onChange={(e) =>
                    setBookingForm((p) => ({
                      ...p,
                      paymentMethod: Number(e.target.value) as PaymentMethod,
                    }))
                  }
                  className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-primary-500 focus:border-transparent outline-none text-sm"
                >
                  {paymentOptions.map((o) => (
                    <option key={o.value} value={o.value}>
                      {o.label}
                    </option>
                  ))}
                </select>
              </div>

              <div className="flex items-center gap-2">
                <input
                  type="checkbox"
                  id="useCommand"
                  checked={bookingForm.useCommand}
                  onChange={(e) =>
                    setBookingForm((p) => ({
                      ...p,
                      useCommand: e.target.checked,
                    }))
                  }
                  className="rounded border-gray-300"
                />
                <label htmlFor="useCommand" className="text-sm text-gray-600">
                  Use Command pattern (with Undo support)
                </label>
              </div>

              <div className="flex gap-3">
                <button
                  type="button"
                  onClick={() => setBookingRoom(null)}
                  className="flex-1 py-2.5 bg-gray-100 text-gray-700 rounded-lg font-medium hover:bg-gray-200 transition-colors"
                >
                  Cancel
                </button>
                <button
                  type="submit"
                  disabled={bookingLoading}
                  className="flex-1 py-2.5 bg-primary-600 text-white rounded-lg font-medium hover:bg-primary-700 disabled:opacity-50 transition-colors"
                >
                  {bookingLoading ? "Booking..." : "Confirm Booking"}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}

      {/* ── Reviews ────────────────────────────────────────── */}
      <h2 className="text-2xl font-bold mb-4">
        Reviews ({hotelReviews.length})
      </h2>

      {/* Review form */}
      {isAuthenticated && (
        <form
          onSubmit={handleReview}
          className="bg-white rounded-xl shadow-sm p-5 mb-6"
        >
          <h3 className="font-semibold mb-3">Leave a Review</h3>

          <div className="flex items-center gap-3 mb-3">
            <label className="text-sm font-medium text-gray-700">Rating:</label>
            <div className="flex gap-1">
              {[1, 2, 3, 4, 5].map((star) => (
                <button
                  key={star}
                  type="button"
                  onClick={() =>
                    setReviewForm((p) => ({ ...p, rating: star }))
                  }
                  className={`text-2xl transition-colors ${
                    star <= reviewForm.rating
                      ? "text-yellow-400"
                      : "text-gray-300 hover:text-yellow-200"
                  }`}
                >
                  ★
                </button>
              ))}
            </div>
          </div>

          <textarea
            value={reviewForm.comment}
            onChange={(e) =>
              setReviewForm((p) => ({ ...p, comment: e.target.value }))
            }
            rows={3}
            placeholder="Write your review..."
            className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-primary-500 focus:border-transparent outline-none resize-none mb-3"
          />

          <button
            type="submit"
            disabled={reviewLoading}
            className="px-5 py-2 bg-primary-600 text-white rounded-lg text-sm font-medium hover:bg-primary-700 disabled:opacity-50 transition-colors"
          >
            {reviewLoading ? "Posting..." : "Post Review"}
          </button>
        </form>
      )}

      {/* Review list */}
      {hotelReviews.length === 0 ? (
        <p className="text-gray-500 text-center py-8">No reviews yet.</p>
      ) : (
        <div className="space-y-4">
          {hotelReviews.map((r) => (
            <div key={r.reviewId} className="bg-white rounded-xl shadow-sm p-5">
              <div className="flex items-center justify-between mb-2">
                <div className="flex items-center gap-2">
                  <div className="w-8 h-8 bg-primary-100 text-primary-700 rounded-full flex items-center justify-center font-semibold text-sm">
                    {r.customerName?.[0]?.toUpperCase() || "?"}
                  </div>
                  <span className="font-medium text-sm">{r.customerName}</span>
                </div>
                <div className="flex items-center gap-2 text-sm">
                  <StarRating rating={r.rating} size="text-sm" />
                  <span className="text-gray-400">
                    {new Date(r.createdAt).toLocaleDateString()}
                  </span>
                </div>
              </div>
              <p className="text-gray-700 text-sm">{r.comment}</p>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
