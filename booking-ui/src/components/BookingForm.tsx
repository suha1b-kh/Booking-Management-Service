import { useEffect, useState } from 'react';
import type { FormEvent } from 'react';
import { ApiError, createBooking } from '../api/bookingsApi';
import { ResourceDropdown } from './ResourceDropdown';
import { useToast } from './ToastProvider';

interface Props {
  defaultResourceId: string;
  onCreated: () => void;
}

export function BookingForm({ defaultResourceId, onCreated }: Props) {
  const [resourceId, setResourceId] = useState(defaultResourceId);
  const [userId, setUserId] = useState('');
  const [start, setStart] = useState('');
  const [end, setEnd] = useState('');
  const [submitting, setSubmitting] = useState(false);
  const { showToast } = useToast();

  // follow the resource picked above unless the user has typed their own here
  useEffect(() => setResourceId(defaultResourceId), [defaultResourceId]);

  function validate(): string | null {
    if (!resourceId.trim()) return 'Resource is required.';
    if (!userId.trim()) return 'User is required.';
    if (!start) return 'Start time is required.';
    if (!end) return 'End time is required.';
    if (new Date(end) <= new Date(start)) return 'End time must be after the start time.';
    return null;
  }

  async function handleSubmit(e: FormEvent) {
    e.preventDefault();

    const validationError = validate();
    if (validationError) {
      showToast(validationError, 'error');
      return;
    }

    setSubmitting(true);
    try {
      await createBooking({
        resourceId,
        userId,
        // datetime-local is local time -> send as UTC ISO
        startDateTime: new Date(start).toISOString(),
        endDateTime: new Date(end).toISOString(),
      });
      showToast('Booking confirmed.', 'success');
      setUserId('');
      setStart('');
      setEnd('');
      onCreated();
    } catch (err) {
      showToast(err instanceof ApiError ? err.message : 'Something went wrong. Please try again.', 'error');
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <form className="booking-form" onSubmit={handleSubmit}>
      <h2>New booking</h2>

      <div className="field">
        <label htmlFor="form-resource">Resource</label>
        <ResourceDropdown id="form-resource" value={resourceId} onChange={setResourceId} />
      </div>

      <div className="field">
        <label htmlFor="form-user">User</label>
        <input
          id="form-user"
          value={userId}
          onChange={(e) => setUserId(e.target.value)}
          required
        />
      </div>

      <div className="field-row">
        <div className="field">
          <label htmlFor="form-start">Start</label>
          <input
            id="form-start"
            className="mono"
            type="datetime-local"
            value={start}
            onChange={(e) => setStart(e.target.value)}
            required
          />
        </div>
        <div className="field">
          <label htmlFor="form-end">End</label>
          <input
            id="form-end"
            className="mono"
            type="datetime-local"
            value={end}
            onChange={(e) => setEnd(e.target.value)}
            required
          />
        </div>
      </div>

      <button className="btn-primary" type="submit" disabled={submitting}>
        {submitting ? 'Booking…' : 'Book it'}
      </button>
    </form>
  );
}
