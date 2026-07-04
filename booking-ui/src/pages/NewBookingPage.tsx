import { useNavigate, useSearchParams } from 'react-router-dom';
import { BookingForm } from '../components/BookingForm';

export function NewBookingPage() {
  const navigate = useNavigate();
  const [params] = useSearchParams();
  const resource = params.get('resource') ?? '';

  return <BookingForm defaultResourceId={resource} onCreated={() => navigate('/')} />;
}
