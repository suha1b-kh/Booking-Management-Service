using BookingManagement.Application.DTOs;
using MediatR;

namespace BookingManagement.Application.Queries.GetAuditLogById;

public record GetAuditLogByIdQuery(Guid Id) : IRequest<AuditLogDto>;
