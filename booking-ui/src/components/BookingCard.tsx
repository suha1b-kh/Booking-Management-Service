import { Link } from 'react-router-dom';
import type { Booking } from '../types/booking';

interface Props {
  booking: Booking;
  onCancel: (id: string) => void;
}

function formatRange(startIso: string, endIso: string): string {
  const start = new Date(startIso);
  const end = new Date(endIso);
  const time = (d: Date) => d.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit', hour12: false });
  const day = start.toLocaleDateString([], { month: 'short', day: 'numeric' });
  return `${time(start)} → ${time(end)} · ${day}`;
}

function EyeIcon() {
  return (
    <svg viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor"
      strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
      <path d="M1 12s4-7 11-7 11 7 11 7-4 7-11 7-11-7-11-7Z" />
      <circle cx="12" cy="12" r="3" />
    </svg>
  );
}

function XIcon() {
  return (
    <svg viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor"
      strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
      <path d="M18 6 6 18M6 6l12 12" />
    </svg>
  );
}

export function BookingCard({ booking, onCancel }: Props) {
  const cancelled = booking.status === 'Cancelled';

  return (
    <div className={`booking-card${cancelled ? ' booking-card--cancelled' : ''}`}>
      <div className="booking-card__details">
        <div className="booking-card__resource mono">{booking.resourceId}</div>
        <div className="booking-card__user">{booking.userId}</div>
        <div className="booking-card__time mono">
          {formatRange(booking.startDateTime, booking.endDateTime)}
        </div>
        <span className={`badge ${cancelled ? 'badge--cancelled' : 'badge--confirmed'}`}>
          {booking.status}
        </span>
      </div>
      <div className="booking-card__stub">
        <Link
          className="icon-btn icon-btn--view"
          to={`/view/${booking.id}`}
          title="View details"
          aria-label="View booking details"
        >
          <EyeIcon />
        </Link>
        {!cancelled && (
          <button
            className="icon-btn icon-btn--cancel"
            onClick={() => onCancel(booking.id)}
            title="Cancel booking"
            aria-label="Cancel booking"
          >
            <XIcon />
          </button>
        )}
      </div>
    </div>
  );
}
