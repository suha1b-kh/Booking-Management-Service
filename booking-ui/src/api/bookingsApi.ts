import type { Booking, CreateBookingRequest, PagedResult, RecurringBookingRequest, RecurringBookingResult } from '../types/booking';
import type { AuditLog } from '../types/audit';

const BASE = import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5000';

export interface BookingFilters {
  from?: string;
  to?: string;
  includeCancelled?: boolean;
  page?: number;
  pageSize?: number;
}

export interface AuditFilters {
  bookingId?: string;
  page?: number;
  pageSize?: number;
}

export class ApiError extends Error {
  status: number;

  constructor(status: number, message: string) {
    super(message);
    this.status = status;
  }
}

async function handle<T>(res: Response): Promise<T> {
  if (res.status === 204) return undefined as T;

  if (!res.ok) {
    let message = `Request failed (${res.status})`;
    try {
      const body = await res.json();
      if (body?.message) message = body.message;
    } catch {
      // response wasn't JSON, keep the generic message
    }
    throw new ApiError(res.status, message);
  }

  return res.json() as Promise<T>;
}

export function getBookings(resourceId: string, filters: BookingFilters = {}): Promise<PagedResult<Booking>> {
  const params = new URLSearchParams();
  if (resourceId) params.set('resourceId', resourceId);
  if (filters.from) params.set('from', filters.from);
  if (filters.to) params.set('to', filters.to);
  params.set('includeCancelled', String(filters.includeCancelled ?? true));
  if (filters.page) params.set('page', String(filters.page));
  if (filters.pageSize) params.set('pageSize', String(filters.pageSize));

  return fetch(`${BASE}/api/bookings?${params.toString()}`).then(handle<PagedResult<Booking>>);
}

export function getBookingById(id: string): Promise<Booking> {
  return fetch(`${BASE}/api/bookings/${id}`).then(handle<Booking>);
}

export function createBooking(payload: CreateBookingRequest): Promise<Booking> {
  return fetch(`${BASE}/api/bookings`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(payload),
  }).then(handle<Booking>);
}

export function cancelBooking(id: string): Promise<void> {
  return fetch(`${BASE}/api/bookings/${id}/cancel`, { method: 'POST' }).then(handle<void>);
}

export function getResources(): Promise<string[]> {
  return fetch(`${BASE}/api/resources`).then(handle<string[]>);
}

export function createRecurringBooking(payload: RecurringBookingRequest): Promise<RecurringBookingResult> {
  return fetch(`${BASE}/api/bookings/recurring`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(payload),
  }).then(handle<RecurringBookingResult>);
}

export function getAuditLogs(filters: AuditFilters = {}): Promise<PagedResult<AuditLog>> {
  const params = new URLSearchParams();
  if (filters.bookingId) params.set('bookingId', filters.bookingId);
  if (filters.page) params.set('page', String(filters.page));
  if (filters.pageSize) params.set('pageSize', String(filters.pageSize));

  return fetch(`${BASE}/api/audit?${params.toString()}`).then(handle<PagedResult<AuditLog>>);
}

export function getAuditLogById(id: string): Promise<AuditLog> {
  return fetch(`${BASE}/api/audit/${id}`).then(handle<AuditLog>);
}
