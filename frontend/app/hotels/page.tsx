"use client";

import { useState, FormEvent } from "react";
import Link from "next/link";
import { hotels as hotelsApi, ApiError } from "@/lib/api";
import type { HotelSearchResult, HotelSearchRequest } from "@/lib/types";
import StarRating from "@/components/StarRating";
import { useToast } from "@/components/Toast";

export default function HotelsPage() {
  const { toast } = useToast();

  const [filters, setFilters] = useState<HotelSearchRequest>({
    city: "",
    checkIn: "",
    checkOut: "",
    guests: undefined,
    minStars: undefined,
    maxStars: undefined,
    minPrice: undefined,
    maxPrice: undefined,
  });
  const [results, setResults] = useState<HotelSearchResult[]>([]);
  const [loading, setLoading] = useState(false);
  const [searched, setSearched] = useState(false);

  function set(field: keyof HotelSearchRequest, value: string) {
    setFilters((prev) => ({
      ...prev,
      [field]: value === "" ? undefined : value,
    }));
  }

  async function handleSearch(e: FormEvent) {
    e.preventDefault();
    setLoading(true);
    setSearched(true);
    try {
      const data = await hotelsApi.search(filters);
      setResults(data);
      if (data.length === 0) toast("No hotels found for your criteria", "info");
    } catch (err) {
      const msg = err instanceof ApiError ? err.message : "Search failed";
      toast(msg, "error");
    } finally {
      setLoading(false);
    }
  }

  return (
    <div>
      <h1 className="text-3xl font-bold mb-6">Find Your Perfect Hotel</h1>

      {/* Search Form */}
      <form
        onSubmit={handleSearch}
        className="bg-white rounded-xl shadow-sm p-6 mb-8"
      >
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
          {/* City */}
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              City
            </label>
            <input
              type="text"
              value={filters.city || ""}
              onChange={(e) => set("city", e.target.value)}
              className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-primary-500 focus:border-transparent outline-none"
              placeholder="e.g. Paris"
            />
          </div>

          {/* Check-in */}
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              Check-in
            </label>
            <input
              type="date"
              value={filters.checkIn || ""}
              onChange={(e) => set("checkIn", e.target.value)}
              className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-primary-500 focus:border-transparent outline-none"
            />
          </div>

          {/* Check-out */}
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              Check-out
            </label>
            <input
              type="date"
              value={filters.checkOut || ""}
              onChange={(e) => set("checkOut", e.target.value)}
              className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-primary-500 focus:border-transparent outline-none"
            />
          </div>

          {/* Guests */}
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              Guests
            </label>
            <input
              type="number"
              min={1}
              max={20}
              value={filters.guests ?? ""}
              onChange={(e) => set("guests", e.target.value)}
              className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-primary-500 focus:border-transparent outline-none"
              placeholder="2"
            />
          </div>
        </div>

        {/* Advanced filters row */}
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4 mt-4">
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              Min Stars
            </label>
            <select
              value={filters.minStars ?? ""}
              onChange={(e) => set("minStars", e.target.value)}
              className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-primary-500 focus:border-transparent outline-none"
            >
              <option value="">Any</option>
              {[1, 2, 3, 4, 5].map((s) => (
                <option key={s} value={s}>
                  {s}★
                </option>
              ))}
            </select>
          </div>

          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              Max Stars
            </label>
            <select
              value={filters.maxStars ?? ""}
              onChange={(e) => set("maxStars", e.target.value)}
              className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-primary-500 focus:border-transparent outline-none"
            >
              <option value="">Any</option>
              {[1, 2, 3, 4, 5].map((s) => (
                <option key={s} value={s}>
                  {s}★
                </option>
              ))}
            </select>
          </div>

          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              Min Price / night
            </label>
            <input
              type="number"
              min={0}
              value={filters.minPrice ?? ""}
              onChange={(e) => set("minPrice", e.target.value)}
              className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-primary-500 focus:border-transparent outline-none"
              placeholder="$0"
            />
          </div>

          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              Max Price / night
            </label>
            <input
              type="number"
              min={0}
              value={filters.maxPrice ?? ""}
              onChange={(e) => set("maxPrice", e.target.value)}
              className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-primary-500 focus:border-transparent outline-none"
              placeholder="$1000"
            />
          </div>
        </div>

        <button
          type="submit"
          disabled={loading}
          className="mt-4 px-6 py-2.5 bg-primary-600 text-white rounded-lg font-medium hover:bg-primary-700 disabled:opacity-50 transition-colors"
        >
          {loading ? "Searching..." : "Search Hotels"}
        </button>
      </form>

      {/* Results */}
      {loading && (
        <div className="text-center py-12">
          <div className="inline-block h-8 w-8 animate-spin rounded-full border-4 border-primary-600 border-t-transparent" />
        </div>
      )}

      {!loading && searched && results.length === 0 && (
        <p className="text-center text-gray-500 py-12">
          No hotels found. Try different search criteria.
        </p>
      )}

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
        {results.map((hotel) => (
          <div
            key={hotel.hotelId}
            className="bg-white rounded-xl shadow-sm overflow-hidden hover:shadow-md transition-shadow"
          >
            {/* Placeholder image */}
            <div className="h-40 bg-gradient-to-br from-primary-400 to-primary-600 flex items-center justify-center">
              <span className="text-5xl">🏨</span>
            </div>

            <div className="p-5">
              <div className="flex items-start justify-between mb-2">
                <h3 className="text-lg font-semibold text-gray-900 leading-tight">
                  {hotel.name}
                </h3>
                <StarRating rating={hotel.starRating} size="text-sm" />
              </div>

              <p className="text-sm text-gray-500 mb-1">
                {hotel.city}, {hotel.country}
              </p>

              <p className="text-sm text-gray-600 mb-3 line-clamp-2">
                {hotel.description}
              </p>

              <div className="flex items-center justify-between text-sm mb-3">
                <span className="text-gray-500">
                  {hotel.availableRoomsCount} rooms available
                </span>
                {hotel.reviewCount > 0 && (
                  <span className="text-yellow-600 font-medium">
                    ★ {hotel.averageReviewRating.toFixed(1)} ({hotel.reviewCount})
                  </span>
                )}
              </div>

              <div className="flex items-center justify-between">
                <p className="text-xl font-bold text-primary-700">
                  ${hotel.minPricePerNight}
                  <span className="text-sm font-normal text-gray-500">
                    /night
                  </span>
                </p>
                <Link
                  href={`/hotels/${hotel.hotelId}`}
                  className="px-4 py-2 bg-primary-600 text-white text-sm rounded-lg hover:bg-primary-700 transition-colors"
                >
                  View Details
                </Link>
              </div>
            </div>
          </div>
        ))}
      </div>
    </div>
  );
}
