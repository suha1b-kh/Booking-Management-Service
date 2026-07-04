using BookingManagement.Application.Interfaces;
using BookingManagement.Domain.Entities;
using BookingManagement.Domain.Enums;
using BookingManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookingManagement.Infrastructure.Repositories;

public class BookingRepository : Repository<Booking>, IBookingRepository
{
    public BookingRepository(BookingManagementDbContext context) : base(context)
    {
    }

    public Task<bool> HasOverlapAsync(
        string resourceId,
        DateTime start,
        DateTime end,
        CancellationToken cancellationToken = default)
    {
        return Set.AnyAsync(b =>
            b.ResourceId == resourceId &&
            b.Status == BookingStatus.Confirmed &&
            b.StartDateTime < end &&
            start < b.EndDateTime,
            cancellationToken);
    }

    public async Task<bool> HasAnyOverlapAsync(
        string resourceId,
        IReadOnlyList<(DateTime Start, DateTime End)> windows,
        CancellationToken cancellationToken = default)
    {
        if (windows.Count == 0)
            return false;

        var minStart = windows.Min(w => w.Start);
        var maxEnd = windows.Max(w => w.End);

        var existing = await Set
            .Where(b => b.ResourceId == resourceId &&
                        b.Status == BookingStatus.Confirmed &&
                        b.StartDateTime < maxEnd &&
                        minStart < b.EndDateTime)
            .Select(b => new { b.StartDateTime, b.EndDateTime })
            .ToListAsync(cancellationToken);

        return existing.Any(b =>
            windows.Any(w => b.StartDateTime < w.End && w.Start < b.EndDateTime));
    }
}
