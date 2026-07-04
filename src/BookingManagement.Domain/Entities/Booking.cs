using BookingManagement.Domain.Common;
using BookingManagement.Domain.Enums;

namespace BookingManagement.Domain.Entities;

public class Booking : BaseEntity
{
    public string ResourceId { get; private set; } = null!;
    public string UserId { get; private set; } = null!;
    public DateTime StartDateTime { get; private set; }
    public DateTime EndDateTime { get; private set; }
    public BookingStatus Status { get; private set; }
    public Guid? RecurringSeriesId { get; private set; }
    public DateTime? CancelledAt { get; private set; }

    private Booking() { }

    public Booking(string resourceId, string userId, DateTime start, DateTime end, Guid? recurringSeriesId = null)
    {
        ResourceId = resourceId;
        UserId = userId;
        StartDateTime = start;
        EndDateTime = end;
        Status = BookingStatus.Confirmed;
        RecurringSeriesId = recurringSeriesId;
    }

    public void Cancel()
    {
        Status = BookingStatus.Cancelled;
        CancelledAt = DateTime.UtcNow;
        MarkUpdated();
    }
}
