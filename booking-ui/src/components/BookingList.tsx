import type { Booking } from '../types/booking';
import { BookingCard } from './BookingCard';

interface Props {
  bookings: Booking[];
  onCancel: (id: string) => void;
}

export function BookingList({ bookings, onCancel }: Props) {
  if (bookings.length === 0) {
    return <p className="muted empty">No bookings for this resource yet.</p>;
  }

  return (
    <div className="booking-list">
      {bookings.map((b) => (
        <BookingCard key={b.id} booking={b} onCancel={onCancel} />
      ))}
    </div>
  );
}
