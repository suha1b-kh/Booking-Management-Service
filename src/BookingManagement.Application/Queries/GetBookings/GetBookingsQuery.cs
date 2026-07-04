using BookingManagement.Application.DTOs;
using MediatR;

namespace BookingManagement.Application.Queries.GetBookings;

public record GetBookingsQuery(
    string? ResourceId = null,
    DateTime? From = null,
    DateTime? To = null,
    bool IncludeCancelled = false,
    int Page = 1,
    int PageSize = 20) : IRequest<PagedResult<BookingDto>>;
