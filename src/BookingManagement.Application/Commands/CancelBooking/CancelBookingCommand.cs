using MediatR;

namespace BookingManagement.Application.Commands.CancelBooking;

public record CancelBookingCommand(Guid BookingId) : IRequest;
