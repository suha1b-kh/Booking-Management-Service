using System.Text.Json;
using BookingManagement.Application.DTOs;
using BookingManagement.Application.Exceptions;
using BookingManagement.Application.Interfaces;
using BookingManagement.Domain.Entities;
using BookingManagement.Domain.Enums;
using MediatR;
using Microsoft.Extensions.Logging;

namespace BookingManagement.Application.Commands.CancelBooking;

public class CancelBookingCommandHandler : IRequestHandler<CancelBookingCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CancelBookingCommandHandler> _logger;

    public CancelBookingCommandHandler(IUnitOfWork unitOfWork, ILogger<CancelBookingCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task Handle(CancelBookingCommand request, CancellationToken cancellationToken)
    {
        var booking = await _unitOfWork.Bookings.GetByIdAsync(request.BookingId, cancellationToken);
        if (booking is null)
            throw new NotFoundException(nameof(Booking), request.BookingId);

        if (booking.Status == BookingStatus.Cancelled)
            return;

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            booking.Cancel();

            var snapshot = JsonSerializer.Serialize(BookingDto.FromEntity(booking));
            var audit = new AuditLog(nameof(Booking), booking.Id, AuditAction.Cancelled, booking.UserId, snapshot);
            await _unitOfWork.AuditLogs.AddAsync(audit, cancellationToken);

            await _unitOfWork.CommitAsync(cancellationToken);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }

        _logger.LogInformation("Booking {BookingId} cancelled by {UserId}", booking.Id, booking.UserId);
    }
}
