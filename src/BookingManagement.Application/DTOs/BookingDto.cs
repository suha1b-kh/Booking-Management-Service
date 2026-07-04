using BookingManagement.Domain.Entities;
using BookingManagement.Domain.Enums;

namespace BookingManagement.Application.DTOs;

public record BookingDto(
    Guid Id,
    string ResourceId,
    string UserId,
    DateTime StartDateTime,
    DateTime EndDateTime,
    BookingStatus Status,
    Guid? RecurringSeriesId)
{
    public static BookingDto FromEntity(Booking booking) => new(
        booking.Id,
        booking.ResourceId,
        booking.UserId,
        booking.StartDateTime,
        booking.EndDateTime,
        booking.Status,
        booking.RecurringSeriesId);
}
