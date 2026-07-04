export type BookingStatus = 'Confirmed' | 'Cancelled';

export interface Booking {
  id: string;
  resourceId: string;
  userId: string;
  startDateTime: string;
  endDateTime: string;
  status: BookingStatus;
}

export interface CreateBookingRequest {
  resourceId: string;
  userId: string;
  startDateTime: string;
  endDateTime: string;
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}
