using BookingManagement.Application.DTOs;
using MediatR;

namespace BookingManagement.Application.Queries.GetAuditLogs;

public record GetAuditLogsQuery(
    Guid? EntityId = null,
    int Page = 1,
    int PageSize = 20) : IRequest<PagedResult<AuditLogDto>>;
