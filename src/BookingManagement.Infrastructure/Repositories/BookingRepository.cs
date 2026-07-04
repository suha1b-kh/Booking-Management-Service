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
}
