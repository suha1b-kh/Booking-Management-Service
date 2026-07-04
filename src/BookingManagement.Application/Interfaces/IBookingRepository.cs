using BookingManagement.Domain.Entities;

namespace BookingManagement.Application.Interfaces;

public interface IBookingRepository : IRepository<Booking>
{
    Task<bool> HasOverlapAsync(
        string resourceId,
        DateTime start,
        DateTime end,
        CancellationToken cancellationToken = default);

    Task<bool> HasAnyOverlapAsync(
        string resourceId,
        IReadOnlyList<(DateTime Start, DateTime End)> windows,
        CancellationToken cancellationToken = default);
}
