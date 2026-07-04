using BookingManagement.Application.DTOs;
using BookingManagement.Domain.Enums;
using MediatR;

namespace BookingManagement.Application.Commands.CreateRecurringBooking;

public record CreateRecurringBookingCommand(
    string ResourceId,
    string UserId,
    TimeOnly StartTime,
    TimeOnly EndTime,
    RecurrenceFrequency Frequency,
    int Interval,
    DateOnly SeriesStartDate,
    DateOnly SeriesEndDate) : IRequest<RecurringBookingResultDto>;
