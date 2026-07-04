export type AuditAction = 'Created' | 'Cancelled';

export interface AuditLog {
  id: string;
  bookingId: string;
  action: AuditAction;
  performedAt: string;
  performedBy: string;
  notes: string | null;
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}
