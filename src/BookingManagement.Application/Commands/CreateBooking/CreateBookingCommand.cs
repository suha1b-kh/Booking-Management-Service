using BookingManagement.Application.DTOs;
using MediatR;

namespace BookingManagement.Application.Commands.CreateBooking;

public record CreateBookingCommand(
    string ResourceId,
    string UserId,
    DateTime StartDateTime,
    DateTime EndDateTime) : IRequest<BookingDto>;
