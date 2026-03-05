"use client";
// Client-side cart state — pending bookings before checkout

import React, { createContext, useContext, useReducer, useCallback } from "react";
import type { BookingRequest, RoomDto, HotelSearchResult } from "./types";

export interface CartItem {
  id: string; // local uuid
  hotelId: string;
  hotelName: string;
  roomId: string;
  roomNumber: string;
  category: string;
  checkIn: string;
  checkOut: string;
  nights: number;
  numberOfGuests: number;
  pricePerNight: number;
  estimatedTotal: number;
  currency: string;
  extras: string[];
}

interface CartState {
  items: CartItem[];
}

type CartAction =
  | { type: "ADD"; item: CartItem }
  | { type: "REMOVE"; id: string }
  | { type: "CLEAR" };

function reducer(state: CartState, action: CartAction): CartState {
  switch (action.type) {
    case "ADD":
      return { items: [...state.items, action.item] };
    case "REMOVE":
      return { items: state.items.filter((i) => i.id !== action.id) };
    case "CLEAR":
      return { items: [] };
    default:
      return state;
  }
}

interface CartContextValue {
  items: CartItem[];
  totalItems: number;
  totalPrice: number;
  addItem: (item: CartItem) => void;
  removeItem: (id: string) => void;
  clear: () => void;
  toBookingRequest(item: CartItem, customerId: string): BookingRequest;
}

const CartContext = createContext<CartContextValue>({
  items: [],
  totalItems: 0,
  totalPrice: 0,
  addItem: () => {},
  removeItem: () => {},
  clear: () => {},
  toBookingRequest: () => ({} as BookingRequest),
});

export function CartProvider({ children }: { children: React.ReactNode }) {
  const [state, dispatch] = useReducer(reducer, { items: [] });

  const addItem = useCallback((item: CartItem) => {
    dispatch({ type: "ADD", item });
  }, []);

  const removeItem = useCallback((id: string) => {
    dispatch({ type: "REMOVE", id });
  }, []);

  const clear = useCallback(() => {
    dispatch({ type: "CLEAR" });
  }, []);

  const toBookingRequest = useCallback(
    (item: CartItem, customerId: string): BookingRequest => ({
      customerId,
      hotelId: item.hotelId,
      roomId: item.roomId,
      checkIn: item.checkIn,
      checkOut: item.checkOut,
      numberOfGuests: item.numberOfGuests,
      extras: item.extras,
    }),
    []
  );

  const totalPrice = state.items.reduce((s, i) => s + i.estimatedTotal, 0);

  return (
    <CartContext.Provider
      value={{
        items: state.items,
        totalItems: state.items.length,
        totalPrice,
        addItem,
        removeItem,
        clear,
        toBookingRequest,
      }}
    >
      {children}
    </CartContext.Provider>
  );
}

export function useCart() {
  return useContext(CartContext);
}
