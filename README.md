# Booking Management Service

API for booking shared resources (rooms, equipment) without time-slot collisions.
Built with .NET 10 Web API + React 19 + TypeScript frontend.

---

## Branches

| Branch | Contains |
|--------|----------|
| `main` | Core requirements only — create, prevent overlap, retrieve, cancel, frontend |
| `extensions` | Everything in `main` + all three extensions: concurrency, auditability, recurring |

---

## Run

**Backend** (requires Postgres):

```bash
docker compose up -d
dotnet ef database update --project src/BookingManagement.Infrastructure --startup-project src/BookingManagement.Api
dotnet run --project src/BookingManagement.Api --launch-profile http
```

API on `http://localhost:5000`. Scalar UI opens automatically at `/scalar/v1`.

**Frontend:**

```bash
cd booking-ui
npm install
npm run dev
```

Runs on `http://localhost:5173`, calls the API on `:5000`.

**Tests:**

```bash
dotnet test
```

---

## API

Base URL: `http://localhost:5000`. All bodies are JSON, all datetimes UTC.

### Create booking — `POST /api/bookings`

```json
{
  "resourceId": "room-101",
  "userId": "Suhaib",
  "startDateTime": "2026-07-03T09:00:00Z",
  "endDateTime":   "2026-07-03T10:00:00Z"
}
```

`201` booking created · `409` overlap · `400` invalid input

### List bookings — `GET /api/bookings`

Query params (all optional): `resourceId`, `from`, `to`, `includeCancelled` (default `false`), `page` (default `1`), `pageSize` (default `20`, max `100`).

```json
{ "items": [], "page": 1, "pageSize": 20, "totalCount": 4, "totalPages": 1 }
```

### Get booking — `GET /api/bookings/{id}`

`200` booking · `404` not found

```json
{
  "id": "...",
  "resourceId": "room-101",
  "userId": "Suhaib",
  "startDateTime": "2026-07-03T09:00:00Z",
  "endDateTime":   "2026-07-03T10:00:00Z",
  "status": "Confirmed",
  "recurringSeriesId": null
}
```

### List resources — `GET /api/resources`

Returns all resource IDs that have at least one booking, sorted alphabetically.

```json
["boardroom-a", "lab-3", "room-101"]
```

### Cancel booking — `POST /api/bookings/{id}/cancel`

`204` cancelled · `404` not found. Idempotent — cancelling an already-cancelled booking is a no-op.

### Create recurring booking — `POST /api/bookings/recurring` *(extensions branch)*

```json
{
  "resourceId":      "room-101",
  "userId":          "Suhaib",
  "startTime":       "09:00:00",
  "endTime":         "10:00:00",
  "frequency":       "Daily",
  "interval":        1,
  "seriesStartDate": "2026-09-01",
  "seriesEndDate":   "2026-09-05"
}
```

`frequency`: `Daily` or `Weekly`. `201` returns `{ "seriesId", "count", "bookings": [] }`. `409` if any occurrence collides — entire series rejected, nothing saved.

### Audit log — `GET /api/audit` *(extensions branch)*

Optional: `entityId`, `page`, `pageSize`. Returns newest first.

```json
{
  "items": [{
    "id": "...", "entityType": "Booking", "entityId": "...",
    "action": "Created", "actorUserId": "Suhaib",
    "timestamp": "2026-07-03T09:00:00Z", "dataSnapshot": "{...}"
  }],
  "page": 1, "pageSize": 20, "totalCount": 1, "totalPages": 1
}
```

---

## Design Write-up

**A — Overlap definition and enforcement**

Two bookings overlap when `StartA < EndB && StartB < EndA` — a half-open interval `[start, end)`. A booking ending at 10:00 and one starting at 10:00 do not overlap; back-to-back is allowed. Cancelled bookings are excluded from the check. Enforced in `BookingRepository.HasOverlapAsync`, called inside a transaction after acquiring a per-resource lock.

