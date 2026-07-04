using BookingManagement.Application.DTOs;
using MediatR;

namespace BookingManagement.Application.Queries.GetBookingById;

public record GetBookingByIdQuery(Guid Id) : IRequest<BookingDto>;
