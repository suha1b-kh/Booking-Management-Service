namespace BookingManagement.Application.DTOs;

public record RecurringBookingResultDto(Guid SeriesId, int Count, IReadOnlyList<BookingDto> Bookings);