**B — Concurrency assumptions**

Single relational database as source of truth. Each create operation opens a transaction, upserts a row in the `Resources` table, then acquires a `SELECT ... FOR UPDATE` lock on that row before running the overlap check. Two concurrent requests for the same resource queue behind the lock — the loser's overlap check sees the winner's row and returns 409.

**C — Scale bottleneck**

A popular resource serializes all its booking writes behind the row lock. A slow transaction on a hot resource delays every request behind it. Reads scale fine (filtered by indexed columns); the lock only affects writes to the same resource.

**D — Evolving to distributed**

The design already contends only per resource. Partition by `ResourceId` and the lock partitions with the data. If sharded across stores, replace the row lock with a distributed lock (Redis/etcd) keyed on `ResourceId`. Move the audit log to an outbox pattern so booking and audit writes stay consistent without a shared transaction across services.

**E — Tradeoff prioritized**

Correctness. A double-booked room is a worse failure than a slower write. The per-resource lock and explicit overlap rule reflect that directly.

---

## Extension Tasks

Three of the five options are implemented on the `extensions` branch.

**Option 1 — Concurrency** *(primary choice)*

Each create opens a transaction, upserts the resource row, then takes `SELECT ... FOR UPDATE` on it. Concurrent requests for the same resource queue behind the lock; the loser sees the winner's booking in the overlap check and gets a 409. Tradeoff: writes to the same resource are serialized, writes to different resources never block each other.

**Option 2 — Auditability**

Every create and cancel writes an `AuditLog` row (actor, action, JSON snapshot) inside the same transaction as the booking change. Exposed at `GET /api/audit`. Structured as a plain append-only table with a JSON snapshot column — straightforward to extend toward event sourcing without a rewrite.

**Option 4 — Recurring bookings**

`POST /api/bookings/recurring` expands a `Daily`/`Weekly` schedule into individual bookings and overlap-checks the entire series inside a single transaction that holds the resource lock. The collision check uses a single DB query (`HasAnyOverlapAsync`): it fetches all confirmed bookings in the series' bounding date range, then checks each occurrence against that result set in memory — one round-trip regardless of how many occurrences the series has. If any occurrence collides the entire series is rejected and nothing is persisted.

---

## Assumptions

- **Cancellation is a soft delete and idempotent** — row kept for audit history, excluded from overlap checks and default retrieval. Cancelling an already-cancelled booking is a no-op.
- **No auth** — `userId` is taken from the request as-is.
- **Resources are implicit** — no resource management API; a `Resources` row is upserted automatically on first booking (inside the same transaction, before the FK is checked). `Bookings` and `RecurringSeries` both carry a FK to `Resources` with `RESTRICT` on delete. `Bookings.RecurringSeriesId` is a nullable FK to `RecurringSeries` — null for standalone bookings, set for recurring ones; also `RESTRICT` so a series cannot be deleted while bookings exist.
- **All datetimes are UTC** — the API rejects non-UTC input; the frontend converts local ↔ UTC.
- **Recurring collisions reject the whole series** — no partial series, no silent skips.

---

## Tests

`dotnet test` — xUnit + FluentAssertions + Moq. All tests use mocked dependencies, no database required.

**Create booking**
- Creates booking, writes audit log, begins transaction, locks resource, commits — all in one happy-path test
- Overlap → throws, no insert, rolls back

**Cancel booking**
- Cancels booking, writes audit log, begins transaction, commits
- Non-existent booking → `NotFoundException`
- Already-cancelled booking → no-op (no audit, no transaction)

**Recurring booking**
- Expands daily series: correct count, correct users/resource, lock and commit called once
- Any occurrence collision → rejects entire series, no inserts, rolls back

**List bookings**
- Excludes cancelled by default, filters by resource
- Pages results ordered by start time

**Validators**
- Non-UTC start rejected
- End equal to or before start rejected
- Empty resource ID and user ID rejected
- Empty booking ID rejected on cancel
