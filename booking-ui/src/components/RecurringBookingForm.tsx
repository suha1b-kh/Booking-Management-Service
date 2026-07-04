import { useState } from 'react';
import { createRecurringBooking } from '../api/bookingsApi';
import type { RecurrenceFrequency, RecurringBookingResult } from '../types/booking';
import { ResourceDropdown } from './ResourceDropdown';

interface Props {
  onCreated: (result: RecurringBookingResult) => void;
}

export function RecurringBookingForm({ onCreated }: Props) {
  const [resourceId, setResourceId] = useState('');
  const [userId, setUserId] = useState('');
  const [seriesStartDate, setSeriesStartDate] = useState('');
  const [seriesEndDate, setSeriesEndDate] = useState('');
  const [startTime, setStartTime] = useState('09:00');
  const [endTime, setEndTime] = useState('10:00');
  const [frequency, setFrequency] = useState<RecurrenceFrequency>('Weekly');
  const [interval, setInterval] = useState(1);
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    setSubmitting(true);
    setError(null);

    try {
      const result = await createRecurringBooking({
        resourceId,
        userId,
        seriesStartDate: new Date(seriesStartDate).toISOString(),
        seriesEndDate: new Date(seriesEndDate).toISOString(),
        startTime,
        endTime,
        frequency,
        interval,
      });
      onCreated(result);
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Failed to create recurring bookings');
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <form onSubmit={handleSubmit} className="booking-form">
      <h2>New Recurring Booking</h2>

      {error && <p className="error">{error}</p>}

      <label>
        Resource
        <ResourceDropdown id="rec-resourceId" value={resourceId} onChange={setResourceId} />
      </label>

      <label>
        User ID
        <input value={userId} onChange={e => setUserId(e.target.value)} required />
      </label>

      <label>
        Series start date
        <input type="date" value={seriesStartDate} onChange={e => setSeriesStartDate(e.target.value)} required />
      </label>

      <label>
        Series end date
        <input type="date" value={seriesEndDate} onChange={e => setSeriesEndDate(e.target.value)} required />
      </label>

      <label>
        Daily start time
        <input type="time" value={startTime} onChange={e => setStartTime(e.target.value)} required />
      </label>

      <label>
        Daily end time
        <input type="time" value={endTime} onChange={e => setEndTime(e.target.value)} required />
      </label>

      <label>
        Frequency
        <select value={frequency} onChange={e => setFrequency(e.target.value as RecurrenceFrequency)}>
          <option value="Daily">Daily</option>
          <option value="Weekly">Weekly</option>
          <option value="Monthly">Monthly</option>
        </select>
      </label>

      <label>
        Interval (every N {frequency.toLowerCase()}s)
        <input
          type="number"
          min={1}
          value={interval}
          onChange={e => setInterval(Number(e.target.value))}
          required
        />
      </label>

      <button type="submit" disabled={submitting}>
        {submitting ? 'Creating…' : 'Create recurring bookings'}
      </button>
    </form>
  );
}
