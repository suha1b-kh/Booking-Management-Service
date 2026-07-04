import { useState } from 'react';
import { useNavigate, useSearchParams } from 'react-router-dom';
import { BookingForm } from '../components/BookingForm';
import { RecurringBookingForm } from '../components/RecurringBookingForm';
import type { RecurringBookingResult } from '../types/booking';
import { useToast } from '../components/ToastProvider';

type Mode = 'single' | 'recurring';

export function NewBookingPage() {
  const navigate = useNavigate();
  const [params] = useSearchParams();
  const resource = params.get('resource') ?? '';
  const [mode, setMode] = useState<Mode>('single');
  const { showToast } = useToast();

  function handleRecurringCreated(result: RecurringBookingResult) {
    showToast(`Created ${result.bookings.length} bookings in series ${result.seriesId.slice(0, 8)}…`, 'success');
    navigate('/');
  }

  return (
    <div>
      <div className="segmented">
        <button
          className={`seg${mode === 'single' ? ' seg--active' : ''}`}
          onClick={() => setMode('single')}
          type="button"
        >
          Single
        </button>
        <button
          className={`seg${mode === 'recurring' ? ' seg--active' : ''}`}
          onClick={() => setMode('recurring')}
          type="button"
        >
          Recurring
        </button>
      </div>

      {mode === 'single' ? (
        <BookingForm defaultResourceId={resource} onCreated={() => navigate('/')} />
      ) : (
        <RecurringBookingForm onCreated={handleRecurringCreated} />
      )}
    </div>
  );
}
