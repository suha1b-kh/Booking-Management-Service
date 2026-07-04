export type BookingStatus = 'Confirmed' | 'Cancelled';

export type RecurrenceFrequency = 'Daily' | 'Weekly' | 'Monthly';

export interface Booking {
  id: string;
  resourceId: string;
  userId: string;
  startDateTime: string;
  endDateTime: string;
  status: BookingStatus;
  recurringSeriesId?: string | null;
}

export interface CreateBookingRequest {
  resourceId: string;
  userId: string;
  startDateTime: string;
  endDateTime: string;
}

export interface RecurringBookingRequest {
  resourceId: string;
  userId: string;
  seriesStartDate: string;
  seriesEndDate: string;
  startTime: string;
  endTime: string;
  frequency: RecurrenceFrequency;
  interval: number;
}

export interface RecurringBookingResult {
  seriesId: string;
  bookings: Booking[];
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}
