import { useEffect, useState } from 'react';
import { useParams, Link } from 'react-router-dom';
import { getAuditLogById } from '../api/bookingsApi';
import type { AuditLog } from '../types/audit';

export function AuditDetailPage() {
  const { id } = useParams<{ id: string }>();
  const [log, setLog] = useState<AuditLog | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!id) return;
    getAuditLogById(id)
      .then(setLog)
      .catch(e => setError(e.message))
      .finally(() => setLoading(false));
  }, [id]);

  if (loading) return <p>Loading…</p>;
  if (error) return <p className="error">{error}</p>;
  if (!log) return <p>Audit log not found.</p>;

  return (
    <div className="detail-card">
      <h2>Audit Log</h2>
      <dl>
        <dt>ID</dt>
        <dd>{log.id}</dd>
        <dt>Action</dt>
        <dd>{log.action}</dd>
        <dt>Booking</dt>
        <dd>
          <Link to={`/view/${log.bookingId}`}>{log.bookingId}</Link>
        </dd>
        <dt>Performed by</dt>
        <dd>{log.performedBy}</dd>
        <dt>Performed at</dt>
        <dd>{new Date(log.performedAt).toLocaleString()}</dd>
        {log.notes && (
          <>
            <dt>Notes</dt>
            <dd>{log.notes}</dd>
          </>
        )}
      </dl>
    </div>
  );
}
