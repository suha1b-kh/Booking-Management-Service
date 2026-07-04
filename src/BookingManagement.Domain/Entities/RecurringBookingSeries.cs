using BookingManagement.Domain.Common;
using BookingManagement.Domain.Enums;

namespace BookingManagement.Domain.Entities;

public class RecurringBookingSeries : BaseEntity
{
    public string ResourceId { get; private set; } = null!;
    public string UserId { get; private set; } = null!;
    public TimeOnly StartTime { get; private set; }
    public TimeOnly EndTime { get; private set; }
    public RecurrenceFrequency Frequency { get; private set; }
    public int Interval { get; private set; }
    public DateOnly SeriesStartDate { get; private set; }
    public DateOnly SeriesEndDate { get; private set; }

    private RecurringBookingSeries() { }

    public RecurringBookingSeries(string resourceId, string userId, TimeOnly startTime, TimeOnly endTime,
        RecurrenceFrequency frequency, int interval, DateOnly seriesStartDate, DateOnly seriesEndDate)
    {
        ResourceId = resourceId;
        UserId = userId;
        StartTime = startTime;
        EndTime = endTime;
        Frequency = frequency;
        Interval = interval;
        SeriesStartDate = seriesStartDate;
        SeriesEndDate = seriesEndDate;
    }
}
