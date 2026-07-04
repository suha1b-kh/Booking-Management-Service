using System.Text.Json;
using BookingManagement.Application.DTOs;
using BookingManagement.Application.Exceptions;
using BookingManagement.Application.Interfaces;
using BookingManagement.Domain.Entities;
using BookingManagement.Domain.Enums;
using MediatR;
using Microsoft.Extensions.Logging;

namespace BookingManagement.Application.Commands.CreateBooking;

public class CreateBookingCommandHandler : IRequestHandler<CreateBookingCommand, BookingDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CreateBookingCommandHandler> _logger;

    public CreateBookingCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateBookingCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<BookingDto> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            await _unitOfWork.LockResourceAsync(request.ResourceId, cancellationToken);

            if (await _unitOfWork.Bookings.HasOverlapAsync(
                    request.ResourceId, request.StartDateTime, request.EndDateTime, cancellationToken))
                throw new BookingOverlapException(request.ResourceId);

            var booking = new Booking(request.ResourceId, request.UserId, request.StartDateTime, request.EndDateTime);
            await _unitOfWork.Bookings.AddAsync(booking, cancellationToken);

            var dto = BookingDto.FromEntity(booking);
            var snapshot = JsonSerializer.Serialize(dto);
            var audit = new AuditLog(nameof(Booking), booking.Id, AuditAction.Created, request.UserId, snapshot);
            await _unitOfWork.AuditLogs.AddAsync(audit, cancellationToken);

            await _unitOfWork.CommitAsync(cancellationToken);

            _logger.LogInformation("Booking {BookingId} created for resource {ResourceId} by {UserId}",
                booking.Id, booking.ResourceId, booking.UserId);

            return dto;
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
