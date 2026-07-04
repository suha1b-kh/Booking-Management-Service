using BookingManagement.Application.DTOs;
using BookingManagement.Application.Interfaces;
using BookingManagement.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BookingManagement.Application.Queries.GetBookings;

public class GetBookingsQueryHandler : IRequestHandler<GetBookingsQuery, PagedResult<BookingDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetBookingsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResult<BookingDto>> Handle(GetBookingsQuery request, CancellationToken cancellationToken)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize is < 1 or > 100 ? 20 : request.PageSize;

        var query = _unitOfWork.Bookings.Query();

        if (!string.IsNullOrWhiteSpace(request.ResourceId))
            query = query.Where(b => b.ResourceId == request.ResourceId);

        if (!request.IncludeCancelled)
            query = query.Where(b => b.Status == BookingStatus.Confirmed);

        if (request.From.HasValue)
            query = query.Where(b => b.EndDateTime > request.From.Value);

        if (request.To.HasValue)
            query = query.Where(b => b.StartDateTime < request.To.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        var entities = await query
            .OrderBy(b => b.StartDateTime)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return PagedResult<BookingDto>.From(entities.Select(BookingDto.FromEntity), page, pageSize, totalCount);
    }
}
