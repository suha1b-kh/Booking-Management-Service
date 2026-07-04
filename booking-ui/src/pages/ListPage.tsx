import { useCallback, useEffect, useMemo, useState } from 'react';
import { Link, useSearchParams } from 'react-router-dom';
import { ApiError, cancelBooking, getBookings } from '../api/bookingsApi';
import type { BookingFilters } from '../api/bookingsApi';
import type { Booking } from '../types/booking';
import { ResourceSelector } from '../components/ResourceSelector';
import { BookingList } from '../components/BookingList';
import { useToast } from '../components/ToastProvider';

const PAGE_SIZE_OPTIONS = [5, 10, 25, 50, 100];

export function ListPage() {
  const [params] = useSearchParams();
  const resourceParam = params.get('resource');

  const [resourceId, setResourceId] = useState(resourceParam ?? '');
  const [from, setFrom] = useState('');
  const [to, setTo] = useState('');
  const [includeCancelled, setIncludeCancelled] = useState(true);
  const [search, setSearch] = useState('');
  const [page, setPage] = useState(1);
  const [pageSize, setPageSize] = useState(20);
  const [bookings, setBookings] = useState<Booking[]>([]);
  const [totalPages, setTotalPages] = useState(1);
  const [totalCount, setTotalCount] = useState(0);
  const [loading, setLoading] = useState(false);
  const [loadError, setLoadError] = useState<string | null>(null);
  const { showToast } = useToast();

  useEffect(() => {
    if (resourceParam) setResourceId(resourceParam);
  }, [resourceParam]);

  const buildFilters = useCallback((): BookingFilters => ({
    from: from ? new Date(from).toISOString() : undefined,
    to: to ? new Date(`${to}T23:59:59`).toISOString() : undefined,
    includeCancelled,
    page,
    pageSize,
  }), [from, to, includeCancelled, page, pageSize]);

  const load = useCallback(async (rid: string, filters: BookingFilters) => {
    setLoading(true);
    setLoadError(null);
    try {
      const result = await getBookings(rid, filters);
      setBookings(result.items);
      setTotalPages(Math.max(result.totalPages, 1));
      setTotalCount(result.totalCount);
    } catch {
      setLoadError('Could not load bookings — is the API running on port 5000?');
    } finally {
      setLoading(false);
    }
  }, []);

  // debounce so typing a resource / changing filters doesn't fire on every change
  useEffect(() => {
    const timer = setTimeout(() => load(resourceId, buildFilters()), 400);
    return () => clearTimeout(timer);
  }, [resourceId, buildFilters, load]);

  // free-text search over the loaded page (client-side)
  const visible = useMemo(() => {
    const q = search.trim().toLowerCase();
    if (!q) return bookings;
    return bookings.filter((b) => b.userId.toLowerCase().includes(q));
  }, [bookings, search]);

  // any filter change goes back to the first page
  function resetPage() {
    setPage(1);
  }

  async function handleCancel(id: string) {
    try {
      await cancelBooking(id);
      await load(resourceId, buildFilters());
      showToast('Booking cancelled.', 'success');
    } catch (err) {
      showToast(err instanceof ApiError ? err.message : 'Could not cancel booking.', 'error');
    }
  }

  return (
    <div className="stack">
      <div className="list-toolbar">
        <ResourceSelector value={resourceId} onChange={(v) => { setResourceId(v); resetPage(); }} />
        <Link className="btn-primary btn-link" to={resourceId ? `/new?resource=${encodeURIComponent(resourceId)}` : '/new'}>
          + New booking
        </Link>
      </div>

      <div className="filter-bar filter-bar--wrap">
        <input
          className="search-input"
          placeholder="Search by user…"
          value={search}
          onChange={(e) => setSearch(e.target.value)}
        />
        <label className="filter-field">
          <span>From</span>
          <input type="date" className="mono" value={from} onChange={(e) => { setFrom(e.target.value); resetPage(); }} />
        </label>
        <label className="filter-field">
          <span>To</span>
          <input type="date" className="mono" value={to} onChange={(e) => { setTo(e.target.value); resetPage(); }} />
        </label>
        <label className="checkbox">
          <input
            type="checkbox"
            checked={includeCancelled}
            onChange={(e) => { setIncludeCancelled(e.target.checked); resetPage(); }}
          />
          <span>Show cancelled</span>
        </label>
      </div>

      {loading && <p className="muted">Loading…</p>}
      {loadError && <p className="error">{loadError}</p>}
      {!loading && !loadError && <BookingList bookings={visible} onCancel={handleCancel} />}

      {!loading && !loadError && totalCount > 0 && (
        <div className="pager">
          <button className="btn-ghost btn-sm" disabled={page <= 1} onClick={() => setPage(1)}>
            « First
          </button>
          <button className="btn-ghost btn-sm" disabled={page <= 1} onClick={() => setPage((p) => p - 1)}>
            ← Prev
          </button>
          <span className="pager__label mono">
            Page {page} of {totalPages} · {totalCount} total
          </span>
          <button className="btn-ghost btn-sm" disabled={page >= totalPages} onClick={() => setPage((p) => p + 1)}>
            Next →
          </button>
          <button className="btn-ghost btn-sm" disabled={page >= totalPages} onClick={() => setPage(totalPages)}>
            Last »
          </button>
          <select
            className="pager__size"
            value={pageSize}
            onChange={(e) => { setPageSize(Number(e.target.value)); resetPage(); }}
          >
            {PAGE_SIZE_OPTIONS.map((n) => (
              <option key={n} value={n}>{n} / page</option>
            ))}
          </select>
        </div>
      )}
    </div>
  );
}
