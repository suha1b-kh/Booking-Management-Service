using BookingManagement.Application.DTOs;
using BookingManagement.Application.Exceptions;
using BookingManagement.Application.Interfaces;
using BookingManagement.Domain.Entities;
using MediatR;

namespace BookingManagement.Application.Queries.GetAuditLogById;

public class GetAuditLogByIdQueryHandler : IRequestHandler<GetAuditLogByIdQuery, AuditLogDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAuditLogByIdQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<AuditLogDto> Handle(GetAuditLogByIdQuery request, CancellationToken cancellationToken)
    {
        var log = await _unitOfWork.AuditLogs.GetByIdAsync(request.Id, cancellationToken);
        if (log is null)
            throw new NotFoundException(nameof(AuditLog), request.Id);

        return AuditLogDto.FromEntity(log);
    }
}
