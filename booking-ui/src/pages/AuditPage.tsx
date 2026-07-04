import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { getAuditLogs } from '../api/bookingsApi';
import type { AuditLog } from '../types/audit';

export function AuditPage() {
  const [logs, setLogs] = useState<AuditLog[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    getAuditLogs({ pageSize: 50 })
      .then(r => setLogs(r.items))
      .catch(e => setError(e.message))
      .finally(() => setLoading(false));
  }, []);

  if (loading) return <p>Loading activity…</p>;
  if (error) return <p className="error">{error}</p>;
  if (logs.length === 0) return <p>No audit activity yet.</p>;

  return (
    <div>
      <h2>Audit Activity</h2>
      <table className="audit-table">
        <thead>
          <tr>
            <th>Action</th>
            <th>Booking ID</th>
            <th>Performed by</th>
            <th>Performed at</th>
          </tr>
        </thead>
        <tbody>
          {logs.map(log => (
            <tr key={log.id}>
              <td>
                <Link to={`/activity/${log.id}`}>{log.action}</Link>
              </td>
              <td>
                <Link to={`/view/${log.bookingId}`}>{log.bookingId.slice(0, 8)}…</Link>
              </td>
              <td>{log.performedBy}</td>
              <td>{new Date(log.performedAt).toLocaleString()}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
