import { useCallback, useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { ApiError, cancelBooking, getBookingById } from '../api/bookingsApi';
import type { Booking } from '../types/booking';
import { useToast } from '../components/ToastProvider';

export function BookingDetailPage() {
  const { id } = useParams();
  const [booking, setBooking] = useState<Booking | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const { showToast } = useToast();

  const load = useCallback(async (bookingId: string) => {
    setLoading(true);
    setError(null);
    try {
      setBooking(await getBookingById(bookingId));
    } catch (err) {
      setBooking(null);
      const notFound = err instanceof ApiError && err.status === 404;
      setError(notFound ? 'No booking found with that ID.' : 'Could not load booking — is the API running?');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    if (id) load(id);
  }, [id, load]);

  async function handleCancel() {
    if (!booking) return;
    try {
      await cancelBooking(booking.id);
      await load(booking.id);
      showToast('Booking cancelled.', 'success');
    } catch (err) {
      showToast(err instanceof ApiError ? err.message : 'Could not cancel booking.', 'error');
    }
  }

  const cancelled = booking?.status === 'Cancelled';

  return (
    <div className="stack">
      <Link to="/" className="back-link">← Back to browse</Link>

      {loading && <p className="muted">Loading…</p>}
      {error && <p className="error">{error}</p>}

      {booking && (
        <div className="detail-card">
          <div className="detail-head">
            <div>
              <div className="booking-card__resource mono">{booking.resourceId}</div>
              <h2 className="detail-user">{booking.userId}</h2>
            </div>
            <span className={`badge ${cancelled ? 'badge--cancelled' : 'badge--confirmed'}`}>
              {booking.status}
            </span>
          </div>

          <dl className="detail-grid">
            <div>
              <dt>Start</dt>
              <dd className="mono">{new Date(booking.startDateTime).toLocaleString()}</dd>
            </div>
            <div>
              <dt>End</dt>
              <dd className="mono">{new Date(booking.endDateTime).toLocaleString()}</dd>
            </div>
            <div>
              <dt>Booking ID</dt>
              <dd className="mono detail-id">{booking.id}</dd>
            </div>
          </dl>

          {!cancelled && (
            <button className="btn-cancel" onClick={handleCancel}>
              Cancel booking
            </button>
          )}
        </div>
      )}
    </div>
  );
}
